using System;
using System.IO;
using System.Threading.Tasks;
using Xamarin.Forms;
using Xamarin.Essentials;
using SaratovRoutes.Models;
using SaratovRoutes.Services;
using Newtonsoft.Json;
using System.Collections.Generic;

namespace SaratovRoutes.Views
{
    public partial class CreateStoryPage : ContentPage
    {
        private byte[] _imageData;
        private string _imagePath;
        private string _selectedCoordinates;
        private string _selectedCity;

        public CreateStoryPage()
        {
            InitializeComponent();

            // Инициализация карты
            MapInit();

            // Подписываемся на изменения формы
            TitleEntry.TextChanged += OnFormChanged;
            ContentEditor.TextChanged += OnFormChanged;
        }

        private async void MapInit()
        {
            try
            {
                var location = await Geolocation.GetLocationAsync();
                if (location == null) return;
                var ff = new double[] { location.Latitude, location.Longitude };
                // Формируем корректный JavaScript код для координат
                string centerCoords = JsonConvert.SerializeObject(ff);

                string htmlContent = $@"
        <!DOCTYPE html>
        <html>
        <head>
            <title>Карта с Яндекс.Карты API</title>
            <script src=""https://api-maps.yandex.ru/2.1/?apikey=b9ab7df0-cc81-43ff-ad44-a9f227e9ea53&lang=ru_RU"" type=""text/javascript""></script>
            <style>
                html, body {{
                    margin: 0;
                    padding: 0;
                    height: 100%;
                    width: 100%;
                }}
                #map {{
                    width: 100%;
                    height: 100%;
                }}
            </style>
        </head>
        <body>
            <div id=""map""></div>
            <script>
                ymaps.ready(init);
                var currentPlacemark = null;
                var currentCoords = null;
                var currentCity = null;
                var map;
                
                var userCoords = {centerCoords};
                
                function init() {{
                    console.log('Инициализация карты с координатами:', userCoords);
                    
                    map = new ymaps.Map(""map"", {{
                        center: userCoords,
                        zoom: 12
                    }});
                    
                    // Добавляем метку на местоположение пользователя
                    var userPlacemark = new ymaps.Placemark(userCoords, {{
                        balloonContent: 'Ваше местоположение',
                        iconContent: '📍'
                    }}, {{
                        preset: 'islands#blueCircleIcon',
                        iconColor: '#ff0000'
                    }});
                    
                    map.geoObjects.add(userPlacemark);
                    
                    map.events.add('click', function (e) {{
                        var coords = e.get('coords');
                        
                        // Удаляем предыдущую метку, если она есть (но не метку пользователя)
                        if (currentPlacemark) {{
                            map.geoObjects.remove(currentPlacemark);
                        }}
                        
                        // Создаем новую метку для выбранного места
                        currentCoords = coords;
                        currentPlacemark = new ymaps.Placemark(coords, {{
                            balloonContent: 'Место истории: ' + coords,
                            iconContent: '📍'
                        }}, {{
                            preset: 'islands#greenCircleIcon'
                        }});
                        
                        map.geoObjects.add(currentPlacemark);
                        
                        // Получаем название города
                        getCityName(coords);
                    }});
                }}
                
                function getCityName(coords) {{
                    ymaps.geocode(coords).then(function (res) {{
                        var geoObject = res.geoObjects.get(0);
                        if (geoObject) {{
                            var address = geoObject.getAddressLine();
                            var city = '';
                            
                            // Пробуем получить город разными способами
                            var locality = geoObject.getLocalities();
                            if (locality.length > 0) {{
                                city = locality[0];
                            }} else {{
                                var administrativeArea = geoObject.getAdministrativeAreas();
                                city = administrativeArea.length > 0 ? administrativeArea[0] : address;
                            }}
                            
                            currentCity = city;
                            console.log('Город:', city);
                            
                            // Отправляем координаты и город в Xamarin
                            sendToXamarin(coords, city);
                        }}
                    }});
                }}
                
                function sendToXamarin(coords, city) {{
                    try {{
                        // Используем правильный способ связи с Xamarin для Android и iOS
                        var coordsString = coords[0] + ',' + coords[1];
                        var data = {{
                            coordinates: coordsString,
                            city: city || ''
                        }};
                        
                        // Для Android
                        if (window.AndroidBridge) {{
                            window.AndroidBridge.updateCoordinates(JSON.stringify(data));
                        }}
                        // Для iOS
                        else if (window.webkit && window.webkit.messageHandlers && window.webkit.messageHandlers.iOSBridge) {{
                            window.webkit.messageHandlers.iOSBridge.postMessage(data);
                        }}
                        // Универсальный метод для Xamarin.Forms
                        else {{
                            // Создаем URL для перехвата
                            var url = 'xamarintrigger://update?data=' + encodeURIComponent(JSON.stringify(data));
                            window.location = url;
                        }}
                    }} catch(e) {{
                        console.log('Ошибка отправки:', e);
                    }}
                }}
                
                function removePoint() {{
                    if (currentPlacemark) {{
                        map.geoObjects.remove(currentPlacemark);
                        currentPlacemark = null;
                        currentCoords = null;
                        currentCity = null;
                        
                        // Отправляем пустые данные для удаления точки
                        sendToXamarin([0, 0], '');
                    }}
                }}
            </script>
            <input type=""hidden"" id=""coordsInput"" />
            <input type=""hidden"" id=""cityNameInput"" />
        </body>
        </html>";

                MapView.Source = new HtmlWebViewSource { Html = htmlContent };

                // Подписываемся на навигационные события для получения данных из JavaScript
                MapView.Navigating += OnWebViewNavigating;
            }
            catch (Exception ex)
            {
                await DisplayAlert("Ошибка", $"Не удалось загрузить карту: {ex.Message}", "OK");
            }
        }

        // Обработчик навигационных событий для получения данных из JavaScript
        private void OnWebViewNavigating(object sender, WebNavigatingEventArgs e)
        {
            try
            {
                // Проверяем, является ли URL нашим специальным триггером
                if (e.Url.StartsWith("xamarintrigger://"))
                {
                    e.Cancel = true; // Отменяем настоящую навигацию

                    // Извлекаем данные из URL
                    var uri = new Uri(e.Url);
                    var query = System.Web.HttpUtility.ParseQueryString(uri.Query);
                    var dataJson = query["data"];

                    if (!string.IsNullOrEmpty(dataJson))
                    {
                        var data = JsonConvert.DeserializeObject<Dictionary<string, string>>(dataJson);

                        if (data != null && data.ContainsKey("coordinates"))
                        {
                            var coords = data["coordinates"];
                            var city = data.ContainsKey("city") ? data["city"] : null;

                            // Обновляем только если координаты не нулевые
                            if (coords != "0,0")
                            {
                                _selectedCoordinates = coords;
                                _selectedCity = city;
                                RemovePointButton.IsVisible = true;
                            }
                            else
                            {
                                _selectedCoordinates = null;
                                _selectedCity = null;
                                RemovePointButton.IsVisible = false;
                            }

                            Console.WriteLine($"Получены данные: Координаты={_selectedCoordinates}, Город={_selectedCity}");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка обработки навигации: {ex.Message}");
            }
        }

        // В методе OnRemovePointClicked уберите обновление переменных, так как это сделает JavaScript:
        private async void OnRemovePointClicked(object sender, EventArgs e)
        {
            try
            {
                await MapView.EvaluateJavaScriptAsync("removePoint();");
                // Переменные _selectedCoordinates и _selectedCity уже обновятся через OnWebViewNavigating
            }
            catch (Exception ex)
            {
                await DisplayAlert("Ошибка", $"Не удалось удалить точку: {ex.Message}", "OK");
            }
        }

        // Также добавьте в OnDisappearing отписку от события:
        protected override void OnDisappearing()
        {
            base.OnDisappearing();
            if (MapView != null)
            {
                MapView.Navigating -= OnWebViewNavigating;
            }
        }

        protected override void OnAppearing()
        {
            base.OnAppearing();
            UpdateSaveButtonState();
        }

        private void OnFormChanged(object sender, EventArgs e)
        {
            UpdateSaveButtonState();
        }

        private void UpdateSaveButtonState()
        {
            // Активируем кнопку сохранения только если заполнено название
            SaveButton.IsEnabled = !string.IsNullOrWhiteSpace(TitleEntry.Text);
            SaveButton.BackgroundColor = SaveButton.IsEnabled ? Color.Black : Color.Gray;
        }

        // Выбор изображения из галереи
        private async void OnPickImageClicked(object sender, EventArgs e)
        {
            await PickImageAsync();
        }

        // Сделать фото
        private async void OnTakePhotoClicked(object sender, EventArgs e)
        {
            await TakePhotoAsync();
        }

        // Удаление выбранного изображения
        private void OnRemoveImageClicked(object sender, EventArgs e)
        {
            RemoveImage();
        }

        // Удаление точки на карте
        // private async void OnRemovePointClicked(object sender, EventArgs e)
        //   {
        //        try
        //        {
        //    await MapView.EvaluateJavaScriptAsync("removePoint();");
        //            _selectedCoordinates = null;
        //  _selectedCity = null;
        // RemovePointButton.IsVisible = false;
        // }
        //     catch (Exception ex)
        //     {
        //  await DisplayAlert("Ошибка", $"Не удалось удалить точку: {ex.Message}", "OK");
        // }
        //}

        // Метод для выбора изображения из галереи
        private async Task PickImageAsync()
        {
            try
            {
                var result = await MediaPicker.PickPhotoAsync(new MediaPickerOptions
                {
                    Title = "Выберите изображение для истории"
                });

                if (result != null)
                {
                    await LoadImageAsync(result);
                }
            }
            catch (Exception ex)
            {
                await DisplayAlert("Ошибка", $"Не удалось выбрать изображение: {ex.Message}", "OK");
            }
        }

        // Метод для создания фото с камеры
        private async Task TakePhotoAsync()
        {
            try
            {
                var result = await MediaPicker.CapturePhotoAsync();

                if (result != null)
                {
                    await LoadImageAsync(result);
                }
            }
            catch (Exception ex)
            {
                await DisplayAlert("Ошибка", $"Не удалось сделать фото: {ex.Message}", "OK");
            }
        }

        // Загрузка изображения
        private async Task LoadImageAsync(FileResult result)
        {
            try
            {
                // Показываем индикатор загрузки
                SaveButton.IsEnabled = false;
                SaveButton.Text = "Загрузка...";

                // Читаем поток изображения
                var stream = await result.OpenReadAsync();

                // Преобразуем в массив байтов
                using (var memoryStream = new MemoryStream())
                {
                    await stream.CopyToAsync(memoryStream);
                    _imageData = memoryStream.ToArray();
                }

                // Сохраняем путь к изображению
                _imagePath = result.FullPath;

                // Отображаем превью
                PreviewImage.Source = ImageSource.FromStream(() => new MemoryStream(_imageData));
                ImagePreviewFrame.IsVisible = true;
                RemoveImageButton.IsVisible = true;
            }
            catch (Exception ex)
            {
                await DisplayAlert("Ошибка", $"Не удалось загрузить изображение: {ex.Message}", "OK");
                RemoveImage();
            }
            finally
            {
                UpdateSaveButtonState();
                SaveButton.Text = "Сохранить историю";
            }
        }

        // Удаление изображения
        private void RemoveImage()
        {
            _imageData = null;
            _imagePath = null;
            PreviewImage.Source = null;
            ImagePreviewFrame.IsVisible = false;
            RemoveImageButton.IsVisible = false;

            UpdateSaveButtonState();
        }

        // Сохранение истории
        private async void OnSaveStoryClicked(object sender, EventArgs e)
        {
            try
            {
                // Проверяем заполненность обязательных полей
                if (string.IsNullOrWhiteSpace(TitleEntry.Text))
                {
                    await DisplayAlert("Внимание", "Пожалуйста, введите название истории", "OK");
                    return;
                }

                // НЕ читаем данные с карты через EvaluateJavaScriptAsync
                // Вместо этого используем уже сохраненные переменные
                var coords = _selectedCoordinates;
                var city = _selectedCity;

                // Показываем индикатор загрузки
                SaveButton.IsEnabled = false;
                SaveButton.Text = "Сохранение...";

                // Создаем объект истории
                var story = new Story
                {
                    Title = TitleEntry.Text.Trim(),
                    Content = ContentEditor.Text?.Trim(),
                    ImageData = _imageData,
                    ImagePath = _imagePath,
                    Coordinates = coords,
                    City = city,
                    CreatedDate = DateTime.Now
                };

                // Сохраняем в базу данных
                var result = await App.Database.SaveStoryAsync(story);

                if (result > 0)
                {
                    await DisplayAlert("Успех", "История успешно сохранена!", "OK");

                    // Отправляем сообщение для обновления списка историй
                    MessagingCenter.Send(this, "RefreshStories");

                    // Возвращаемся на предыдущую страницу
                    await Navigation.PopAsync();
                }
                else
                {
                    await DisplayAlert("Ошибка", "Не удалось сохранить историю", "OK");
                }
            }
            catch (Exception ex)
            {
                await DisplayAlert("Ошибка", $"Не удалось сохранить историю: {ex.Message}", "OK");
            }
            finally
            {
                SaveButton.IsEnabled = true;
                SaveButton.Text = "Сохранить историю";
            }
        }

        // Обработчики нажатия/отпускания кнопки (для визуального эффекта)
        private async void OnButtonPressed(object sender, EventArgs e)
        {
            if (sender is VisualElement button)
            {
                await button.ScaleTo(0.9, 50, Easing.CubicIn);
            }
        }

        private async void OnButtonReleased(object sender, EventArgs e)
        {
            if (sender is VisualElement button)
            {
                await button.ScaleTo(1, 50, Easing.CubicOut);
            }
        }
    }
}
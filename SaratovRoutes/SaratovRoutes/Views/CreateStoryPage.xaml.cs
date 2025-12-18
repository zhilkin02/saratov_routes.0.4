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
        private bool _isMapInitialized = false;

        public CreateStoryPage()
        {
            InitializeComponent();
            MapInit();
            TitleEntry.TextChanged += OnFormChanged;
            ContentEditor.TextChanged += OnFormChanged;
        }

        private void MapInit()
        {
            if (_isMapInitialized) return;

            try
            {
                _isMapInitialized = true;
                MapView.Navigating -= OnWebViewNavigating; // Отписываемся, если уже подписаны

                // Фиксированные координаты центра Саратова
                var fixedCoords = new double[] { 51.505154, 45.924671 };
                string centerCoords = JsonConvert.SerializeObject(fixedCoords);

                string htmlContent = $@"
<!DOCTYPE html>
<html>
<head>
    <title>Карта</title>
    <script src=""https://api-maps.yandex.ru/2.1/?apikey=b9ab7df0-cc81-43ff-ad44-a9f227e9ea53&lang=ru_RU""></script>
    <style>
        html, body, #map {{ width: 100%; height: 100%; margin: 0; padding: 0; }}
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
            map = new ymaps.Map('map', {{
                center: userCoords,
                zoom: 12,
                controls: ['zoomControl', 'fullscreenControl']
            }});
            
            
            
            map.events.add('click', function (e) {{
                var coords = e.get('coords');
                
                if (currentPlacemark) {{
                    map.geoObjects.remove(currentPlacemark);
                }}
                
                currentCoords = coords;
                currentPlacemark = new ymaps.Placemark(coords, {{
                    balloonContent: 'Место истории: ' + coords
                }}, {{
                    preset: 'islands#greenCircleIcon'
                }});
                
                map.geoObjects.add(currentPlacemark);
                getCityName(coords);
            }});
        }}
        
        function getCityName(coords) {{
            ymaps.geocode(coords).then(function (res) {{
                var geoObject = res.geoObjects.get(0);
                if (geoObject) {{
                    var locality = geoObject.getLocalities();
                    var city = locality.length > 0 ? locality[0] : '';
                    
                    if (!city) {{
                        var administrativeArea = geoObject.getAdministrativeAreas();
                        city = administrativeArea.length > 0 ? administrativeArea[0] : '';
                    }}
                    
                    currentCity = city;
                    sendToXamarin(coords, city);
                }}
            }});
        }}
        
        function sendToXamarin(coords, city) {{
            try {{
                var coordsString = coords[0] + ',' + coords[1];
                var data = {{
                    coordinates: coordsString,
                    city: city || ''
                }};
                
                // Для Android моста
                if (window.AndroidBridge) {{
                    window.AndroidBridge.updateCoordinates(JSON.stringify(data));
                }}
                // Для iOS моста
                else if (window.webkit && window.webkit.messageHandlers && window.webkit.messageHandlers.iOSBridge) {{
                    window.webkit.messageHandlers.iOSBridge.postMessage(data);
                }}
                // Универсальный метод для Xamarin.Forms
                else {{
                    var url = 'xamarintrigger://update?data=' + encodeURIComponent(JSON.stringify(data));
                    window.location.href = url;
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
                sendToXamarin([0, 0], '');
            }}
        }}
    </script>
</body>
</html>";

                MapView.Source = new HtmlWebViewSource { Html = htmlContent };
                MapView.Navigating += OnWebViewNavigating;
            }
            catch (Exception ex)
            {
                _isMapInitialized = false;
                Console.WriteLine($"Ошибка инициализации карты: {ex.Message}");
            }
        }

        private void OnWebViewNavigating(object sender, WebNavigatingEventArgs e)
        {
            if (e.Url.StartsWith("xamarintrigger://"))
            {
                e.Cancel = true;

                try
                {
                    var uri = new Uri(e.Url);
                    var query = System.Web.HttpUtility.ParseQueryString(uri.Query);
                    var dataJson = query["data"];

                    if (!string.IsNullOrEmpty(dataJson))
                    {
                        dataJson = Uri.UnescapeDataString(dataJson);
                        var data = JsonConvert.DeserializeObject<Dictionary<string, string>>(dataJson);

                        if (data != null && data.ContainsKey("coordinates"))
                        {
                            var coords = data["coordinates"];
                            var city = data.ContainsKey("city") ? data["city"] : null;

                            if (coords != "0,0")
                            {
                                _selectedCoordinates = coords;
                                _selectedCity = city;
                                Device.BeginInvokeOnMainThread(() => {
                                    RemovePointButton.IsVisible = true;
                                });
                            }
                            else
                            {
                                _selectedCoordinates = null;
                                _selectedCity = null;
                                Device.BeginInvokeOnMainThread(() => {
                                    RemovePointButton.IsVisible = false;
                                });
                            }

                            Console.WriteLine($"Получены данные: Координаты={_selectedCoordinates}, Город={_selectedCity}");
                        }
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Ошибка обработки навигации: {ex.Message}");
                }
            }
        }

        private async void OnRemovePointClicked(object sender, EventArgs e)
        {
            try
            {
                await MapView.EvaluateJavaScriptAsync("removePoint();");
            }
            catch (Exception ex)
            {
                await DisplayAlert("Ошибка", $"Не удалось удалить точку: {ex.Message}", "OK");
            }
        }

        protected override void OnDisappearing()
        {
            base.OnDisappearing();
            _isMapInitialized = false;

            if (MapView != null)
            {
                MapView.Navigating -= OnWebViewNavigating;
            }

            TitleEntry.TextChanged -= OnFormChanged;
            ContentEditor.TextChanged -= OnFormChanged;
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
            SaveButton.IsEnabled = !string.IsNullOrWhiteSpace(TitleEntry.Text);
            SaveButton.BackgroundColor = SaveButton.IsEnabled ? Color.Black : Color.Gray;
        }

        private async void OnPickImageClicked(object sender, EventArgs e) => await PickImageAsync();
        private async void OnTakePhotoClicked(object sender, EventArgs e) => await TakePhotoAsync();
        private void OnRemoveImageClicked(object sender, EventArgs e) => RemoveImage();

        private async Task PickImageAsync()
        {
            try
            {
                var result = await MediaPicker.PickPhotoAsync(new MediaPickerOptions { Title = "Выберите изображение для истории" });
                if (result != null) await LoadImageAsync(result);
            }
            catch (Exception ex) { await DisplayAlert("Ошибка", $"Не удалось выбрать изображение: {ex.Message}", "OK"); }
        }

        private async Task TakePhotoAsync()
        {
            try
            {
                var result = await MediaPicker.CapturePhotoAsync();
                if (result != null) await LoadImageAsync(result);
            }
            catch (Exception ex) { await DisplayAlert("Ошибка", $"Не удалось сделать фото: {ex.Message}", "OK"); }
        }

        private async Task LoadImageAsync(FileResult result)
        {
            try
            {
                SaveButton.IsEnabled = false;
                SaveButton.Text = "Загрузка...";
                var stream = await result.OpenReadAsync();

                using (var memoryStream = new MemoryStream())
                {
                    await stream.CopyToAsync(memoryStream);
                    _imageData = memoryStream.ToArray();
                }

                _imagePath = result.FullPath;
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

        private void RemoveImage()
        {
            _imageData = null;
            _imagePath = null;
            PreviewImage.Source = null;
            ImagePreviewFrame.IsVisible = false;
            RemoveImageButton.IsVisible = false;
            UpdateSaveButtonState();
        }

        private async void OnSaveStoryClicked(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(TitleEntry.Text))
                {
                    await DisplayAlert("Внимание", "Пожалуйста, введите название истории", "OK");
                    return;
                }

                SaveButton.IsEnabled = false;
                SaveButton.Text = "Сохранение...";

                var story = new Story
                {
                    Title = TitleEntry.Text.Trim(),
                    Content = ContentEditor.Text?.Trim(),
                    ImageData = _imageData,
                    ImagePath = _imagePath,
                    Coordinates = _selectedCoordinates,
                    City = _selectedCity,
                    CreatedDate = DateTime.Now
                };

                var result = await App.Database.SaveStoryAsync(story);

                if (result > 0)
                {
                    await DisplayAlert("Успех", "История успешно сохранена!", "OK");
                    MessagingCenter.Send(this, "RefreshStories");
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

        private async void OnButtonPressed(object sender, EventArgs e)
        {
            if (sender is VisualElement button) await button.ScaleTo(0.9, 50, Easing.CubicIn);
        }

        private async void OnButtonReleased(object sender, EventArgs e)
        {
            if (sender is VisualElement button) await button.ScaleTo(1, 50, Easing.CubicOut);
        }
    }
}
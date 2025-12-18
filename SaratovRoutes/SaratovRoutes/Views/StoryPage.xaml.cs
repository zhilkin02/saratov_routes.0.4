using System;
using System.IO;
using System.Threading.Tasks;
using System.Net;
using Xamarin.Forms;
using SaratovRoutes.Models;
using SaratovRoutes.Services;
using Xamarin.Essentials;
using SaratovRoutes;
using System.Net.Http;
using System.Diagnostics;

namespace SaratovRoutes.Views
{
    public partial class StoryPage : ContentPage
    {
        private Story _story;

        public StoryPage(Story story)
        {
            InitializeComponent();
            _story = story;

            // Загружаем данные истории
            LoadStory();
        }

        protected override void OnAppearing()
        {
            LoadMapIfNeeded();
            base.OnAppearing();
           
        }

        private void LoadStory()
        {
            try
            {
                Console.WriteLine($"=== Загрузка истории: {_story?.Title} ===");
                Console.WriteLine($"Координаты: {_story?.Coordinates}");
                Console.WriteLine($"Город: {_story?.City}");
                Console.WriteLine($"ImageData null: {_story?.ImageData == null}");
                Console.WriteLine($"ImageData length: {_story?.ImageData?.Length ?? 0}");

                // Устанавливаем заголовок страницы
                Title = _story.Title.Length > 20
                    ? _story.Title.Substring(0, 20) + "..."
                    : _story.Title;

                // Заголовок
                TitleLabel.Text = _story.Title;

                // Дата создания
                DateLabel.Text = $"Создано: {_story.CreatedDate:dd.MM.yyyy HH:mm}";
                FooterDateLabel.Text = _story.CreatedDate.ToString("dd.MM.yyyy HH:mm");

                // Описание
                ContentLabel.Text = string.IsNullOrEmpty(_story.Content) ? "Нет описания" : _story.Content;

                // Изображение
                if (_story.ImageData != null && _story.ImageData.Length > 0)
                {
                    try
                    {
                        Console.WriteLine("Загружаем изображение...");
                        StoryImage.Source = ImageSource.FromStream(() =>
                            new MemoryStream(_story.ImageData));
                        ImageFrame.IsVisible = true;
                        Console.WriteLine("Изображение загружено успешно");
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Ошибка загрузки изображения: {ex.Message}");
                        ImageFrame.IsVisible = false;
                    }
                }
                else
                {
                    Console.WriteLine("Изображение отсутствует");
                    ImageFrame.IsVisible = false;
                }

                // Местоположение
                if (!string.IsNullOrEmpty(_story.City))
                {
                    Console.WriteLine($"Установлен город: {_story.City}");
                    LocationLabel.Text = _story.City;
                    LocationContainer.IsVisible = true;
                }
                else
                {
                    Console.WriteLine("Город не указан");
                    LocationContainer.IsVisible = false;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка в LoadStory: {ex.Message}");
                DisplayAlert("Ошибка", $"Не удалось загрузить историю: {ex.Message}", "OK");
            }
        }

        private void LoadMapIfNeeded()
        {
            try
            {
                Console.WriteLine($"=== Загрузка карты ===");
                Console.WriteLine($"Координаты есть: {!string.IsNullOrEmpty(_story.Coordinates)}");
                Console.WriteLine($"Координаты: {_story.Coordinates}");
                Console.WriteLine($"MapContainer до: {MapContainer.IsVisible}");
                Console.WriteLine($"StoryMap до: {StoryMap != null}");

                // Если есть координаты, показываем карту
                if (!string.IsNullOrEmpty(_story.Coordinates))
                {
                    ShowMap();
                }
                else
                {
                    Console.WriteLine("Координаты отсутствуют, карта не будет показана");
                    MapContainer.IsVisible = false;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка в LoadMapIfNeeded: {ex.Message}");
                MapContainer.IsVisible = false;
            }
        }

        private void ShowMap()
        {
            try
            {
                // Просто используем координаты как есть
                string coordinates = _story.Coordinates;
                MapContainer.IsVisible = true;

                // Создаем HTML для карты
                string safeTitle = System.Net.WebUtility.HtmlEncode(_story.Title);

                string htmlContent = $@"
        <!DOCTYPE html>
        <html>
        <head>
            <meta charset='utf-8'>
            <meta name='viewport' content='width=device-width, initial-scale=1.0'>
            <script src='https://api-maps.yandex.ru/2.1/?apikey=b9ab7df0-cc81-43ff-ad44-a9f227e9ea53&lang=ru_RU' type='text/javascript'></script>
            <style>
                html, body {{ margin: 0; padding: 0; height: 100%; width: 100%; }}
                #map {{ width: 100%; height: 100%; }}
            </style>
        </head>
        <body>
            <div id='map'></div>
            <script>
                ymaps.ready(init);
                
                function init() {{
                    // Координаты из C# кода
                    var coords = '{coordinates}'.split(',');
                    var lat = coords.length > 0 ? parseFloat(coords[0]) || 51.505154 : 51.505154;
                    var lon = coords.length > 1 ? parseFloat(coords[1]) || 45.924671 : 45.924671;
                    
                    var map = new ymaps.Map('map', {{
                        center: [lat, lon],
                        zoom: 15,
                        controls: ['zoomControl']
                    }});
                    
                    var placemark = new ymaps.Placemark([lat, lon], {{
                        balloonContent: '{safeTitle}',
                        hintContent: '{safeTitle}'
                    }}, {{
                        preset: 'islands#blueCircleIcon',
                        iconColor: '#4A89F3'
                    }});
                    
                    map.geoObjects.add(placemark);
                    
                    // Автоматически открываем балун
                    setTimeout(function() {{
                        placemark.balloon.open();
                    }}, 500);
                }}
            </script>
        </body>
        </html>";

                StoryMap.Source = new HtmlWebViewSource { Html = htmlContent };
            }
            catch (Exception)
            {
                MapContainer.IsVisible = false;
            }
        }

        // Обработка нажатия на местоположение
        private async void OnLocationTapped(object sender, EventArgs e)
{
    if (!string.IsNullOrEmpty(_story.Coordinates))
    {
        var action = await DisplayActionSheet(
            "Действия с местоположением",
            "Отмена",
            null,
            "Открыть на карте",
            "Скопировать координаты");

        switch (action)
        {
            case "Открыть на карте":
                OpenInMaps();
                break;
            case "Скопировать координаты":
                await CopyCoordinates();
                break;
        }
    }
}

private async void OpenInMaps()
{
    try
    {
        var coords = _story.Coordinates.Split(',');
        if (coords.Length == 2 &&
            double.TryParse(coords[0].Trim(), out double lat) &&
            double.TryParse(coords[1].Trim(), out double lon))
        {
            var location = new Location(lat, lon);
            var options = new MapLaunchOptions
            {
                Name = _story.Title,
                NavigationMode = NavigationMode.None
            };

            await Map.OpenAsync(location, options);
        }
        else
        {
            await DisplayAlert("Ошибка", "Неверный формат координат", "OK");
        }
    }
    catch (Exception ex)
    {
        await DisplayAlert("Ошибка", $"Не удалось открыть карту: {ex.Message}", "OK");
    }
}

private async Task CopyCoordinates()
{
    try
    {
        await Clipboard.SetTextAsync(_story.Coordinates);
        await DisplayAlert("Успех", "Координаты скопированы в буфер обмена", "OK");
    }
    catch (Exception ex)
    {
        await DisplayAlert("Ошибка", $"Не удалось скопировать координаты: {ex.Message}", "OK");
    }
}

// Редактирование истории
private async void OnEditClicked(object sender, EventArgs e)
{
    await DisplayAlert("Редактирование", "Функция редактирования будет добавлена позже", "OK");
}

// Удаление истории
private async void OnDeleteClicked(object sender, EventArgs e)
{
    bool answer = await DisplayAlert(
        "Подтверждение",
        "Вы уверены, что хотите удалить эту историю?",
        "Да",
        "Нет");

    if (answer)
    {
        try
        {
            // Удаляем историю из базы данных
            if (App.Database != null)
            {
                await App.Database.DeleteStoryAsync(_story);

                // Отправляем сообщение об обновлении списка
                MessagingCenter.Send(this, "RefreshStories");

                await DisplayAlert("Успех", "История удалена", "OK");
                await Navigation.PopAsync();
            }
            else
            {
                await DisplayAlert("Ошибка", "База данных не доступна", "OK");
            }
        }
        catch (Exception ex)
        {
            await DisplayAlert("Ошибка", $"Не удалось удалить историю: {ex.Message}", "OK");
        }
    }
}

protected override void OnDisappearing()
{
    base.OnDisappearing();

    // Очищаем ресурсы карты
    if (StoryMap != null)
    {
        StoryMap.Source = null;
    }
}
    }
}
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using Newtonsoft.Json;
using Xamarin.Forms;
using Xamarin.Forms.Xaml;
using SaratovRoutes.Models;
using Xamarin.Essentials;
using SaratovRoutes.Services; // Добавляем сервис для работы с Supabase


namespace SaratovRoutes.Views
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class AddRoutePage : ContentPage
    {

        private readonly RoutesPage _routesPage;
        private FileResult photo;

        public string[] times = { "До 30 минут", "30-60 минут", "1-3 часа", "3-4 часа", "более 4 часов" };

        public AddRoutePage(RoutesPage routesPage)
        {

            InitializeComponent();
            TimePicker.ItemsSource = times;
            _routesPage = routesPage;

            MapInit();

        }

        private async void MapInit()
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
                    var coordinatesArray = [];
                    var placemarksArray = [];
                    var map;
                    var userCoords = {centerCoords};
                    function init() {{
                        map = new ymaps.Map(""map"", {{
                            center: userCoords,
                            zoom: 12
                        }});
                        map.events.add('click', function (e) {{
                            var coords = e.get('coords');
                            coordinatesArray.push(coords);
                            var placemark = new ymaps.Placemark(coords, {{
                                balloonContent: 'Место клика: ' + coords,
                                iconContent: coordinatesArray.length
                            }}, {{
                                preset: 'islands#blueCircleIcon'
                            }});
                            map.geoObjects.add(placemark);
                            placemarksArray.push(placemark);
                            updateHiddenInput();
                            if (coordinatesArray.length === 1) {{
                                getCityName(coords);
                            }}
                        }});
                    }}
                    function updateHiddenInput() {{
                        var coordsString = coordinatesArray.map(function(coord) {{
                            return coord.join(',');
                        }}).join('|');
                        document.getElementById('coordsInput').value = coordsString;
                    }}
                    function getCityName(coords) {{
                        ymaps.geocode(coords).then(function (res) {{
                            var geoObject = res.geoObjects.get(0);
                            var city = geoObject.getLocalities().length ? geoObject.getLocalities()[0] : 'Город не найден';
                            document.getElementById('cityNameInput').value = city;
                        }});
                    }}
                    function removeLastPoint() {{
                        if (coordinatesArray.length > 0) {{
                            coordinatesArray.pop();
                            var lastPlacemark = placemarksArray.pop();
                            map.geoObjects.remove(lastPlacemark);
                            updateHiddenInput();
                        }}
                    }}
                </script>
                <input type=""hidden"" id=""coordsInput"" />
                <input type=""hidden"" id=""cityNameInput"" />
            </body>
            </html>";

            MapView.Source = new HtmlWebViewSource { Html = htmlContent };
        }

        private async void OnSelectImageClicked(object sender, EventArgs e)
        {
            try
            {
                photo = await FilePicker.PickAsync(new PickOptions
                {
                    FileTypes = FilePickerFileType.Images
                });

                if (photo != null)
                {
                    var stream = await photo.OpenReadAsync();
                    SelectedImage.Source = ImageSource.FromStream(() => stream);
                }
            }
            catch (Exception ex)
            {
                await DisplayAlert("Ошибка", $"Не удалось выбрать изображение: {ex.Message}", "OK");
            }
        }

        private async void OnAddRouteClicked(object sender, EventArgs e)
        {
            var coords = await MapView.EvaluateJavaScriptAsync("document.getElementById('coordsInput').value;");
            var cityName = await MapView.EvaluateJavaScriptAsync("document.getElementById('cityNameInput').value;");


            if (string.IsNullOrEmpty(coords) || string.IsNullOrEmpty(RouteName.Text) || photo == null)
            {
                await DisplayAlert("Ошибка", "Название маршрута, хотя бы одна точка на карте и изображение обязательны.", "OK");
                return;
            }

            try
            {
                string imageUrl = string.Empty;
                var stream = await photo.OpenReadAsync();
                var memoryStream = new MemoryStream();
                await stream.CopyToAsync(memoryStream);
                var bytes = memoryStream.ToArray();

                var fileName = $"{Guid.NewGuid()}{Path.GetExtension(photo.FileName)}";

                await SupabaseService.Instance.Storage.From("route_images").Upload(bytes, fileName);

                imageUrl = SupabaseService.Instance.Storage.From("route_images").GetPublicUrl(fileName);


                string routeType = CheckBox.IsChecked ? "adminning" : "private";
                var newRoute = new Route
                {
                    UserId = SupabaseService.Instance.Auth.CurrentUser.Id,
                    Time = TimePicker.SelectedItem.ToString(),
                    Title = RouteName.Text,
                    Type = routeType,
                    City = cityName,
                    ImageUrl = imageUrl,
                    ImagesGallery = new string[] { imageUrl },
                    Description = RouteDescription.Text,
                    Coordinates = coords
                };

                await SupabaseService.Instance.From<Route>().Insert(newRoute);

                MessagingCenter.Send(this, "RefreshRoutes");

                await Navigation.PopAsync();
            }
            catch (Exception ex)
            {
                await DisplayAlert("Ошибка сохранения", $"Не удалось сохранить маршрут: {ex.Message}", "OK");
            }

        }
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

        private void OnRemoveLastPointClicked(object sender, EventArgs e)
        {
            MapView.EvaluateJavaScriptAsync("removeLastPoint();");
        }
    }
}

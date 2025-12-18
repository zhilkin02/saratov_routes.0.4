using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SaratovRoutes.Models;
using Xamarin.Forms;
using Xamarin.Forms.Xaml;
using Newtonsoft.Json;
using System.IO;
using System.Reflection;
using System.Globalization;
using Xamarin.Essentials;

using SaratovRoutes.Services; // Используем сервис Supabase

namespace SaratovRoutes.Views
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class RoutesPage : ContentPage
    {
        public List<Route> allRoutes = new List<Route>();

        public RoutesPage()
        {
            NavigationPage.SetHasNavigationBar(this, false);
            InitializeComponent();

            MessagingCenter.Subscribe<AddRoutePage>(this, "RefreshRoutes", async (sender) =>
            {
                await ViewRoutes();
            });
        }

        public async Task ViewRoutes()
        {
            try
            {
                var response = await SupabaseService.Instance.From<Route>().Get();
               // allRoutes = response.Models.ToList();

                 var allRoutesFromDb = response.Models.ToList();
                var userId = SupabaseService.Instance.Auth.CurrentUser?.Id;
                var userEmail = SupabaseService.Instance.Auth.CurrentUser?.Email;

                if (userId != null)
                {
                    // проверка
                    Console.WriteLine("============== "+userEmail+" =============");

                    foreach (var item in allRoutesFromDb)
                    {
                        Console.WriteLine(item.Title +":"+item.UserId + " и "+ userId);
                    }
                    Console.WriteLine("===========================");


                    allRoutes = allRoutesFromDb.Where(r => 
                        r.Type == "default" || 
                        r.Type == "approved" || 
                        ((r.Type == "privat" || r.Type == "adminning") && r.UserId == userId)
                    ).ToList();

                    Console.WriteLine("=========allRoutes1==================");

                    foreach (var item in allRoutes)
                    {
                        Console.WriteLine(item.Title + ":" + item.UserId + " и " + userId);
                    }
                    Console.WriteLine("===========allRoutes1================");
                }
                else
                {
                    allRoutes = allRoutesFromDb.Where(r => r.Type == "default" || r.Type == "approved").ToList();

                    Console.WriteLine("=========allRoutes2==================");

                    foreach (var item in allRoutes)
                    {
                        Console.WriteLine(item.Title + ":" + item.UserId + " и " + userId);
                    }
                    Console.WriteLine("===========allRoutes2================");
                }


                Location userLocation = null;
                try
                {
                    var request = new GeolocationRequest(GeolocationAccuracy.Medium);
                    userLocation = await Geolocation.GetLocationAsync(request);
                }
                catch (Exception geoEx)
                {
                    Console.WriteLine($"Не удалось получить геолокацию: {geoEx.Message}");
                }

                if (userLocation != null && allRoutes.Any(r => !string.IsNullOrEmpty(r.Coordinates)))
                {
                    var routeDistances = new Dictionary<long, double>();

                    foreach (var route in allRoutes)
                    {
                        double distance = double.MaxValue;

                        if (!string.IsNullOrEmpty(route.Coordinates))
                        {
                            var firstPoint = route.Coordinates.Split('|').FirstOrDefault();
                            if (!string.IsNullOrEmpty(firstPoint))
                            {
                                var coords = firstPoint.Split(',');
                                if (coords.Length == 2 &&
                                    double.TryParse(coords[0], NumberStyles.Any, CultureInfo.InvariantCulture, out double lat) &&
                                    double.TryParse(coords[1], NumberStyles.Any, CultureInfo.InvariantCulture, out double lon))
                                {
                                    var routeLocation = new Location(lat, lon);
                                    distance = Location.CalculateDistance(userLocation, routeLocation, DistanceUnits.Kilometers);
                                }
                            }
                        }

                        routeDistances[route.Id] = distance;
                    }

                    allRoutes = allRoutes.OrderBy(r =>
                    {
                        if (routeDistances.TryGetValue(r.Id, out double distance))
                            return distance;
                        return double.MaxValue;
                    }).ToList();
                }

                Device.BeginInvokeOnMainThread(() =>
                {
                    RouteView.ItemsSource = allRoutes;
                    LoadCities();
                    LoadDurations();
                    FilterRoutes();
                });
            }
            catch (Exception ex)
            {
                await DisplayAlert("Ошибка загрузки", $"Не удалось загрузить маршруты: {ex.Message}", "OK");
            }
        }

        private void LoadDurations()
        {
            var durations = allRoutes.Select(route => route.Time).Where(t => !string.IsNullOrEmpty(t)).Distinct().ToList();
            DurationPicker.ItemsSource = durations;
        }

        private void LoadCities()
        {
            if (allRoutes != null && allRoutes.Any())
            {
                var cities = allRoutes.Select(route => route.City)
                                      .Where(c => !string.IsNullOrEmpty(c))
                                      .Distinct()
                                      .OrderBy(c => c)
                                      .ToList();
                CityPicker.ItemsSource = cities;

            }
            else
            {
                CityPicker.ItemsSource = new List<string>();
            }
        }

        private void FilterRoutes()
        {
            string selectedCity = CityPicker.SelectedItem?.ToString();
            string searchText = RouteSearchBar.Text?.ToLower() ?? string.Empty;
            string selectedDuration = DurationPicker.SelectedItem?.ToString();

            var filteredRoutes = allRoutes.Where(route =>
                (string.IsNullOrWhiteSpace(selectedCity) || route.City == selectedCity) &&
                (string.IsNullOrWhiteSpace(searchText) || route.Title.ToLower().Contains(searchText)) &&
                (string.IsNullOrWhiteSpace(selectedDuration) || route.Time == selectedDuration)
            ).ToList();

            RouteView.ItemsSource = filteredRoutes;
        }

        private async void OnItemSelected(object sender, SelectionChangedEventArgs e)
        {
            if (e.CurrentSelection.FirstOrDefault() is Route selectedRoute)
            {
                await Navigation.PushAsync(new RoutePage(selectedRoute));
            }
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();
            await ViewRoutes();

            bool isLoggedIn = SupabaseService.Instance.Auth.CurrentSession != null;
            AddButton.IsVisible = isLoggedIn;
            CreateStoryButtonFrame.IsVisible = isLoggedIn;
            ButtonFavorites.IsVisible = isLoggedIn;
        }

        private void OnCitySelected(object sender, EventArgs e) => FilterRoutes();
        private void OnSearchBarTextChanged(object sender, TextChangedEventArgs e) => FilterRoutes();
        private void OnClearFilterClicked(object sender, EventArgs e)
        {
            CityPicker.SelectedItem = null;
            FilterRoutes();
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

        private async void ButtonMap_Clicked(object sender, EventArgs e)
        {
            MapPage newPage = new MapPage();
            await Navigation.PushAsync(newPage);
        }

        private async void ButtonWeather_Clicked(object sender, EventArgs e)
        {
            WeatherPage newPage = new WeatherPage();
            await Navigation.PushAsync(newPage);
        }

        private async void ButtonAdd_Clicked(object sender, EventArgs e)
        {
            AddRoutePage newPage = new AddRoutePage(this);

            await Navigation.PushAsync(newPage);
        }
        private async void ButtonFavorites_Clicked(object sender, EventArgs e)
        {
            FavoritesPage newPage = new FavoritesPage();

            await Navigation.PushAsync(newPage);
        }
        private async void CreateStory_Clicked(object sender, EventArgs e)
        {

            StoriesPage newPage = new StoriesPage();

            await Navigation.PushAsync(newPage);
        }

        private void OnRouteAdded(object sender, EventArgs e)
        {
            ViewRoutes();
            Console.WriteLine("Route added event triggered.");
        }

        public class OldRoute
        {
            public int Id { get; set; }
            public string Title { get; set; }
            public string Description { get; set; }
            public string City { get; set; }
            public string time { get; set; }
            public string Coordinates { get; set; }
            public string Type { get; set; }
            public string ImagesGallery { get; set; }
            public string ImageUrl { get; set; }
        }

        private async void OnMigrateDataClicked(object sender, EventArgs e)
        {
            var button = sender as Button;
            if (button.Text == "Готово") return;

            bool confirm = await DisplayAlert("Перенос данных", "Вы уверены, что хотите перенести все локальные маршруты в базу данных? Эту операцию нужно выполнить только ОДИН РАЗ.", "Да, перенести", "Отмена");

            if (!confirm) return;

            button.IsEnabled = false;
            button.Text = "Перенос...";

            try
            {
                var assembly = IntrospectionExtensions.GetTypeInfo(typeof(RoutesPage)).Assembly;
                string jsonFileName = "Routes.json";
                string jsonContent = "";
                using (Stream stream = assembly.GetManifestResourceStream($"{assembly.GetName().Name}.Resources.{jsonFileName}"))
                {
                    if (stream == null) throw new Exception("Файл Routes.json не найден в ресурсах.");
                    using (var reader = new StreamReader(stream))
                    {
                        jsonContent = await reader.ReadToEndAsync();
                    }
                }

                var oldRoutes = JsonConvert.DeserializeObject<List<OldRoute>>(jsonContent);

                var newRoutesToInsert = oldRoutes.Select(old => new SaratovRoutes.Models.Route
                {
                    Title = old.Title,
                    Description = old.Description,
                    City = old.City,
                    Time = old.time,
                    Coordinates = old.Coordinates,
                    Type = old.Type,
                    ImageUrl = old.ImagesGallery,
                    ImagesGallery = new string[] { old.ImageUrl }
                }).ToList();

                await SupabaseService.Instance.From<SaratovRoutes.Models.Route>().Insert(newRoutesToInsert);

                await DisplayAlert("Успех!", $"{newRoutesToInsert.Count} маршрутов было перенесено в базу данных.", "Отлично!");
                button.Text = "Готово";

                await ViewRoutes();
            }
            catch (Exception ex)
            {
                await DisplayAlert("Ошибка переноса", ex.Message, "OK");
                button.IsEnabled = true;
                button.Text = "Перенести данные в БД";
            }
        }

        private void OnDurationSelected(object sender, EventArgs e)
        {
            FilterRoutes();
        }

        private void OnClearDurationFilterClicked(object sender, EventArgs e)
        {
            DurationPicker.SelectedItem = null;
            FilterRoutes();
        }

        private bool _filtersExpanded = true;

        // Обработчик нажатия кнопки
        private void OnToggleFiltersClicked(object sender, EventArgs e)
        {
            _filtersExpanded = !_filtersExpanded;

            // Анимация
            FiltersContent.IsVisible = _filtersExpanded;

            // Меняем стрелку
            if (sender is Button button)
            {
                button.Text = _filtersExpanded ? "▲" : "▼";
            }

            // Анимация плавного появления/скрытия
            // Если нужно плавное скрытие:
            // await FiltersContent.FadeTo(_filtersExpanded ? 1 : 0, 250);
            // FiltersContent.IsVisible = _filtersExpanded;
        }


    }
}

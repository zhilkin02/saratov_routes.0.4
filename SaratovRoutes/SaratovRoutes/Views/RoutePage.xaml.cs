using Newtonsoft.Json;
using SaratovRoutes.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Xamarin.Forms;
using Xamarin.Forms.Xaml;
using SaratovRoutes.Services;

namespace SaratovRoutes.Views
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class RoutePage : ContentPage
    {
        private Route _route;
        private bool isFavorite = false;
        private FavoriteRoute favorite;

        public RoutePage(Route route)
        {
            InitializeComponent();
            _route = route;
            BindingContext = route;

            var images = new List<string>();
            if (!string.IsNullOrEmpty(_route.ImageUrl))
            {
                images.Add(_route.ImageUrl);
            }
            if (_route.ImagesGallery != null)
            {
                images.AddRange(_route.ImagesGallery.Where(img => !string.IsNullOrEmpty(img)));
            }
            if (images.Any())
            {
                ImagesCarousel.ItemsSource = images;
            }
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();
            if (SupabaseService.Instance.Auth.CurrentSession != null)
            {
                FavoriteButton.IsVisible = true;
                await CheckIfFavorite();

                bool isOwner = !string.IsNullOrWhiteSpace(_route.UserId) && SupabaseService.Instance.Auth.CurrentUser.Id == _route.UserId;
                bool isUserModifiable = _route.Type == "Privat" || _route.Type == "adminning";

                if (isOwner && isUserModifiable)
                {
                    DeleteButton.IsVisible = true;
                    ModerateButton.IsVisible = true;
                }
                else
                {
                    DeleteButton.IsVisible = false;
                    ModerateButton.IsVisible = false;
                }
            }
            else
            {
                FavoriteButton.IsVisible = false;
                DeleteButton.IsVisible = false;
                ModerateButton.IsVisible = false;
            }
        }

        private async Task CheckIfFavorite()
        {
            try
            {
                var userId = SupabaseService.Instance.Auth.CurrentUser.Id;
                var response = await SupabaseService.Instance
                    .From<FavoriteRoute>()
                    .Filter("user_id", Postgrest.Constants.Operator.Equals, userId)
                    .Filter("route_id", Postgrest.Constants.Operator.Equals, _route.Id.ToString())
                    .Get();

                favorite = response.Models.FirstOrDefault();

                if (favorite != null)
                {
                    isFavorite = true;
                    FavoriteButton.Source = "favorites_2.png";
                }
                else
                {
                    isFavorite = false;
                    FavoriteButton.Source = "favorites_1.png";
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка проверки статуса избранного: {ex.Message}");
                isFavorite = false;
                FavoriteButton.Source = "favorites_1.png";
            }
        }

        private async void FavoriteButton_Clicked(object sender, EventArgs e)
        {
            FavoriteButton.IsEnabled = false;

            try
            {
                if (isFavorite)
                {
                    if (favorite != null)
                    {
                        await SupabaseService.Instance.From<FavoriteRoute>().Delete(favorite);
                        favorite = null;
                        isFavorite = false;
                        FavoriteButton.Source = "favorites_1.png";
                    }
                }
                else
                {
                    var newFavorite = new FavoriteRoute
                    {
                        UserId = SupabaseService.Instance.Auth.CurrentUser.Id,
                        RouteId = _route.Id
                    };

                    var response = await SupabaseService.Instance.From<FavoriteRoute>().Insert(newFavorite);
                    favorite = response.Models.FirstOrDefault();
                    isFavorite = true;
                    FavoriteButton.Source = "favorites_2.png";
                }
            }
            catch (Exception ex)
            {
                await DisplayAlert("Ошибка", $"Не удалось обновить статус избранного: {ex.Message}", "OK");
            }
            finally
            {
                FavoriteButton.IsEnabled = true;
            }
        }

        private async void ButtonMapOpen_Clicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new MapPage(_route.Coordinates));
        }

        private async void ButtonDelete_Clicked(object sender, EventArgs e)
        {
            bool confirm = await DisplayAlert("Удаление", "Вы уверены, что хотите удалить этот маршрут?", "Да", "Нет");
            if (confirm)
            {
                try
                {
                    await SupabaseService.Instance.From<Route>().Where(r => r.Id == _route.Id).Delete();
                    await Navigation.PopAsync();
                }
                catch (Exception ex)
                {
                    await DisplayAlert("Ошибка", $"Не удалось удалить маршрут: {ex.Message}", "OK");
                }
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

        private async void ButtonModerate_Clicked(object sender, EventArgs e)
        {
            var email = "LitvinovArtem73@yandex.ru";
            var subject = Uri.EscapeUriString("Отправка маршрута на модерацию");
            var body = Uri.EscapeUriString($"Если хотите чтобы в маршруте использовались ваши изображения приложите их к письму\n Маршрут: {_route.Title}\nГород: {_route.City}\nВремя: {_route.Time}\nОписание: {_route.Description}\nКоординаты: {_route.Coordinates}");

            var mailtoUri = $"mailto:{email}?subject={subject}&body={body}";

            try
            {
                await Xamarin.Essentials.Launcher.OpenAsync(new Uri(mailtoUri));
            }
            catch (Exception ex)
            {
                await DisplayAlert("Ошибка", "Не удалось открыть почтовый клиент.", "ОК");
            }
        }
    }
}
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using SaratovRoutes.Models;
using SaratovRoutes.Services;
using Xamarin.Forms;
using Xamarin.Forms.Xaml;

namespace SaratovRoutes.Views
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class FavoritesPage : ContentPage
    {
        public FavoritesPage()
        {
            InitializeComponent();
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();
            await LoadFavorites();
        }

        private async Task LoadFavorites()
        {
            try
            {
                var userId = SupabaseService.Instance.Auth.CurrentUser?.Id;
                if (userId == null)
                {
                    await DisplayAlert("Ошибка", "Для просмотра избранного необходимо авторизоваться.", "OK");
                    return;
                }

                var response = await SupabaseService.Instance
                    .From<FavoriteRoute>()
                    .Select("*, route:routes(*)")
                    .Filter("user_id", Postgrest.Constants.Operator.Equals, userId)
                    .Get();

                var favoriteRoutes = response.Models.Select(f => f.Route).ToList();

                FavoritesCollectionView.ItemsSource = favoriteRoutes;
            }
            catch (Exception ex)
            {
                await DisplayAlert("Ошибка загрузки", $"Не удалось загрузить избранные маршруты: {ex.Message}", "OK");
            }
        }

        private async void OnFavoriteSelected(object sender, SelectionChangedEventArgs e)
        {
            if (e.CurrentSelection.FirstOrDefault() is Route selectedRoute)
            {
                await Navigation.PushAsync(new RoutePage(selectedRoute));
                ((CollectionView)sender).SelectedItem = null;
            }
        }
    }
}

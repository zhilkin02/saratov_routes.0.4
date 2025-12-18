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
    public partial class AdminRoutesPage : ContentPage
    {
        public AdminRoutesPage()
        {
            InitializeComponent();
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();
            await LoadRoutesForModeration();
        }

        private async Task LoadRoutesForModeration()
        {
            try
            {
                var routes = await SupabaseService.Instance
                    .From<Route>()
                    .Filter("type", Postgrest.Constants.Operator.Equals, "pending_moderation")
                    .Get();

                RoutesListView.ItemsSource = routes.Models;
            }
            catch (Exception ex)
            {
                await DisplayAlert("Ошибка", $"Не удалось загрузить маршруты для модерации: {ex.Message}", "OK");
            }
        }

        private async void OnRouteSelected(object sender, SelectedItemChangedEventArgs e)
        {
            if (e.SelectedItem is Route selectedRoute)
            {
                await Navigation.PushAsync(new RoutePage(selectedRoute));
                ((ListView)sender).SelectedItem = null;
            }
        }

        private async void OnRefreshing(object sender, EventArgs e)
        {
            await LoadRoutesForModeration();
            RoutesListView.IsRefreshing = false;
        }
    }
}

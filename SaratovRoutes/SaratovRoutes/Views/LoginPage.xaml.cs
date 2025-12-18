using System;
using Xamarin.Forms;
using Xamarin.Forms.Xaml;
using SaratovRoutes.Services;

namespace SaratovRoutes.Views
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class LoginPage : ContentPage
    {
        public LoginPage()
        {
            InitializeComponent();
        }

        private async void OnLoginButtonClicked(object sender, EventArgs e)
        {
            var email = EmailEntry.Text;
            var password = PasswordEntry.Text;

            if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
            {
                await DisplayAlert("Ошибка", "Пожалуйста, введите email и пароль.", "OK");
                return;
            }

            try
            {
                var session = await SupabaseService.Instance.Auth.SignIn(email, password);

                if (session != null)
                {
                    // Успешный вход. Заменяем страницу входа на главную.
                    Application.Current.MainPage = new NavigationPage(new RoutesPage());
                   // RoutesPage newPage = new RoutesPage();
                    //await Navigation.PushAsync((Page)newPage);
                }
                else
                {
                    await DisplayAlert("Ошибка входа", "Неверный email или пароль.", "OK");
                }
            }
            catch (Exception ex)
            {
                await DisplayAlert("Ошибка", $"Произошла ошибка. \n Не правильный логин или пароль: {ex.Message}", "OK");
            }
        }

        private async void OnRegisterButtonClicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new RegisterPage());
        }

        private async void OnSkipButtonClicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new MainPage());
        }

        private async void OnDelButtonClicked(object sender, EventArgs e)
        {
             Navigation.RemovePage(this);
        }
    }
}

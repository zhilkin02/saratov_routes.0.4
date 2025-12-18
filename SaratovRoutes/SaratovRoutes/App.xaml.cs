using SaratovRoutes.Services;
using SaratovRoutes.Views;
using System;
using System.IO;
using System.Threading.Tasks;
using Xamarin.Forms;

namespace SaratovRoutes
{
    public partial class App : Application
    {
        public static DatabaseService Database { get; private set; }

        public App()
        {
            InitializeComponent();

            // Инициализируем базу данных
            InitializeDatabase();

            // Устанавливаем временную пустую страницу на время проверки авторизации
            MainPage = new ContentPage();

            // Запускаем асинхронную инициализацию приложения
            _ = InitializeApp();
        }

        private async Task InitializeApp()
        {
            try
            {
                // Асинхронно пытаемся восстановить сессию пользователя
                await SupabaseService.Instance.Auth.RetrieveSessionAsync();
            }
            catch (Exception ex)
            {
                // Это ожидаемое поведение, если сессия не найдена (например, при первом запуске)
                Console.WriteLine($"Не удалось восстановить сессию: {ex.Message}");
            }

            // Переключаемся на основной поток для обновления пользовательского интерфейса
            Device.BeginInvokeOnMainThread(() =>
            {
                // Проверяем наличие активной сессии ПОСЛЕ попытки её восстановления
                if (SupabaseService.Instance.Auth.CurrentSession != null)
                {
                    // Если пользователь авторизован, открываем страницу с маршрутами
                    MainPage = new NavigationPage(new RoutesPage());
                }
                else
                {
                    // Если пользователь не авторизован, открываем главную страницу
                    MainPage = new NavigationPage(new MainPage());
                }
            });
        }

        private void InitializeDatabase()
        {
            try
            {
                string dbPath = Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                    "saratovroutes.db3");

                Database = new DatabaseService(dbPath);
                Database.InitializeTables();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка инициализации базы данных: {ex.Message}");
            }
        }

        protected override void OnStart()
        {
        }

        protected override void OnSleep()
        {
        }

        protected override void OnResume()
        {
        }
    }
}

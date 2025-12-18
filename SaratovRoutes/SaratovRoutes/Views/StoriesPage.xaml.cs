using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using SaratovRoutes.Models;
using Xamarin.Forms;
using Xamarin.Forms.Xaml;

namespace SaratovRoutes.Views
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class StoriesPage : ContentPage
    {
        private ObservableCollection<Story> _stories;

        public StoriesPage()
        {
            InitializeComponent();

            // Инициализируем коллекцию историй
            _stories = new ObservableCollection<Story>();
            StoriesView.ItemsSource = _stories;

            // Загружаем истории при создании страницы
            LoadStories();
        }

        protected override void OnAppearing()
        {
            base.OnAppearing();

            // Загружаем истории каждый раз при открытии страницы
            LoadStories();

            // Подписываемся на сообщения об обновлении историй
            MessagingCenter.Subscribe<CreateStoryPage>(this, "RefreshStories", (sender) =>
            {
                LoadStories();
            });

            MessagingCenter.Subscribe<StoryPage>(this, "RefreshStories", (sender) =>
            {
                LoadStories();
            });
        }

        protected override void OnDisappearing()
        {
            base.OnDisappearing();

            // Отписываемся от сообщений
            MessagingCenter.Unsubscribe<CreateStoryPage>(this, "RefreshStories");
            MessagingCenter.Unsubscribe<StoryPage>(this, "RefreshStories");
        }

        private async void LoadStories()
        {
            try
            {
                // Показываем индикатор загрузки
                StoriesView.IsVisible = false;
                // (опционально) можно добавить ActivityIndicator

                // Очищаем текущий список
                _stories.Clear();

                // Проверяем, есть ли база данных в приложении
                if (App.Database != null)
                {
                    // Загружаем истории из базы данных
                    var storiesList = await App.Database.GetStoriesAsync();

                    // Сортируем по дате (новые сверху) и добавляем в коллекцию
                    foreach (var story in storiesList.OrderByDescending(s => s.CreatedDate))
                    {
                        _stories.Add(story);
                    }
                }
                else
                {
                    // Если база данных не настроена, используем временные данные
                    await LoadSampleStories();
                }

                // Обновляем заголовок страницы с количеством историй
                UpdateTitle();
            }
            catch (Exception ex)
            {
                await DisplayAlert("Ошибка", $"Не удалось загрузить истории: {ex.Message}", "OK");
            }
            finally
            {
                // Показываем список
                StoriesView.IsVisible = true;
            }
        }

        private async Task LoadSampleStories()
        {
            try
            {
                // Создаем тестовые истории для демонстрации
                var sampleStories = new[]
                {
                    new Story
                    {
                        Id = 1,
                        Title = "Первая история",
                        Content = "Это моя первая история в приложении",
                        CreatedDate = DateTime.Now.AddDays(-1)
                    },
                    new Story
                    {
                        Id = 2,
                        Title = "Прогулка по Саратову",
                        Content = "Сегодня я посетил интересные места в Саратове",
                        CreatedDate = DateTime.Now.AddDays(-2)
                    },
                    new Story
                    {
                        Id = 3,
                        Title = "Мой любимый маршрут",
                        Content = "Хочу поделиться своим любимым маршрутом по городу",
                        CreatedDate = DateTime.Now.AddDays(-3)
                    },
                    new Story
                    {
                        Id = 4,
                        Title = "Исторический центр",
                        Content = "Посещение исторического центра Саратова оставило незабываемые впечатления",
                        CreatedDate = DateTime.Now.AddDays(-4)
                    },
                    new Story
                    {
                        Id = 5,
                        Title = "Прогулка по Волге",
                        Content = "Прекрасная прогулка по набережной Волги",
                        CreatedDate = DateTime.Now.AddDays(-5)
                    }
                };

                // Добавляем тестовые истории
                foreach (var story in sampleStories.OrderByDescending(s => s.CreatedDate))
                {
                    _stories.Add(story);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка загрузки тестовых историй: {ex.Message}");
            }

            await Task.CompletedTask;
        }

        private void UpdateTitle()
        {
            Title = $"Истории ({_stories.Count})";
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

        private async void OnStorySelected(object sender, SelectionChangedEventArgs e)
        {
            if (e.CurrentSelection.FirstOrDefault() is Story selectedStory)
            {
                // Снимаем выделение
                StoriesView.SelectedItem = null;

                // Переходим на страницу просмотра истории
                await Navigation.PushAsync(new StoryPage(selectedStory));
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

        private async void OnCreateStoryClicked(object sender, EventArgs e)
        {
            CreateStoryPage newPage = new CreateStoryPage();
            await Navigation.PushAsync(newPage);
        }
    }
}
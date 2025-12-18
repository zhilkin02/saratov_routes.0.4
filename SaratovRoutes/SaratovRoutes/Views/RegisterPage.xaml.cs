using System;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Xamarin.Forms;
using Xamarin.Forms.Xaml;
using SaratovRoutes.Services;

namespace SaratovRoutes.Views
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class RegisterPage : ContentPage
    {
        // Регулярные выражения для валидации
        private readonly Regex _emailRegex = new Regex(@"^[^@\s]+@[^@\s]+\.[^@\s]+$", RegexOptions.Compiled | RegexOptions.IgnoreCase);
        private readonly Regex _hasDigitRegex = new Regex(@"\d", RegexOptions.Compiled);
        private readonly Regex _hasSpecialCharRegex = new Regex(@"[!@#$%^&*()_+\-=\[\]{}|;:'"",.<>?/`~]", RegexOptions.Compiled);
        private readonly Regex _allowedCharsRegex = new Regex(@"^[a-zA-Zа-яА-ЯёЁ0-9!@#$%^&*()_+\-=\[\]{}|;:'"",.<>?/`~]+$", RegexOptions.Compiled);

        public RegisterPage()
        {
            InitializeComponent();

            // Подписываемся на события TextChanged
            EmailEntry.TextChanged += OnEmailEntryTextChanged;
            PasswordEntry.TextChanged += OnPasswordEntryTextChanged;
            PasswordEntry2.TextChanged += OnPasswordEntry2TextChanged;
        }

        #region Обработчики событий

        private async void OnRegisterButtonClicked(object sender, EventArgs e)
        {
            // Получаем кнопку
            var button = sender as Button;
            if (button == null) return;

            // Блокируем кнопку
            button.IsEnabled = false;
            string originalText = button.Text;
            button.Text = "Проверка...";

            try
            {
                // 1. Валидация полей
                if (!ValidateAllFields())
                {
                    button.IsEnabled = true;
                    button.Text = originalText;
                    return;
                }

                var email = EmailEntry.Text.Trim();
                var password = PasswordEntry.Text;

                // 2. Регистрация в Supabase
                button.Text = "Регистрация...";
                var session = await SupabaseService.Instance.Auth.SignUp(email, password);

                // 3. Обработка результата
                if (session != null && session.User != null)
                {
                    // Успешная регистрация
                    await DisplayAlert("✅ Регистрация успешна",
                        "Вы успешно зарегистрировались!\n\n" +
                        "На вашу почту отправлено письмо с подтверждением email адреса.\n\n" +
                        "Пожалуйста, проверьте вашу почту и следуйте инструкциям в письме.",
                        "OK");

                    // Возвращаемся на страницу входа
                    await Navigation.PopAsync();
                }
                else
                {
                    // Регистрация прошла, но требуется подтверждение
                    await DisplayAlert("✅ Проверьте почту",
                        "Регистрация завершена!\n\n" +
                        "Для активации аккаунта требуется подтверждение email.\n" +
                        "Проверьте вашу почту и следуйте инструкциям в письме.",
                        "OK");

                    await Navigation.PopAsync();
                }
            }
            catch (Exception ex)
            {
                // Обработка ошибок Supabase
                await HandleRegistrationError(ex);
            }
            finally
            {
                // Разблокируем кнопку
                button.IsEnabled = true;
                button.Text = originalText;
            }
        }

        private async void OnDelButtonClicked(object sender, EventArgs e)
        {
            // Возвращаемся на предыдущую страницу
            await Navigation.PopAsync();
        }

        #endregion

        #region Обработка ошибок регистрации

        private async Task HandleRegistrationError(Exception ex)
        {
            string errorMsg = ex.Message.ToLower();

            // Supabase сам проверяет дубликаты email
            if (errorMsg.Contains("user already registered") ||
                errorMsg.Contains("already exists") ||
                errorMsg.Contains("user already exists") ||
                errorMsg.Contains("duplicate") ||
                errorMsg.Contains("уже зарегистрирован"))
            {
                await DisplayAlert("❌ Пользователь уже существует",
                    "Этот email уже зарегистрирован в системе.\n\n" +
                    "Пожалуйста:\n" +
                    "1. Войдите в систему\n" +
                    "2. Восстановите пароль\n" +
                    "3. Используйте другой email",
                    "OK");
            }
            else if (errorMsg.Contains("invalid email") ||
                     errorMsg.Contains("invalid email format"))
            {
                await DisplayAlert("❌ Некорректный email",
                    "Введен некорректный email адрес.\n\n" +
                    "Примеры правильных email:\n" +
                    "• user@example.com\n" +
                    "• имя.фамилия@домен.рф",
                    "OK");
            }
            else if (errorMsg.Contains("weak password") ||
                     errorMsg.Contains("password is too weak") ||
                     errorMsg.Contains("password should be at least"))
            {
                await DisplayAlert("❌ Слабый пароль",
                    "Пароль не соответствует требованиям безопасности.\n\n" +
                    "Убедитесь, что пароль:\n" +
                    "• Содержит от 6 до 8 символов\n" +
                    "• Содержит хотя бы одну цифру\n" +
                    "• Содержит хотя бы один спецсимвол",
                    "OK");
            }
            else if (errorMsg.Contains("rate limit") ||
                     errorMsg.Contains("too many requests"))
            {
                await DisplayAlert("⚠️ Слишком много запросов",
                    "Превышено количество попыток регистрации.\n\n" +
                    "Пожалуйста, подождите 5 минут и попробуйте снова.",
                    "OK");
            }
            else if (errorMsg.Contains("network") ||
                     errorMsg.Contains("connection") ||
                     errorMsg.Contains("timeout"))
            {
                await DisplayAlert("⚠️ Проблема с сетью",
                    "Не удалось подключиться к серверу.\n\n" +
                    "Проверьте:\n" +
                    "• Подключение к интернету\n" +
                    "• Настройки сети",
                    "OK");
            }
            else
            {
                // Общая ошибка
                await DisplayAlert("❌ Ошибка регистрации",
                    $"Не удалось завершить регистрацию.\n\n" +
                    $"Ошибка: {ex.Message}",
                    "OK");
            }
        }

        #endregion

        #region Валидация полей

        private bool ValidateAllFields()
        {
            var email = EmailEntry.Text?.Trim() ?? "";
            var password = PasswordEntry.Text ?? "";
            var password2 = PasswordEntry2.Text ?? "";

            // Проверка заполненности всех полей
            if (string.IsNullOrWhiteSpace(email))
            {
                DisplayAlert("❌ Заполните поле", "Введите email адрес", "OK");
                HighlightField(EmailEntry, false);
                return false;
            }

            if (string.IsNullOrWhiteSpace(password))
            {
                DisplayAlert("❌ Заполните поле", "Введите пароль", "OK");
                HighlightField(PasswordEntry, false);
                return false;
            }

            if (string.IsNullOrWhiteSpace(password2))
            {
                DisplayAlert("❌ Заполните поле", "Повторите пароль", "OK");
                HighlightField(PasswordEntry2, false);
                return false;
            }

            // Проверка email
            if (!IsValidEmail(email))
            {
                DisplayAlert("❌ Некорректный email",
                    "Введите корректный email адрес.\n\n" +
                    "Примеры правильных email:\n" +
                    "• user@example.com\n" +
                    "• имя.фамилия@домен.рф\n" +
                    "• test123@mail.ru",
                    "OK");
                HighlightField(EmailEntry, false);
                return false;
            }

            // Проверка пароля
            var passwordValidation = ValidatePassword(password);
            if (!passwordValidation.IsValid)
            {
                DisplayAlert("❌ Требования к паролю",
                    passwordValidation.ErrorMessage,
                    "OK");
                HighlightField(PasswordEntry, false);
                return false;
            }

            // Проверка совпадения паролей
            if (!DoPasswordsMatch())
            {
                DisplayAlert("❌ Пароли не совпадают",
                    "Введенные пароли не совпадают.\n\n" +
                    "Пожалуйста, убедитесь что вы ввели одинаковые пароли в оба поля.",
                    "OK");
                HighlightField(PasswordEntry, false);
                HighlightField(PasswordEntry2, false);
                return false;
            }

            return true;
        }

        private void HighlightField(Entry entry, bool isValid)
        {
            if (entry?.Parent is Frame frame)
            {
                frame.BackgroundColor = isValid ?
                    Color.FromHex("#e8f5e8") : // Зеленый для валидного
                    Color.FromHex("#ffcccc");  // Красный для невалидного
            }
        }

        private bool IsValidEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                return false;

            return _emailRegex.IsMatch(email);
        }

        private (bool IsValid, string ErrorMessage) ValidatePassword(string password)
        {
            if (string.IsNullOrWhiteSpace(password))
                return (false, "Пароль не может быть пустым");

            // Проверка длины (6-8 символов)
            if (password.Length < 6 )
                return (false, "Длина пароля должна быть от 6 до 8 символов");

            // Проверка на наличие цифры
            if (!_hasDigitRegex.IsMatch(password))
                return (false, "Пароль должен содержать хотя бы одну цифру (0-9)");

            // Проверка на наличие спецсимвола
            if (!_hasSpecialCharRegex.IsMatch(password))
                return (false, "Пароль должен содержать хотя бы один спецсимвол: ! @ # $ % ^ & * ( ) _ + - = [ ] { } | ; : ' \" , . < > ? / ` ~");

            // Проверка на допустимые символы
            if (!_allowedCharsRegex.IsMatch(password))
                return (false, "Пароль может содержать только:\n• Русские и английские буквы\n• Цифры 0-9\n• Спецсимволы: ! @ # $ % ^ & * ( ) _ + - = [ ] { } | ; : ' \" , . < > ? / ` ~");

            return (true, string.Empty);
        }

        private bool DoPasswordsMatch()
        {
            return PasswordEntry.Text == PasswordEntry2.Text;
        }

        #endregion

        #region Валидация в реальном времени

        private void OnEmailEntryTextChanged(object sender, TextChangedEventArgs e)
        {
            ValidateFieldInRealTime(EmailEntry, IsValidEmail);
        }

        private void OnPasswordEntryTextChanged(object sender, TextChangedEventArgs e)
        {
            ValidateFieldInRealTime(PasswordEntry, (text) => ValidatePassword(text).IsValid);
            ValidatePasswordMatchInRealTime();
        }

        private void OnPasswordEntry2TextChanged(object sender, TextChangedEventArgs e)
        {
            ValidatePasswordMatchInRealTime();
        }

        private void ValidateFieldInRealTime(Entry entry, Func<string, bool> validationFunc)
        {
            if (entry?.Parent is Frame frame)
            {
                var text = entry.Text ?? "";

                if (string.IsNullOrWhiteSpace(text))
                {
                    frame.BackgroundColor = Color.FromHex("#ededed"); // Нейтральный
                }
                else
                {
                    bool isValid = validationFunc(text);
                    frame.BackgroundColor = isValid ?
                        Color.FromHex("#e8f5e8") : // Зеленый для валидного
                        Color.FromHex("#ffcccc");  // Красный для невалидного
                }
            }
        }

        private void ValidatePasswordMatchInRealTime()
        {
            if (PasswordEntry?.Parent is Frame frame1 &&
                PasswordEntry2?.Parent is Frame frame2)
            {
                var pass1 = PasswordEntry.Text ?? "";
                var pass2 = PasswordEntry2.Text ?? "";

                if (string.IsNullOrWhiteSpace(pass1) || string.IsNullOrWhiteSpace(pass2))
                {
                    frame1.BackgroundColor = Color.FromHex("#ededed");
                    frame2.BackgroundColor = Color.FromHex("#ededed");
                    return;
                }

                if (DoPasswordsMatch())
                {
                    frame1.BackgroundColor = Color.FromHex("#e8f5e8");
                    frame2.BackgroundColor = Color.FromHex("#e8f5e8");
                }
                else
                {
                    frame1.BackgroundColor = Color.FromHex("#ffcccc");
                    frame2.BackgroundColor = Color.FromHex("#ffcccc");
                }
            }
        }

        #endregion
    }
}
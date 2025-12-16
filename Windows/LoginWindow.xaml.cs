using AddressBook.Models;
using AddressBook.Services;
using System.Windows;

namespace AddressBook.Windows
{
    public partial class LoginWindow : Window
    {
        private readonly AuthService _authService;
        public User? CurrentUser { get; private set; }

        public LoginWindow()
        {
            InitializeComponent();
            _authService = new AuthService();

            // Автозаполнение для тестирования
            TxtUsername.Text = "admin";
            TxtPassword.Password = "admin123";

            Loaded += (s, e) => TxtUsername.Focus();

            // Обработка нажатия Enter
            TxtUsername.KeyDown += (s, e) =>
            {
                if (e.Key == System.Windows.Input.Key.Enter)
                    TxtPassword.Focus();
            };

            TxtPassword.KeyDown += (s, e) =>
            {
                if (e.Key == System.Windows.Input.Key.Enter)
                    BtnLogin_Click(s, e);
            };
        }

        private void BtnLogin_Click(object sender, RoutedEventArgs e)
        {
            string username = TxtUsername.Text.Trim();
            string password = TxtPassword.Password;

            if (string.IsNullOrWhiteSpace(username))
            {
                ShowError("Введите имя пользователя");
                return;
            }

            if (string.IsNullOrWhiteSpace(password))
            {
                ShowError("Введите пароль");
                return;
            }

            // Аутентификация
            CurrentUser = _authService.Authenticate(username, password);

            if (CurrentUser != null)
            {
                // Успешный вход - создаем главное окно
                var mainWindow = new MainWindow(CurrentUser);

                // Показываем главное окно
                mainWindow.Show();

                // Скрываем окно входа (но не закрываем!)
                this.Hide();
            }
            else
            {
                ShowError("Неверное имя пользователя или пароль");
                TxtPassword.SelectAll();
                TxtPassword.Focus();
            }
        }

        private void ShowError(string message)
        {
            TxtError.Text = message;
            TxtError.Visibility = Visibility.Visible;
        }

        // Обработчик закрытия окна
        protected override void OnClosed(EventArgs e)
        {
            base.OnClosed(e);

            // Если закрываем окно входа, завершаем приложение
            Application.Current.Shutdown();
        }
    }
}
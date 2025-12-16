using AddressBook.Models;
using AddressBook.Services;
using System.Windows;

namespace AddressBook.Windows
{
    public partial class EditUserWindow : Window
    {
        private readonly AuthService _authService;
        private readonly User _user;

        public EditUserWindow(User user)
        {
            InitializeComponent();
            _authService = new AuthService();
            _user = user;
            LoadUserData();
        }

        private void LoadUserData()
        {
            if (_user == null) return;

            TxtUsername.Text = _user.Username;
            CbIsActive.IsChecked = _user.IsActive;

            // Устанавливаем роль
            foreach (System.Windows.Controls.ComboBoxItem item in CmbRole.Items)
            {
                if (item.Tag?.ToString() == _user.Role)
                {
                    CmbRole.SelectedItem = item;
                    break;
                }
            }
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            if (_user == null) return;

            string username = TxtUsername.Text.Trim();
            string password = TxtPassword.Password;
            string role = ((System.Windows.Controls.ComboBoxItem)CmbRole.SelectedItem)?.Tag?.ToString() ?? "user";
            bool isActive = CbIsActive.IsChecked ?? true;

            // Валидация
            if (string.IsNullOrWhiteSpace(username))
            {
                ShowError("Введите имя пользователя");
                return;
            }

            // Обновляем данные пользователя
            _user.Username = username;
            _user.Role = role;
            _user.IsActive = isActive;

            // Если введен новый пароль, обновляем его
            if (!string.IsNullOrWhiteSpace(password))
            {
                _user.Password = password;
            }
            else
            {
                // Если пароль не меняли, оставляем старый
                _user.Password = "";
            }

            if (_authService.UpdateUser(_user))
            {
                DialogResult = true;
                Close();
            }
        }

        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }

        private void ShowError(string message)
        {
            TxtError.Text = message;
            TxtError.Visibility = Visibility.Visible;
        }
    }
}
using System.Windows;

namespace AddressBook.Windows
{
    public partial class AddUserDialog : Window
    {
        public string Username { get; private set; } = string.Empty;
        public string Password { get; private set; } = string.Empty;
        public string Role { get; private set; } = "user";

        public AddUserDialog()
        {
            InitializeComponent();
        }

        private void BtnAdd_Click(object sender, RoutedEventArgs e)
        {
            Username = TxtUsername.Text.Trim();
            Password = TxtPassword.Password;
            Role = ((System.Windows.Controls.ComboBoxItem)CmbRole.SelectedItem)?.Tag?.ToString() ?? "user";

            // Валидация
            if (string.IsNullOrWhiteSpace(Username))
            {
                ShowError("Введите имя пользователя");
                return;
            }

            if (string.IsNullOrWhiteSpace(Password))
            {
                ShowError("Введите пароль");
                return;
            }

            if (Password.Length < 3)
            {
                ShowError("Пароль должен содержать минимум 3 символа");
                return;
            }

            DialogResult = true;
            Close();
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
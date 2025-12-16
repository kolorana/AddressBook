using AddressBook.Models;
using AddressBook.Views;
using AddressBook.Windows;
using System;
using System.Windows;
using System.Windows.Controls;

namespace AddressBook
{
    public partial class MainWindow : Window
    {
        private readonly User _currentUser;

        public MainWindow(User? currentUser)
        {
            if (currentUser == null)
            {
                MessageBox.Show("Ошибка аутентификации", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                Close();
                return;
            }

            InitializeComponent();
            _currentUser = currentUser;

            // Подписываемся на события
            SubscribeEvents();

            // Настраиваем интерфейс в зависимости от роли
            ConfigureUI();

            // Загружаем страницу контактов по умолчанию
            MainFrame.Navigate(new ContactsPage());
        }

        private void SubscribeEvents()
        {
            // Подписываем все кнопки на события
            if (BtnContacts != null)
                BtnContacts.Click += BtnContacts_Click;

            if (BtnGroups != null)
                BtnGroups.Click += BtnGroups_Click;

            if (BtnUsers != null)
                BtnUsers.Click += BtnUsers_Click;

            if (BtnSettings != null)
                BtnSettings.Click += BtnSettings_Click;

            if (BtnLogout != null)
                BtnLogout.Click += BtnLogout_Click;
        }

        private void ConfigureUI()
        {
            // Устанавливаем заголовок с именем пользователя и ролью
            Title = $"Адресная книга - {_currentUser.Username} ({_currentUser.Role})";

            // Скрываем кнопки в зависимости от роли
            if (!_currentUser.IsAdmin)
            {
                // Для обычных пользователей скрываем административные функции
                if (BtnUsers != null)
                    BtnUsers.Visibility = Visibility.Collapsed;

                if (BtnSettings != null)
                    BtnSettings.Visibility = Visibility.Collapsed;
            }
        }

        // Обработчики событий
        private void BtnContacts_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new ContactsPage());
        }

        private void BtnGroups_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new GroupsPage());
        }

        private void BtnUsers_Click(object sender, RoutedEventArgs e)
        {
            if (_currentUser.IsAdmin)
            {
                MainFrame.Navigate(new UsersPage(_currentUser));
            }
            else
            {
                MessageBox.Show("Доступ запрещен. Требуются права администратора.",
                    "Ошибка доступа", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void BtnSettings_Click(object sender, RoutedEventArgs e)
        {
            if (_currentUser.IsAdmin)
            {
                MainFrame.Navigate(new SettingsPage());
            }
            else
            {
                MessageBox.Show("Доступ запрещен. Требуются права администратора.",
                    "Ошибка доступа", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void BtnLogout_Click(object sender, RoutedEventArgs e)
        {
            var result = MessageBox.Show("Вы действительно хотите выйти?",
                "Подтверждение выхода",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                // Открываем окно входа
                var loginWindow = new LoginWindow();
                loginWindow.Show();

                // Закрываем текущее окно
                Close();
            }
        }

        // Обработчик закрытия главного окна
        protected override void OnClosed(EventArgs e)
        {
            base.OnClosed(e);

            // Если пользователь закрыл главное окно (крестиком), завершаем приложение
            Application.Current.Shutdown();
        }
    }
}
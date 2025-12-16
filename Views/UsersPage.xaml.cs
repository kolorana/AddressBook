using AddressBook.Models;
using AddressBook.Services;
using AddressBook.Windows;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace AddressBook.Views
{
    public partial class UsersPage : Page
    {
        private readonly AuthService _authService;
        private readonly User _currentUser;
        private List<User> _users = new List<User>();

        public UsersPage(User currentUser)
        {
            InitializeComponent();
            _authService = new AuthService();
            _currentUser = currentUser;

            // Подписываемся на события
            Loaded += (s, e) => LoadUsers();
            BtnAddUser.Click += BtnAddUser_Click;
            BtnEditUser.Click += BtnEditUser_Click;
            BtnDeleteUser.Click += BtnDeleteUser_Click;
            DgUsers.SelectionChanged += DgUsers_SelectionChanged;
        }

        private void LoadUsers()
        {
            _users = _authService.GetAllUsers();
            DgUsers.ItemsSource = _users;
            UpdateButtonsState();
        }

        private void BtnAddUser_Click(object sender, RoutedEventArgs e)
        {
            // Простое окно добавления пользователя
            var dialog = new AddUserDialog();
            if (dialog.ShowDialog() == true)
            {
                if (_authService.RegisterUser(dialog.Username, dialog.Password, dialog.Role))
                {
                    LoadUsers();
                    MessageBox.Show("Пользователь успешно добавлен", "Успех",
                        MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
        }

        private void BtnEditUser_Click(object sender, RoutedEventArgs e)
        {
            var selectedUser = DgUsers.SelectedItem as User;
            if (selectedUser == null)
            {
                MessageBox.Show("Выберите пользователя для редактирования", "Внимание",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // Нельзя редактировать самого себя через это окно
            if (selectedUser.Id == _currentUser.Id)
            {
                MessageBox.Show("Для изменения своих данных используйте настройки профиля",
                    "Внимание", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            var editWindow = new EditUserWindow(selectedUser);
            if (editWindow.ShowDialog() == true)
            {
                LoadUsers();
            }
        }

        private void BtnDeleteUser_Click(object sender, RoutedEventArgs e)
        {
            var selectedUser = DgUsers.SelectedItem as User;
            if (selectedUser == null)
            {
                MessageBox.Show("Выберите пользователя для удаления", "Внимание",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // Нельзя удалить самого себя
            if (selectedUser.Id == _currentUser.Id)
            {
                MessageBox.Show("Нельзя удалить свою собственную учетную запись",
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            var result = MessageBox.Show($"Удалить пользователя '{selectedUser.Username}'?",
                "Подтверждение удаления",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                if (_authService.DeleteUser(selectedUser.Id))
                {
                    LoadUsers();
                    MessageBox.Show("Пользователь успешно удален", "Успех",
                        MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
        }

        private void UpdateButtonsState()
        {
            var hasSelection = DgUsers.SelectedItem != null;
            BtnEditUser.IsEnabled = hasSelection;
            BtnDeleteUser.IsEnabled = hasSelection;
        }

        private void DgUsers_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            UpdateButtonsState();
        }
    }
}
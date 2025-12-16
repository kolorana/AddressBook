using AddressBook.Data;
using AddressBook.Models;
using AddressBook.Windows;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;

namespace AddressBook.Views
{
    public partial class GroupsPage : Page
    {
        private readonly ContactService _contactService;
        private List<Group> _groups;

        public GroupsPage()
        {
            InitializeComponent();

            // Инициализация полей
            _contactService = new ContactService();
            _groups = new List<Group>();

            // Подписываемся на события
            Loaded += (s, e) => LoadGroups();
            BtnAddGroup.Click += BtnAddGroup_Click;
        }

        private void LoadGroups()
        {
            try
            {
                _groups = _contactService.GetAllGroups();
                LbGroups.ItemsSource = _groups;
            }
            catch (System.Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки групп: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                _groups = new List<Group>();
            }
        }

        private void BtnAddGroup_Click(object sender, RoutedEventArgs e)
        {
            // Диалог для добавления новой группы
            var dialog = new AddGroupWindow();
            if (dialog.ShowDialog() == true)
            {
                var newGroup = new Group
                {
                    GroupName = dialog.GroupName,
                    Description = dialog.Description
                };

                try
                {
                    _contactService.AddGroup(newGroup);
                    LoadGroups();
                    MessageBox.Show("Группа успешно добавлена", "Успех",
                        MessageBoxButton.OK, MessageBoxImage.Information);
                }
                catch (System.Exception ex)
                {
                    MessageBox.Show($"Ошибка добавления группы: {ex.Message}", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }
    }
}
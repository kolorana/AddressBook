using AddressBook.Data;
using AddressBook.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;

namespace AddressBook.Windows
{
    public partial class EditContactWindow : Window
    {
        private readonly ContactService _contactService;
        private Contact _contact;
        private bool _isEditMode;
        private List<GroupCheckItem> _availableGroups;

        private class GroupCheckItem
        {
            public int Id { get; set; }
            public string GroupName { get; set; } = string.Empty;
            public bool IsSelected { get; set; }
        }

        public EditContactWindow()
        {
            InitializeComponent();
            _contactService = new ContactService();
            _isEditMode = false;
            _contact = new Contact();
            LoadAvailableGroups();
        }

        public EditContactWindow(Contact contact) : this()
        {
            _contact = contact;
            _isEditMode = true;
            LoadContactData();
        }

        private void LoadAvailableGroups()
        {
            try
            {
                var groups = _contactService.GetAllGroups();
                _availableGroups = groups.Select(g => new GroupCheckItem
                {
                    Id = g.Id,
                    GroupName = g.GroupName,
                    IsSelected = false
                }).ToList();

                LbGroups.ItemsSource = _availableGroups;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки групп: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                _availableGroups = new List<GroupCheckItem>();
            }
        }

        private void LoadContactData()
        {
            TxtName.Text = _contact.Name;
            TxtPhone.Text = _contact.Phone;
            TxtNotes.Text = _contact.Notes;
            CbIsFavorite.IsChecked = _contact.IsFavorite;

            // Выбираем группы контакта
            if (_contact.Groups != null)
            {
                foreach (var groupItem in _availableGroups)
                {
                    groupItem.IsSelected = _contact.Groups.Contains(groupItem.GroupName);
                }
                LbGroups.Items.Refresh();
            }
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            if (!ValidateForm())
                return;

            try
            {
                _contact.Name = TxtName.Text.Trim();
                _contact.Phone = TxtPhone.Text.Trim();
                _contact.Notes = TxtNotes.Text.Trim();
                _contact.IsFavorite = CbIsFavorite.IsChecked ?? false;

                // Собираем выбранные группы
                _contact.Groups = _availableGroups
                    .Where(g => g.IsSelected)
                    .Select(g => g.GroupName)
                    .ToList();

                if (_isEditMode)
                {
                    _contactService.UpdateContact(_contact);
                }
                else
                {
                    _contactService.AddContact(_contact);
                }

                DialogResult = true;
                Close();
            }
            catch (System.Exception ex)
            {
                MessageBox.Show($"Ошибка сохранения: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private bool ValidateForm()
        {
            if (string.IsNullOrWhiteSpace(TxtName.Text))
            {
                MessageBox.Show("Поле 'Имя и фамилия' обязательно для заполнения",
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                TxtName.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(TxtPhone.Text))
            {
                MessageBox.Show("Поле 'Телефон' обязательно для заполнения",
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                TxtPhone.Focus();
                return false;
            }

            return true;
        }

        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}
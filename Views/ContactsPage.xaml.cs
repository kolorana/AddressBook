using AddressBook.Data;
using AddressBook.Models;
using AddressBook.Windows;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace AddressBook.Views
{
    public partial class ContactsPage : Page
    {
        private readonly ContactService _contactService;
        private List<Contact> _allContacts;

        public ContactsPage()
        {
            InitializeComponent();
            _contactService = new ContactService();
            _allContacts = new List<Contact>();

            // Подписываемся на события в конструкторе
            Loaded += (s, e) => LoadContacts();
            BtnAddContact.Click += BtnAddContact_Click;
            BtnEdit.Click += BtnEdit_Click;
            BtnDelete.Click += BtnDelete_Click;
            TxtSearch.TextChanged += TxtSearch_TextChanged;
            DgContacts.SelectionChanged += DgContacts_SelectionChanged;
        }

        private void LoadContacts()
        {
            try
            {
                _allContacts = _contactService.GetAllContacts();
                DgContacts.ItemsSource = _allContacts;
                UpdateButtonsState();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки контактов: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnAddContact_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var addWindow = new EditContactWindow();
                if (addWindow.ShowDialog() == true)
                {
                    LoadContacts();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при добавлении контакта: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnEdit_Click(object sender, RoutedEventArgs e)
        {
            var selectedContact = DgContacts.SelectedItem as Contact;
            if (selectedContact == null)
            {
                MessageBox.Show("Выберите контакт для редактирования", "Внимание",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                var editWindow = new EditContactWindow(selectedContact);
                if (editWindow.ShowDialog() == true)
                {
                    LoadContacts();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при редактировании контакта: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            var selectedContact = DgContacts.SelectedItem as Contact;
            if (selectedContact == null)
            {
                MessageBox.Show("Выберите контакт для удаления", "Внимание",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var result = MessageBox.Show($"Удалить контакт '{selectedContact.Name}'?",
                "Подтверждение удаления",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                try
                {
                    _contactService.DeleteContact(selectedContact.Id);
                    LoadContacts();
                    MessageBox.Show("Контакт успешно удален", "Успех",
                        MessageBoxButton.OK, MessageBoxImage.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка удаления: {ex.Message}", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void TxtSearch_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (_allContacts == null || _allContacts.Count == 0) return;

            var searchText = TxtSearch.Text.ToLower();

            if (string.IsNullOrWhiteSpace(searchText))
            {
                DgContacts.ItemsSource = _allContacts;
                return;
            }

            var filtered = _allContacts.Where(c =>
                (c.Name ?? "").ToLower().Contains(searchText) ||
                (c.Phone ?? "").ToLower().Contains(searchText) ||
                (c.Notes ?? "").ToLower().Contains(searchText) ||
                (c.Groups != null && c.Groups.Any(g => g.ToLower().Contains(searchText)))).ToList();

            DgContacts.ItemsSource = filtered;
        }

        private void DgContacts_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            UpdateButtonsState();
        }

        private void UpdateButtonsState()
        {
            var hasSelection = DgContacts.SelectedItem != null;
            BtnEdit.IsEnabled = hasSelection;
            BtnDelete.IsEnabled = hasSelection;
        }
    }
}
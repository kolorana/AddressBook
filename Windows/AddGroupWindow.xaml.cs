using System.Windows;

namespace AddressBook.Windows
{
    public partial class AddGroupWindow : Window
    {
        public string GroupName => TxtGroupName.Text.Trim();
        public string Description => TxtDescription.Text.Trim();

        public AddGroupWindow()
        {
            InitializeComponent();
        }

        private void BtnOk_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(GroupName))
            {
                MessageBox.Show("Введите название группы", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                TxtGroupName.Focus();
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
    }
}
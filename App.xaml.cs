/*using AddressBook.Windows;
using System.Windows;

namespace AddressBook
{
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            // Показываем окно входа
            var loginWindow = new LoginWindow();
            if (loginWindow.ShowDialog() == true)
            {
                // Если вход успешен, запускаем главное окно
                var mainWindow = new MainWindow(loginWindow.CurrentUser);
                mainWindow.Show();
            }
            else
            {
                // Если пользователь отменил вход
                Shutdown();
            }
        }
    }
}*/

// App.xaml.cs
using System.Windows;

namespace AddressBook
{
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            // Создаем и показываем окно входа
            var loginWindow = new Windows.LoginWindow();
            loginWindow.ShowDialog(); // ShowDialog блокирует выполнение

            // После закрытия LoginWindow проверяем, был ли успешный вход
            if (loginWindow.CurrentUser != null)
            {
                // Создаем и показываем главное окно
                var mainWindow = new MainWindow(loginWindow.CurrentUser);
                mainWindow.Show();
            }
            else
            {
                // Если вход не был выполнен, закрываем приложение
                Shutdown();
            }
        }
    }
}
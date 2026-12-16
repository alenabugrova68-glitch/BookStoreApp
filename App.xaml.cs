using System.Windows;
using BookStoreApp.Data;
using BookStoreApp.Views;

namespace BookStoreApp;

public partial class App : Application
{
    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);
        DatabaseInitializer.Initialize();

        var login = new LoginWindow();
        login.Show();
    }
}
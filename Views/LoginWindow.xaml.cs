using System.Windows;
using BookStoreApp.Services;

namespace BookStoreApp.Views;

public partial class LoginWindow : Window
{
    public LoginWindow()
    {
        InitializeComponent();
    }

    private void LoginButton_Click(object sender, RoutedEventArgs e)
    {
        if (AuthService.Login(LoginBox.Text.Trim(), PasswordBox.Password))
        {
            var main = new MainWindow();
            main.Show();
            Close();
        }
        else
        {
            ErrorText.Text = "Неверный логин или пароль";
        }
    }
}


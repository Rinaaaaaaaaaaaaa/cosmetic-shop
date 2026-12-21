using System.Windows;
using CosmeticShop.Data;
using CosmeticShop.Models;
using CosmeticShop.Services;

namespace CosmeticShop.Views;

public partial class LoginWindow : Window
{
    public User? AuthenticatedUser { get; private set; }

    public LoginWindow()
    {
        InitializeComponent();
        Loaded += (_, _) => LoginBox.Focus();
    }

    private async void Login_Click(object sender, RoutedEventArgs e)
    {
        LoginError.Text = string.Empty;
        var login = LoginBox.Text.Trim();
        if (string.IsNullOrEmpty(login) || string.IsNullOrEmpty(PasswordBox.Password))
        {
            LoginError.Text = "Введите логин и пароль";
            return;
        }

        using var db = DatabaseInitializer.CreateContext();
        var user = await new AuthService(db).LoginAsync(login, PasswordBox.Password);
        if (user is null)
        {
            LoginError.Text = "Неверный логин или пароль";
            return;
        }

        AuthenticatedUser = user;
        DialogResult = true;
    }

    private async void Register_Click(object sender, RoutedEventArgs e)
    {
        RegError.Text = string.Empty;
        var name = RegNameBox.Text.Trim();
        var login = RegLoginBox.Text.Trim();
        var password = RegPasswordBox.Password;

        if (string.IsNullOrEmpty(name) || string.IsNullOrEmpty(login) || string.IsNullOrEmpty(password))
        {
            RegError.Text = "Заполните все поля";
            return;
        }
        if (password.Length < 4)
        {
            RegError.Text = "Пароль — минимум 4 символа";
            return;
        }

        try
        {
            using var db = DatabaseInitializer.CreateContext();
            AuthenticatedUser = await new AuthService(db).RegisterAsync(login, password, name);
            DialogResult = true;
        }
        catch (InvalidOperationException ex)
        {
            RegError.Text = ex.Message;
        }
    }
}

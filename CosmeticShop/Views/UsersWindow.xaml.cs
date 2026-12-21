using System.Windows;
using CosmeticShop.Data;
using CosmeticShop.Models;

namespace CosmeticShop.Views;

public partial class UsersWindow : Window
{
    private readonly User _currentUser;

    public UsersWindow(User currentUser)
    {
        InitializeComponent();
        _currentUser = currentUser;
        Owner = Application.Current.MainWindow;
        Reload();
    }

    private void Reload()
    {
        using var db = DatabaseInitializer.CreateContext();
        UsersGrid.ItemsSource = db.Users.OrderBy(u => u.Id).ToList();
    }

    private void Delete_Click(object sender, RoutedEventArgs e)
    {
        if (UsersGrid.SelectedItem is not User user)
        {
            StatusText.Text = "Выберите пользователя";
            return;
        }
        if (user.Id == _currentUser.Id)
        {
            StatusText.Text = "Нельзя удалить себя";
            return;
        }

        var answer = MessageBox.Show(
            $"Удалить пользователя «{user.Login}»?",
            "Удаление пользователя",
            MessageBoxButton.YesNo, MessageBoxImage.Question);
        if (answer != MessageBoxResult.Yes)
        {
            return;
        }

        using var db = DatabaseInitializer.CreateContext();
        var entity = db.Users.Find(user.Id);
        if (entity is not null)
        {
            db.Users.Remove(entity);
            db.SaveChanges();
        }
        StatusText.Text = $"Пользователь «{user.Login}» удалён";
        Reload();
    }

    private void Close_Click(object sender, RoutedEventArgs e) => Close();
}

using System.Windows;
using CosmeticShop.Data;

namespace CosmeticShop;

public partial class App : Application
{
    protected override void OnStartup(StartupEventArgs e)
    {
        try
        {
            using var db = DatabaseInitializer.CreateContext();
            DatabaseInitializer.Initialize(db);
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                $"Не удалось подготовить базу данных SQLite.\n\n{ex.Message}",
                "Ошибка базы данных",
                MessageBoxButton.OK,
                MessageBoxImage.Error);
            Shutdown();
            return;
        }

        ShutdownMode = ShutdownMode.OnExplicitShutdown;

        var loginWindow = new Views.LoginWindow();
        if (loginWindow.ShowDialog() != true || loginWindow.AuthenticatedUser is null)
        {
            Shutdown();
            return;
        }

        var mainWindow = new MainWindow(loginWindow.AuthenticatedUser);
        MainWindow = mainWindow;
        ShutdownMode = ShutdownMode.OnMainWindowClose;
        mainWindow.Show();

        base.OnStartup(e);
    }
}

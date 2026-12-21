using System.Windows;
using CosmeticShop.Data;
using CosmeticShop.Models;
using CosmeticShop.ViewModels;
using CosmeticShop.Views;

namespace CosmeticShop;

public partial class MainWindow : Window
{
    private readonly ShopDbContext _db;
    private readonly MainViewModel _viewModel;
    private readonly User _user;

    public MainWindow(User user)
    {
        InitializeComponent();
        _user = user;
        _db = DatabaseInitializer.CreateContext();
        _viewModel = new MainViewModel(_db);
        DataContext = _viewModel;

        var roleName = user.Role == UserRole.Admin ? "администратор" : "клиент";
        Title = $"Магазин косметики — {user.FullName} ({roleName})";

        if (user.Role != UserRole.Admin)
        {
            AddButton.Visibility = Visibility.Collapsed;
            EditButton.Visibility = Visibility.Collapsed;
            DeleteButton.Visibility = Visibility.Collapsed;
            ImportButton.Visibility = Visibility.Collapsed;
            HistoryButton.Visibility = Visibility.Collapsed;
            ReportsButton.Visibility = Visibility.Collapsed;
            SellButton.Content = "Купить";
            SellButton.Command = null;
            SellButton.Click += BuySelected_Click;
        }

        _viewModel.ProductEditorRequested += OnProductEditorRequested;
        _viewModel.SaleRequested += OnSaleRequested;
        _viewModel.SalesHistoryRequested += OnSalesHistoryRequested;
        _viewModel.ReportsRequested += OnReportsRequested;
        Closed += (_, _) => _db.Dispose();
    }

    private void ProductRow_MouseDoubleClick(object sender, System.Windows.Input.MouseButtonEventArgs e)
    {
        if (sender is System.Windows.Controls.DataGridRow { Item: Product product })
        {
            var window = new ProductCardWindow(product, _user.FullName) { Owner = this };
            if (window.ShowDialog() == true)
            {
                _viewModel.RefreshCommand.Execute(null);
            }
            e.Handled = true;
        }
    }

    private void BuySelected_Click(object sender, RoutedEventArgs e)
    {
        if (_viewModel.SelectedProduct is null)
        {
            _viewModel.StatusMessage = "Выберите товар в списке";
            return;
        }
        var window = new ProductCardWindow(_viewModel.SelectedProduct, _user.FullName) { Owner = this };
        if (window.ShowDialog() == true)
        {
            _viewModel.RefreshCommand.Execute(null);
        }
    }

    private void OnProductEditorRequested(object? sender, Product? product)
    {
        var window = new ProductEditWindow(product);
        if (window.ShowDialog() == true)
        {
            _viewModel.RefreshCommand.Execute(null);
        }
    }

    private void OnSaleRequested(object? sender, EventArgs e)
    {
        var window = new SaleWindow();
        if (window.ShowDialog() == true)
        {
            _viewModel.RefreshCommand.Execute(null);
        }
    }

    private void OnSalesHistoryRequested(object? sender, EventArgs e)
    {
        var window = new SalesHistoryWindow();
        window.ShowDialog();
    }

    private void OnReportsRequested(object? sender, EventArgs e)
    {
        var window = new ReportsWindow();
        window.ShowDialog();
    }
}

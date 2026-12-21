using System.Windows;
using CosmeticShop.Data;
using CosmeticShop.Models;
using CosmeticShop.Services;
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
            UsersButton.Visibility = Visibility.Collapsed;
            SellButton.Content = "Корзина";
            TableCard.Visibility = Visibility.Collapsed;
            CardsPanel.Visibility = Visibility.Visible;
        }

        CartStore.Lines.CollectionChanged += (_, _) => UpdateCartButton();
        UpdateCartButton();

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

    private void UpdateCartButton()
    {
        var count = CartStore.Lines.Sum(l => l.Quantity);
        SellButton.Content = _user.Role == UserRole.Admin
            ? (count > 0 ? $"Продажа ({count})" : "Продажа")
            : (count > 0 ? $"Корзина ({count})" : "Корзина");
    }

    private void CardAddToCart_Click(object sender, RoutedEventArgs e)
    {
        if ((sender as FrameworkElement)?.Tag is not Product product)
        {
            return;
        }
        var inCart = CosmeticShop.Services.CartStore.Lines
            .FirstOrDefault(l => l.Product.Id == product.Id)?.Quantity ?? 0;
        if (inCart + 1 > product.StockQuantity)
        {
            _viewModel.StatusMessage = $"Недостаточно товара «{product.Name}». Доступно: {product.StockQuantity}";
            return;
        }
        CosmeticShop.Services.CartStore.Add(product, 1);
        _viewModel.StatusMessage = $"«{product.Name}» добавлен в корзину";
    }

    private void CardItem_MouseDoubleClick(object sender, System.Windows.Input.MouseButtonEventArgs e)
    {
        if ((sender as FrameworkElement)?.DataContext is Product product)
        {
            var window = new ProductCardWindow(product, _user.FullName) { Owner = this };
            window.ShowDialog();
            e.Handled = true;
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
        var window = new SaleWindow(_user.Role == UserRole.Client ? _user.FullName : null);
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

    private void Users_Click(object sender, RoutedEventArgs e)
    {
        var window = new UsersWindow(_user) { Owner = this };
        window.ShowDialog();
    }

    private void OnReportsRequested(object? sender, EventArgs e)
    {
        var window = new ReportsWindow();
        window.ShowDialog();
    }
}

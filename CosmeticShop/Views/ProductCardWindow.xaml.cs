using System.Windows;
using CosmeticShop.Data;
using CosmeticShop.Models;
using CosmeticShop.Services;

namespace CosmeticShop.Views;

public partial class ProductCardWindow : Window
{
    private readonly Product _product;
    private readonly string? _buyer;

    public ProductCardWindow(Product product, string? buyer = null)
    {
        InitializeComponent();
        _product = product;
        _buyer = buyer;
        DataContext = product;
        Owner = Application.Current.Windows
            .OfType<Window>()
            .FirstOrDefault(w => w.IsActive) ?? Application.Current.MainWindow;
    }

    private void AddToCart_Click(object sender, RoutedEventArgs e)
    {
        if (!int.TryParse(QuantityBox.Text.Trim(), out var qty) || qty <= 0)
        {
            MessageBox.Show("Введите количество (целое число больше 0)", "Корзина",
                MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        var inCart = CartStore.Lines.FirstOrDefault(l => l.Product.Id == _product.Id)?.Quantity ?? 0;
        if (inCart + qty > _product.StockQuantity)
        {
            MessageBox.Show($"Недостаточно товара на складе. Доступно: {_product.StockQuantity}",
                "Корзина", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        CartStore.Add(_product, qty);
        MessageBox.Show($"«{_product.Name}» × {qty} добавлен в корзину", "Корзина",
            MessageBoxButton.OK, MessageBoxImage.Information);
        Close();
    }

    private void Close_Click(object sender, RoutedEventArgs e) => Close();
}

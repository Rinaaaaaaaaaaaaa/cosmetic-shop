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

    private void Buy_Click(object sender, RoutedEventArgs e)
    {
        if (!int.TryParse(QuantityBox.Text.Trim(), out var qty) || qty <= 0)
        {
            MessageBox.Show("Введите количество (целое число больше 0)", "Покупка",
                MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        try
        {
            using var db = DatabaseInitializer.CreateContext();
            new SaleService(db).CreateSale(
                DateTime.Today,
                new[] { new SaleLineInput(_product.Id, qty) },
                _buyer);
            MessageBox.Show($"Куплено: {_product.Name} × {qty}", "Покупка оформлена",
                MessageBoxButton.OK, MessageBoxImage.Information);
            DialogResult = true;
            Close();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Не удалось оформить покупку",
                MessageBoxButton.OK, MessageBoxImage.Warning);
        }
    }

    private void Close_Click(object sender, RoutedEventArgs e) => Close();
}

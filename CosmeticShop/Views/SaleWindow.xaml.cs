using System.Windows;
using CosmeticShop.Data;
using CosmeticShop.ViewModels;

namespace CosmeticShop.Views;

public partial class SaleWindow : Window
{
    private readonly ShopDbContext _db;
    private readonly SaleViewModel _viewModel;

    public SaleWindow(string? buyerName = null)
    {
        InitializeComponent();
        _db = DatabaseInitializer.CreateContext();
        _viewModel = new SaleViewModel(_db);
        if (!string.IsNullOrWhiteSpace(buyerName))
        {
            Title = "Корзина";
            _viewModel.Comment = $"Покупатель: {buyerName}";
        }
        DataContext = _viewModel;
        _viewModel.SaleCompleted += (_, _) =>
        {
            DialogResult = true;
            Close();
        };
        _viewModel.CloseRequested += (_, _) =>
        {
            DialogResult = false;
            Close();
        };
        Closed += (_, _) => _db.Dispose();
    }

    private void ProductRow_MouseDoubleClick(object sender, System.Windows.Input.MouseButtonEventArgs e)
    {
        if (sender is System.Windows.Controls.DataGridRow { Item: Models.Product product })
        {
            var window = new ProductCardWindow(product) { Owner = this };
            window.ShowDialog();
            e.Handled = true;
        }
    }
}

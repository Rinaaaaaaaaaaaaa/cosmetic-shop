using System.Windows;
using CosmeticShop.Models;

namespace CosmeticShop.Views;

public partial class ProductCardWindow : Window
{
    public ProductCardWindow(Product product)
    {
        InitializeComponent();
        DataContext = product;
        Owner = Application.Current.Windows
            .OfType<Window>()
            .FirstOrDefault(w => w.IsActive) ?? Application.Current.MainWindow;
    }

    private void Close_Click(object sender, RoutedEventArgs e) => Close();
}

using System.Collections.ObjectModel;
using CosmeticShop.Models;
using CosmeticShop.ViewModels;

namespace CosmeticShop.Services;

public static class CartStore
{
    public static ObservableCollection<CartLine> Lines { get; } = new();

    public static void Add(Product product, int quantity)
    {
        var existing = Lines.FirstOrDefault(l => l.Product.Id == product.Id);
        if (existing is not null)
        {
            var index = Lines.IndexOf(existing);
            Lines[index] = new CartLine(product, existing.Quantity + quantity);
        }
        else
        {
            Lines.Add(new CartLine(product, quantity));
        }
    }

    public static void Clear() => Lines.Clear();
}

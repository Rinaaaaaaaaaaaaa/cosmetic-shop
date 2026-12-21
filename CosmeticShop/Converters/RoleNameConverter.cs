using System.Globalization;
using System.Windows.Data;
using CosmeticShop.Models;

namespace CosmeticShop.Converters;

public class RoleNameConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        => value is UserRole.Admin ? "Администратор" : "Клиент";

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        => throw new NotSupportedException();
}

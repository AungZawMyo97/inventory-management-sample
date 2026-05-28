using System.Globalization;

namespace MiniMart.Application.Common;

/// <summary>
/// Formats monetary values for the Mini Mart user interface.
/// </summary>
public static class MoneyFormatter
{
    /// <summary>
    /// Formats a whole-number Myanmar Kyat amount without decimal places.
    /// </summary>
    /// <param name="amount">The amount in Myanmar Kyat.</param>
    /// <returns>A display string using the MMK currency suffix.</returns>
    public static string FormatMmk(int amount)
    {
        return string.Create(CultureInfo.InvariantCulture, $"{amount:N0} MMK");
    }
}

using System.Globalization;

namespace CinemaClient.DataAccess;

internal static class CinemaText
{
    static readonly CultureInfo Russian = CultureInfo.GetCultureInfo("ru-RU");

    public static string Money(decimal value) => value.ToString("N2", Russian) + " ₽";

    public static string FormatStart(string value) =>
        DateTime.TryParseExact(value, "yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture, DateTimeStyles.None, out var start)
            ? start.ToString("dd.MM.yyyy HH:mm", Russian)
            : value;
}

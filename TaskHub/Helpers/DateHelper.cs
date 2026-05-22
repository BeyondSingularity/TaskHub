namespace TaskHub.Helpers;

public static class DateHelper
{
    private const string DisplayFormat = "yyyy-MM-dd HH:mm";

    private static readonly string[] InputFormats =
    {
        "yyyy-MM-dd HH:mm",
        "yyyy-MM-dd H:mm",
        "yyyy-MM-dd",
        "dd.MM.yyyy HH:mm",
        "dd.MM.yyyy"
    };

    public static string Format(DateTime date) => date.ToString(DisplayFormat);

    public static bool TryParse(string input, out DateTime date)
    {
        return DateTime.TryParseExact(
            input?.Trim(),
            InputFormats,
            System.Globalization.CultureInfo.InvariantCulture,
            System.Globalization.DateTimeStyles.None,
            out date);
    }
}

namespace TaskHub.Helpers;

public static class ConsoleWriter
{
    public static readonly object Lock = new();

    public static void PrintError(string message)
    {
        lock (Lock)
        {
            WriteWithColor($"Ошибка: {message}\n", ConsoleColor.Red);
        }
    }

    public static void PrintInfo(string message)
    {
        lock (Lock)
        {
            WriteWithColor($"{message}\n", ConsoleColor.Cyan);
        }
    }

    public static void WriteWithColor(string text, ConsoleColor color)
    {
        var prev = Console.ForegroundColor;
        Console.ForegroundColor = color;
        Console.Write(text);
        Console.ForegroundColor = prev;
    }
}

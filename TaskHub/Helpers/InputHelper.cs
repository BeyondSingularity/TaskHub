namespace TaskHub.Helpers;

public static class InputHelper
{
    public static string ReadNonEmptyString(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            var input = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(input))
                return input.Trim();
            ConsoleWriter.PrintError("Поле не может быть пустым, попробуйте ещё раз.");
        }
    }

    public static string ReadOptionalString(string prompt)
    {
        Console.Write(prompt);
        return Console.ReadLine()?.Trim() ?? string.Empty;
    }

    public static int ReadInt(string prompt, int? min = null, int? max = null)
    {
        while (true)
        {
            Console.Write(prompt);
            var input = Console.ReadLine();
            if (int.TryParse(input, out var value))
            {
                if (min.HasValue && value < min.Value)
                {
                    ConsoleWriter.PrintError($"Значение должно быть не меньше {min.Value}.");
                    continue;
                }
                if (max.HasValue && value > max.Value)
                {
                    ConsoleWriter.PrintError($"Значение должно быть не больше {max.Value}.");
                    continue;
                }
                return value;
            }
            ConsoleWriter.PrintError("Введите корректное целое число.");
        }
    }

    public static TEnum ReadEnum<TEnum>(string prompt) where TEnum : struct, Enum
    {
        var values = Enum.GetValues<TEnum>();
        while (true)
        {
            Console.WriteLine(prompt);
            for (var i = 0; i < values.Length; i++)
                Console.WriteLine($"  {i + 1}. {values[i]}");

            Console.Write("> ");
            var input = Console.ReadLine();
            if (int.TryParse(input, out var choice) && choice >= 1 && choice <= values.Length)
                return values[choice - 1];

            if (Enum.TryParse<TEnum>(input, ignoreCase: true, out var byName))
                return byName;

            ConsoleWriter.PrintError("Некорректный выбор, попробуйте ещё раз.");
        }
    }

    public static DateTime ReadDateTime(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            var input = Console.ReadLine();
            if (DateHelper.TryParse(input ?? string.Empty, out var date))
                return date;
            ConsoleWriter.PrintError("Не удалось распознать дату. Форматы: yyyy-MM-dd, yyyy-MM-dd HH:mm, dd.MM.yyyy");
        }
    }

    public static Guid ReadGuid(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            var input = Console.ReadLine();
            if (Guid.TryParse(input, out var id))
                return id;
            ConsoleWriter.PrintError("Некорректный идентификатор задачи.");
        }
    }

    public static bool ReadYesNo(string prompt)
    {
        while (true)
        {
            Console.Write(prompt + " (y/n): ");
            var input = Console.ReadLine()?.Trim().ToLowerInvariant();
            if (input is "y" or "yes" or "д" or "да") return true;
            if (input is "n" or "no" or "н" or "нет") return false;
        }
    }
}

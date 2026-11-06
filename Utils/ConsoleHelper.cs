namespace Library.Utils;

public static class ConsoleTools
{

    /// <summary>
    /// Reads an optional integer; returns null if the user presses Enter.
    /// </summary>
    public static int? MyReadOptionalInt(string promptVal)
    {
        while (true)
        {
            Console.Write($"{promptVal}: ");
            var rawVal = Console.ReadLine()?.Trim();
            if (string.IsNullOrEmpty(rawVal))
                return null;

            if (int.TryParse(rawVal, out var val))
                return val;

            OutputError("Введіть коректне ціле число або залиште порожнім.");
        }
    }

    /// <summary>
    /// Reads an optional string from the console; returns null if empty.
    /// </summary>
    public static string? MyReadOptionalString(string promptVal)
    {
        Console.Write($"{promptVal}: ");
        var entered = Console.ReadLine()?.Trim();
        return string.IsNullOrEmpty(entered) ? null : entered;
    }

    /// <summary>
    /// Reads an integer with a default value when the user presses Enter.
    /// </summary>
    public static int MyReadIntWithDefault(string promptVal, int defaultVal, int? minVal = null, int? maxVal = null)
    {
        while (true)
        {
            Console.Write($"{promptVal} [{defaultVal}]: ");
            var rawVal = Console.ReadLine()?.Trim();
            if (string.IsNullOrEmpty(rawVal))
                return defaultVal;

            if (int.TryParse(rawVal, out var val) && MyIsInRange(val, minVal, maxVal))
                return val;

            if (!int.TryParse(rawVal, out _))
                OutputError("Введіть коректне ціле число.");
        }
    }
    /// <summary>
    /// Prints a section header to the console.
    /// </summary>
    public static void OutputHeader(string heading) => Console.WriteLine($"\n=== {heading} ===");

    /// <summary>
    /// Reads a non-empty string from the console, repeating until valid input is given.
    /// </summary>
    public static string MyReadRequiredString(string promptVal)
    {
        while (true)
        {
            Console.Write($"{promptVal}: ");
            var entered = Console.ReadLine()?.Trim();
            if (!string.IsNullOrEmpty(entered))
                return entered;

            OutputError("Значення не може бути порожнім.");
        }
    }

    /// <summary>
    /// Reads a valid integer within an optional inclusive range.
    /// </summary>
    public static int MyReadInt(string promptVal, int? minVal = null, int? maxVal = null)
    {
        while (true)
        {
            Console.Write($"{promptVal}: ");
            var rawVal = Console.ReadLine()?.Trim();
            if (int.TryParse(rawVal, out var val) && MyIsInRange(val, minVal, maxVal))
                return val;

            if (!int.TryParse(rawVal, out _))
                OutputError("Введіть коректне ціле число.");
        }
    }

    private static bool MyIsInRange(int val, int? minVal, int? maxVal)
    {
        if (minVal.HasValue && val < minVal.Value)
        {
            OutputError($"Число має бути не менше {minVal.Value}.");
            return false;
        }
        if (maxVal.HasValue && val > maxVal.Value)
        {
            OutputError($"Число має бути не більше {maxVal.Value}.");
            return false;
        }
        return true;
    }

    /// <summary>
    /// Prints an error message to the console.
    /// </summary>
    public static void OutputError(string messageVal) => Console.WriteLine($"Помилка: {messageVal}");

    /// <summary>
    /// Reads a string with a default value when the user presses Enter.
    /// </summary>
    public static string MyReadStringWithDefault(string promptVal, string defaultVal)
    {
        Console.Write($"{promptVal} [{defaultVal}]: ");
        var entered = Console.ReadLine()?.Trim();
        return string.IsNullOrEmpty(entered) ? defaultVal : entered;
    }

    /// <summary>
    /// Prints a success message to the console.
    /// </summary>
    public static void OutputSuccess(string messageVal) => Console.WriteLine($"Успіх: {messageVal}");
}

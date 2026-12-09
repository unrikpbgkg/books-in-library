static string ReadNonEmpty(string prompt)
{
    while (true)
    {
        Console.Write(prompt);
        var s = Console.ReadLine()?.Trim();
        if (!string.IsNullOrEmpty(s)) return s;
        Console.WriteLine("Поле не может быть пустым.");
    }
}

static int ReadInt(string prompt, int min, int max)
{
    while (true)
    {
        Console.Write(prompt);
        if (int.TryParse(Console.ReadLine(), out var v) && v >= min && v <= max) return v;
        Console.WriteLine($"Введите целое число от {min} до {max}.");
    }
}

static decimal ReadDecimal(string prompt, decimal min, decimal max)
{
    while (true)
    {
        Console.Write(prompt);
        if (decimal.TryParse(Console.ReadLine(),
            System.Globalization.NumberStyles.Number,
            System.Globalization.CultureInfo.CurrentCulture, out var v) && v >= min && v <= max)
            return v;
        Console.WriteLine($"Введите число от {min} до {max}.");
    }
}

static bool ReadBool(string prompt)
{
    while (true)
    {
        Console.Write(prompt);
        var s = Console.ReadLine()?.Trim().ToLower();
        if (s == "y" || s == "yes" || s == "д" || s == "да") return true;
        if (s == "n" || s == "no"  || s == "н" || s == "нет") return false;
        Console.WriteLine("Ответьте y или n.");
    }
}
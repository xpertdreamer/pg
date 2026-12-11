namespace Playground.Utility;

using Clr = ConsoleColor;

public static class ErrorMapper
{
    private static void Write(string text, ConsoleColor color)
    {
        Console.ForegroundColor = color;
        Console.Write(text);
    }

    public static void Dump((string From, string Message) source)
    {
        Console.Write($"{DateTime.Now.ToString("yyyy-MM-dd_HH:mm:ss")}\t");
        Write($"{source.From} ", Clr.Yellow);
        Write("raised ", Clr.White);
        Write($"'{source.Message}'\n", Clr.Red);
        Console.ResetColor();
    }

    public static void DumpAll(IReadOnlyList<(string, string)> errors)
    {
        foreach (var e in errors)
            Dump(e);
    }
}

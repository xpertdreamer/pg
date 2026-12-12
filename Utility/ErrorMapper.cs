using static Playground.Utility.Printer;

namespace Playground.Utility;

using Clr = ConsoleColor;

public static class ErrorMapper
{
    public static void Dump((string From, string Message) source)
    {
        Console.Write($"{DateTime.Now.ToString("yyyy-MM-dd_HH:mm:ss")}\t");
        PrintColor($"{source.From} ", Clr.Yellow);
        PrintColor("raised ", Clr.White);
        PrintColor($"'{source.Message}'\n", Clr.Red);
        Console.ResetColor();
    }

    public static void DumpAll(IReadOnlyList<(string, string)> errors)
    {
        foreach (var e in errors)
            Dump(e);
    }
}

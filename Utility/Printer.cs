namespace Playground.Utility;

using Clr = ConsoleColor;

public static class Printer
{
    public static void PrintColor(string text, Clr color)
    {
        Console.ForegroundColor = color;
        Console.Write(text);
        Console.ResetColor();
    }

    // TODO: do do do do recursive approach
    public static void PrintTree(string path)
    {
        var full = Path.GetFullPath(path);
        _ = full;
        PrintColor("unimplemented tree\n", Clr.Green);
    }
}

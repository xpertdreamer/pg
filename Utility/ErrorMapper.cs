namespace Playground.Utility;

public static class ErrorMapper
{
    public static void Dump((string From, string Message) source)
    {
        var timestamp = DateTime.Now.ToString("yyyy-MM-dd_HH:mm:ss");
        Console.WriteLine($"{timestamp}\t{source.From} raised '{source.Message}'");
    }

    public static void DumpAll(IReadOnlyList<(string, string)> errors)
    {
        foreach (var e in errors)
            Dump(e);
    }
}

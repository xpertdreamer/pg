using Playground.Core;
using System.CommandLine;

// TODO: command to change template name in current session
class Pg
{
    public static int Main(string[] args)
    {
        if (args.Length < 1) {
            Console.WriteLine("Usage: playground -t <template-path>");
        }
        var templateOption = new Option<string>("--template", "-t")
        {
            Description = "Specify the path to the template",
            DefaultValueFactory = _ => "empty"
        };
        var rootCommand = new RootCommand("A simple template engine")
        {
            templateOption
        };

        rootCommand.SetAction(parseResult =>
        {
            string path = parseResult.GetValue(templateOption) ?? "empty";
            GetTemplate(path);
        });

        return rootCommand.Parse(args).Invoke();
    }

    private static void GetTemplate(string name) {
        Template? template = TemplateLoader.Load(name) ?? Template.Default;
        if (template == Template.Default) {
            Console.WriteLine("not found");
        }
        Console.WriteLine($"name: {template.Name}");
        Console.WriteLine($"directories: {string.Join(", ", template.Directories)}");
        Console.WriteLine($"files:");
        foreach(var f in template.Files) {
            Console.WriteLine($"\t{f.Path} | {f.Content}");
        }
    }
}

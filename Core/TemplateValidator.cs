namespace Playground.Core;

public readonly record struct ValidationResult(bool isValid, IReadOnlyList<(string, string)> errors)
{
    public static ValidationResult Success() => new(true, Array.Empty<(string, string)>());
    public static ValidationResult Fail(IReadOnlyList<(string, string)> errors) => new(false, errors);
}

class TemplateValidator
{
    IReadOnlyList<(string, string)> errors;

    public TemplateValidator()
    {
        errors = Array.Empty<(string, string)>();
    }

    private bool IsPathWithin(string path)
    {
        return true;
    }

    // TODO: path traversal security
    private bool ValidateDirectories(List<string>? dirs)
    {
        // handle template null pointer
        if (dirs is null) return true;
        // check if we have directories in template
        if (dirs.Count == 0) return true;
        foreach (var d in dirs)
        {
            if (string.IsNullOrWhiteSpace(d))
                errors.Append(("Directories Validation", "Path cannot be empty"));
            Console.WriteLine(d);
        }
        return true;
    }

    private bool ValidateFiles()
    {

    }

    public ValidationResult TryValidate(Template? t)
    {
        if (t is null)
            return ValidationResult.Fail([("Initialization", "Template is null pointer")]);
        ValidateDirectories(t.Directories);

        return errors.Count == 0 ? ValidationResult.Success() : ValidationResult.Fail(errors);
    }
}

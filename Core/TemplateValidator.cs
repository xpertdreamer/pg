namespace Playground.Core;

public readonly record struct ValidationResult(bool isValid, IReadOnlyList<string> errors)
{
    public static ValidationResult Success() => new(true, Array.Empty<string>());
    public static ValidationResult Fail(IReadOnlyList<string> errors) => new(false, errors);
}

class TemplateValidator
{
    private bool IsPathWithin(string path)
    {
        return true;
    }

    // TODO: path traversal security
    private bool ValidateDirectories(List<string>? dirs, List<string> errors)
    {
        // handle template null pointer
        if (dirs is null) return true;
        // check if we have directories in template
        if (dirs.Count == 0) return true;
        foreach (var d in dirs)
        {
            if (string.IsNullOrWhiteSpace(d))
                errors.Add("Path cannot be empty");
            Console.WriteLine(d);
        }
        return true;
    }

    public ValidationResult TryValidate(Template? t)
    {
        if (t is null)
            return ValidationResult.Fail(["Template is null pointer"]);
        var errors = new List<string>();
        ValidateDirectories(t.Directories, errors);
        return errors.Count == 0 ? ValidationResult.Success() : ValidationResult.Fail(errors);
    }
}

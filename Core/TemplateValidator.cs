namespace Playground.Core;

public readonly record struct ValidationResult(bool isValid, IReadOnlyList<(string, string)> errors)
{
    public static ValidationResult Success() => new(true, Array.Empty<(string, string)>());
    public static ValidationResult Fail(IReadOnlyList<(string, string)> errors) => new(false, errors);
}

class TemplateValidator
{
    private readonly List<(string, string)> errors = [];

    private bool IsPathWithin(string path)
    {
        return true;
    }

    // TODO: path traversal security (within directory)
    private bool ValidateDirectories(List<string>? dirs)
    {
        // handle template null pointer
        if (dirs is null) return true;
        // check if we have directories in template
        if (dirs.Count == 0) return true;
        foreach (var d in dirs)
        {
            if (string.IsNullOrWhiteSpace(d))
                errors.Add(("Directories Validation", "Path cannot be empty"));
            Console.WriteLine(d);
        }
        return true;
    }

    private bool ValidateFiles(List<TemplateFile>? files, List<string>? dirs)
    {
        if (files is null || files.Count == 0) return true;
        var normalized = dirs?.Where(d => !string.IsNullOrWhiteSpace(d))
            .Select(d => d.Replace('\\', '/').Trim('/'))
            .ToHashSet(StringComparer.Ordinal) ?? [];
        foreach (var f in files)
        {
            var path = f.Path;
            // TODO: also check for path traversal and access violation
            if (string.IsNullOrWhiteSpace(path))
            {
                errors.Add(("Files Validation", $"File path cannot be empty"));
                continue;
            }
            var parts = path.Split(['/', '\\']);
            if (parts.Length <= 1) continue;
            // exclude file name from path
            var parent = string.Join('/', parts[..^1]);
            if (!normalized.Contains(parent))
            {
                errors.Add(("Files Validation", $"Parent directory '{parent} is not defined in template'"));
            }
        }
        return true;
    }

    public ValidationResult TryValidate(Template? t)
    {
        if (t is null)
            return ValidationResult.Fail([("Initialization", "Template is null pointer")]);
        ValidateDirectories(t.Directories);
        ValidateFiles(t.Files, t.Directories);
        return errors.Count == 0 ? ValidationResult.Success() : ValidationResult.Fail(errors);
    }
}

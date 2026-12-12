public readonly record struct BuildingResult(bool status, IReadOnlyList<(string, string)> Errors)
{
    public static BuildingResult Success() => new(true, Array.Empty<(string, string)>());
    public static BuildingResult Fail(IReadOnlyList<(string, string)> Errors) => new(false, Errors);
}

public readonly record struct ValidationResult(bool isValid, IReadOnlyList<(string, string)> Errors)
{
    public static ValidationResult Success() => new(true, Array.Empty<(string, string)>());
    public static ValidationResult Fail(IReadOnlyList<(string, string)> Errors) => new(false, Errors);
}

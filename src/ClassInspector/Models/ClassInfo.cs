namespace ClassInspector.Models;

public sealed class ClassInfo
{
    public string Class { get; init; } = "";
    public string? Superclass { get; init; }
    public List<string> Interfaces { get; init; } = new();
    public List<FieldInfoModel> Fields { get; init; } = new();
    public List<MethodInfoModel> Methods { get; init; } = new();
    public List<string> Annotations { get; init; } = new();
}
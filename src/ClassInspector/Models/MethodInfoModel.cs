namespace ClassInspector.Models;

public sealed class MethodInfoModel
{
    public string Access { get; init; } = "";
    public string Name { get; init; } = "";
    public List<string> Params { get; init; } = [];
    public string ReturnType { get; init; } = "";
}
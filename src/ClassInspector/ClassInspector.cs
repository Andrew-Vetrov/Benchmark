using ClassInspector.Analysis;
using ClassInspector.Formatting;

namespace ClassInspector;

public static class ClassInspector
{
    public static string Inspect(Type type, string format)
    {
        var analysis = TypeAnalyzer.Analyze(type);
        var hierarchy = HierarchyBuilder.Build(type);

        return format.ToUpperInvariant() switch
        {
            "TEXT" => TextFormatter.Format(analysis, hierarchy),
            "JSON" => JsonFormatter.Format(analysis, hierarchy),
            _ => throw new ArgumentException("Unsupported format")
        };
    }

    public static T Create<T>(Type type)
    {
        return ObjectGenerator.Create<T>(type);
    }
}
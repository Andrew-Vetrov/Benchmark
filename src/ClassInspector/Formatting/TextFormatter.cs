using System.Text;

namespace ClassInspector.Formatting;

public static class TextFormatter
{
    public static string Format(dynamic info, object hierarchy)
    {
        var sb = new StringBuilder();

        sb.AppendLine($"Class: {info.Class}");
        sb.AppendLine($"Superclass: {info.Superclass}");
        sb.AppendLine("Interfaces:");
        foreach (var i in info.Interfaces)
        {
            sb.AppendLine($"  - {i}");
        }

        sb.AppendLine("Fields:");
        foreach (var f in info.Fields)
        {
            sb.AppendLine($"  - {f.Access} {f.Name} ({f.Type})");
        }

        sb.AppendLine("Methods:");
        foreach (var m in info.Methods)
        {
            sb.AppendLine($"  - {m.Access} {m.Name}({string.Join(", ", m.Params)}) : {m.ReturnType}");
        }

        sb.AppendLine("Annotations:");
        foreach (var a in info.Annotations)
        {
            sb.AppendLine($"  - @{a}");
        }

        sb.AppendLine("Hierarchy:");
        sb.AppendLine($"{((Dictionary<string, object>)hierarchy).Keys.First()}");
        PrintHierarchy(((Dictionary<string, object>)hierarchy).Values.First(), sb, 0);

        return sb.ToString();
    }

    private static void PrintHierarchy(object node, StringBuilder sb, int indent)
    {
        foreach (var kv in (Dictionary<string, object>)node)
        {
            sb.AppendLine($"{new string(' ', indent * 4 + 2)}└── {kv.Key}");
            PrintHierarchy(kv.Value, sb, indent + 1);
        }
    }
}
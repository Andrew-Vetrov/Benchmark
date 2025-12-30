using System.Reflection;
using ClassInspector.Models;

namespace ClassInspector.Analysis;

public static class TypeAnalyzer
{
    public static ClassInfo Analyze(Type type)
    {
        return new ClassInfo
        {
            Class = type.FullName ?? type.Name,
            Superclass = type.BaseType?.Name,
            Interfaces = type.GetInterfaces()
                .Select(i => i.Name)
                .ToList(),
            Fields = type.GetFields(BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public)
                .Select(f => new FieldInfoModel
                {
                    Access = f.IsPublic ? "public"
                        : f.IsPrivate ? "private"
                        : f.IsFamily ? "protected"
                        : "unknown",
                    Name = CleanFieldName(f),
                    Type = f.FieldType.Name
                })
                .ToList(),
            Methods = type.GetMethods(
                    BindingFlags.Instance |
                    BindingFlags.Public |
                    BindingFlags.DeclaredOnly
                )
                .Select(m => new MethodInfoModel
                {
                    Access = m.IsPublic ? "public"
                        : m.IsPrivate ? "private"
                        : m.IsFamily ? "protected"
                        : "unknown",
                    Name = m.Name,
                    Params = m.GetParameters()
                        .Select(p => p.ParameterType.Name)
                        .ToList(),
                    ReturnType = m.ReturnType.Name
                })
                .ToList(),
            Annotations = Attribute.GetCustomAttributes(type)
                .Select(a => a.GetType().Name)
                .ToList()
        };
    }

    private static string CleanFieldName(FieldInfo f)
    {
        if (!f.Name.StartsWith('<') || !f.Name.Contains('>'))
        {
            return f.Name;
        }

        var start = f.Name.IndexOf('<') + 1;
        var end = f.Name.IndexOf('>');
        return f.Name.Substring(start, end - start).ToLower();
    }
}
using System.Reflection;

namespace ClassInspector.Analysis;

public static class HierarchyBuilder
{
    public static Dictionary<string, object> Build(Type type)
    {
        var asm = Assembly.GetExecutingAssembly();
        var allTypes = asm.GetTypes();

        var root = FindRoot(type);
        return new Dictionary<string, object> { [root.Name] = BuildNode(root, allTypes) };
    }

    private static Type FindRoot(Type type)
    {
        var current = type;

        while (current.BaseType != null &&
               current.BaseType != typeof(object))
        {
            current = current.BaseType;
        }

        return current;
    }

    private static object BuildNode(Type type, Type[] allTypes)
    {
        var children = allTypes
            .Where(t => t.BaseType == type)
            .OrderBy(t => t.Name);

        return children.ToDictionary(
            c => c.Name,
            c => BuildNode(c, allTypes)
        );
    }
}
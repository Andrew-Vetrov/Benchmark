using System.Collections;

namespace ClassInspector;

public static class ObjectGenerator
{
    public static T Create<T>(Type type)
    {
        return (T)CreateObject(type, 0)!;
    }

    private static object? CreateObject(Type type, int depth)
    {
        if (depth > 3)
        {
            return null;
        }

        if (type == typeof(string))
        {
            return Guid.NewGuid().ToString();
        }

        if (type == typeof(int))
        {
            return Random.Shared.Next(1, 100);
        }

        if (type == typeof(bool))
        {
            return Random.Shared.Next(2) == 1;
        }

        if (type == typeof(DateTime))
        {
            return DateTime.Now;
        }

        if (type.IsArray)
        {
            var el = type.GetElementType()!;
            var arr = Array.CreateInstance(el, 2);
            for (var i = 0; i < 2; i++)
            {
                arr.SetValue(CreateObject(el, depth + 1), i);
            }

            return arr;
        }

        if (typeof(IList).IsAssignableFrom(type))
        {
            return Activator.CreateInstance(type);
        }

        var ctor = type.GetConstructors()
            .OrderBy(c => c.GetParameters().Length)
            .FirstOrDefault();

        if (ctor == null)
        {
            return Activator.CreateInstance(type);
        }

        var args = ctor.GetParameters()
            .Select(p => CreateObject(p.ParameterType, depth + 1))
            .ToArray();

        return ctor.Invoke(args);
    }
}
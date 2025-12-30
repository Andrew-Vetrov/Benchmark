using System.Text.Json;
using ClassInspector.Models;

namespace ClassInspector.Formatting;

public static class JsonFormatter
{
    public static string Format(ClassInfo info, object hierarchy)
    {
        var obj = new
        {
            @class = info.Class,
            superclass = info.Superclass,
            interfaces = info.Interfaces,
            fields = info.Fields.Select(f => new { access = f.Access, name = f.Name, type = f.Type }),
            methods = info.Methods.Select(m => new { access = m.Access, name = m.Name, @params = m.Params, returnType = m.ReturnType }),
            annotations = info.Annotations,
            hierarchy
        };

        return JsonSerializer.Serialize(obj,
            new JsonSerializerOptions { WriteIndented = true });
    }
}
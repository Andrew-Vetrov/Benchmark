using System.CommandLine;

var classOption = new Option<string>(
    ["--class", "-c"],
    "Full class name")
{
    IsRequired = true
};

var formatOption = new Option<string>(
    ["--format", "-f"],
    () => "TEXT",
    "TEXT or JSON");

var rootCommand = new RootCommand("ClassInspector");
rootCommand.AddOption(classOption);
rootCommand.AddOption(formatOption);

rootCommand.SetHandler((className, format) =>
{
    try
    {
        var type = Type.GetType(className);
        if (type == null)
        {
            throw new ArgumentException("Class not found");
        }

        Console.WriteLine(ClassInspector.ClassInspector.Inspect(type, format));
        Environment.Exit(0);
    }
    catch (ArgumentException e)
    {
        Console.Error.WriteLine(e.Message);
        Environment.Exit(2);
    }
    catch (Exception e)
    {
        Console.Error.WriteLine(e);
        Environment.Exit(1);
    }
}, classOption, formatOption);

return await rootCommand.InvokeAsync(args);
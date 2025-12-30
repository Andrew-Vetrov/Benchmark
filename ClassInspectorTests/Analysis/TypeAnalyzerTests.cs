using ClassInspector.Analysis;
using ClassInspector.Sample;

namespace ClassInspectorTests.Analysis;

public class TypeAnalyzerTests
{
    [Test]
    public void Analyze_Person_ReturnsCorrectClassInfo()
    {
        var info = TypeAnalyzer.Analyze(typeof(Person));

        Assert.That(info.Class, Is.EqualTo("ClassInspector.Sample.Person"));
        Assert.That(info.Superclass, Is.EqualTo("Human"));

        Assert.That(info.Interfaces, Does.Contain("Named"));
        Console.WriteLine(info.Fields[0].Name
            , info.Fields[0].Access
            , info.Fields[0].Type);

        Assert.That(
            info.Fields.Any(f =>
                f is { Name: "name", Access: "private", Type: "String" }),
            Is.True);

        Assert.That(
            info.Fields.Any(f =>
                f is { Name: "age", Access: "private", Type: "Int32" }),
            Is.True);

        Assert.That(
            info.Methods.Any(m => m.Name == "get_Name"),
            Is.True);

        Assert.That(
            info.Methods.Any(m => m.Name == "set_Name"),
            Is.True);
    }
}
using ClassInspector.Analysis;
using ClassInspector.Formatting;
using ClassInspector.Sample;

namespace ClassInspectorTests.Formatting;

public class TextFormatterTests
{
    [Test]
    public void TextFormat_ContainsBasicSections()
    {
        var info = TypeAnalyzer.Analyze(typeof(Person));
        var hierarchy = HierarchyBuilder.Build(typeof(Person));

        var text = TextFormatter.Format(info, hierarchy);

        Assert.That(text, Does.Contain("Class: ClassInspector.Sample.Person"));
        Assert.That(text, Does.Contain("Superclass: Human"));
        Assert.That(text, Does.Contain("Fields:"));
        Assert.That(text, Does.Contain("Methods:"));
        Assert.That(text, Does.Contain("Hierarchy:"));
        Assert.That(text, Does.Contain("Manager"));
    }
}
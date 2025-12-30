using System.Text.Json;
using ClassInspector.Analysis;
using ClassInspector.Formatting;
using ClassInspector.Sample;

namespace ClassInspectorTests.Formatting;

public class JsonFormatterTests
{
    [Test]
    public void JsonFormat_IsValidJson_AndContainsClass()
    {
        var info = TypeAnalyzer.Analyze(typeof(Person));
        var hierarchy = HierarchyBuilder.Build(typeof(Person));

        var json = JsonFormatter.Format(info, hierarchy);

        using var doc = JsonDocument.Parse(json);
        var root = doc.RootElement;

        Assert.Multiple(() =>
        {
            Assert.That(root.GetProperty("class").GetString(), Is.EqualTo("ClassInspector.Sample.Person"));
            Assert.That(root.TryGetProperty("fields", out _), Is.True);
            Assert.That(root.TryGetProperty("methods", out _), Is.True);
            Assert.That(root.TryGetProperty("hierarchy", out _), Is.True);
        });
    }
}
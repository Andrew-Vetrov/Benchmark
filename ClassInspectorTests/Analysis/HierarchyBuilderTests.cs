using ClassInspector.Analysis;
using ClassInspector.Sample;

namespace ClassInspectorTests.Analysis;

public class HierarchyBuilderTests
{
    [Test]
    public void BuildHierarchy_FromManager_IncludesAllParents()
    {
        var hierarchy = HierarchyBuilder.Build(typeof(Manager));

        Assert.That(hierarchy, Is.InstanceOf<Dictionary<string, object>>());

        Assert.That(hierarchy.ContainsKey("Human"), Is.True);

        var person = (Dictionary<string, object>)hierarchy["Human"];
        Assert.That(person.ContainsKey("Person"), Is.True);

        var employee = (Dictionary<string, object>)person["Person"];
        Assert.That(employee.ContainsKey("Employee"), Is.True);

        var manager = (Dictionary<string, object>)employee["Employee"];
        Assert.That(manager.ContainsKey("Manager"), Is.True);
    }
}
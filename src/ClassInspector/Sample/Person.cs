namespace ClassInspector.Sample;

public class Person : Human, Named
{
    public Person()
    {
    }

    public Person(string name, int age)
    {
        Name = name;
        Age = age;
    }

    public string Name { get; set; } = string.Empty;

    public int Age { get; set; }
}
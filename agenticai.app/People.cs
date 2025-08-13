namespace agenticai.app;

using System.Collections.Generic;
using Json.Schema.Generation;

[Title("People"),
    Description("Represents a collection of persons.")]
public class People
{
    public List<Person> PersonList { get; set; } = new List<Person>();

    public override string ToString()
    {
        return $"People: {string.Join(", ", PersonList)}";
    }
}
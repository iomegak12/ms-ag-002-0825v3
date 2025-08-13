namespace agenticai.app;

using System.Collections.Generic;
using Json.Schema.Generation;

[Title("Person"),
    Description("Represents a person with personal information.")]
public class Person
{
    public int Id { get; set; } = 0;
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public List<string> Hobbies { get; set; } = new List<string>();
    public string PetName { get; set; } = string.Empty;
    public string FavoriteBook { get; set; } = string.Empty;

    public override string ToString()
    {
        return $"Id: {Id}, Name: {Name}, Email: {Email}, Phone: {PhoneNumber}, Address: {Address}, Hobbies: {string.Join(", ", Hobbies)}, Pet: {PetName}, Favorite Book: {FavoriteBook}";
    }
}
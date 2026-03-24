using WypozyczalniaSprzetu.Models.Enums;

public abstract class Person
{
    public Guid Id { get; } = Guid.NewGuid();
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public UserType Type { get; }
    public abstract int MaxRentals { get; }

    protected Person(UserType type, string firstName, string lastName)
    {
        Type = type;
        FirstName = firstName;
        LastName = lastName;
    }
    
}
using WypozyczalniaSprzetu.Models.Enums;

namespace WypozyczalniaSprzetu.Models.Users;

public class Employee : Person
{ 
    public override int MaxRentals => 5; 

    public Employee(string firstName, string lastName) 
        : base(UserType.Employee, firstName, lastName)
    {
    }
    
}
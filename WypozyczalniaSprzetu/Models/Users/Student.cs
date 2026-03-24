using WypozyczalniaSprzetu.Models.Enums;

namespace WypozyczalniaSprzetu.Models.Users;

public class Student : Person
{
    public override int MaxRentals => 2; 

    public Student(string firstName, string lastName) 
        : base(UserType.Student, firstName, lastName)
    {
    }

}
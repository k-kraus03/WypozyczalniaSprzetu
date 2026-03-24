namespace WypozyczalniaSprzetu.Models;

public class Rental
{
    public Guid Id { get; } = Guid.NewGuid();
    
    //who
    public Person Person { get; }
    
    //what
    public Sprzet Equipment { get; }
    
    //when and for how long
    public DateTime RentalDate { get; }
    public DateTime DueDate { get; }
    
    //when returned? might be null
    public DateTime? ReturnDate { get; private set; }
    
    //fee
    public decimal PenaltyFee { get; private set; }

    
    public Rental(Person person, Sprzet equipment, int rentDurationDays)
    {
        Person = person;
        Equipment = equipment;
        RentalDate = DateTime.Now;
        DueDate = RentalDate.AddDays(rentDurationDays); //calculate datre of return
        ReturnDate = null;
        PenaltyFee = 0;
    }
    
    public void MarkAsReturned(DateTime returnDate, decimal penalty)
    {
        ReturnDate = returnDate;
        PenaltyFee = penalty;
    }
    
    public bool IsActive => ReturnDate == null;
}

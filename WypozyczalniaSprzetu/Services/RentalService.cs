using WypozyczalniaSprzetu.Models;

namespace WypozyczalniaSprzetu.Services;

public class RentalService
{
    private readonly List<Sprzet> _equipment = new();
    private readonly List<Person> _users = new();
    private readonly List<Rental> _rentals = new();
    
    private readonly decimal _dailyPenaltyRate = 10.0m;
    
    public void AddUser(Person person) => _users.Add(person);
    public void AddEquipment(Sprzet item) => _equipment.Add(item);

    public IEnumerable<Sprzet> GetAllEquipment() => _equipment;
    public IEnumerable<Sprzet> GetAvailableEquipment() => _equipment.Where(e => e.Status == StatusDostepnosci.Dostepny);
    public IEnumerable<Person> GetAllUsers() => _users;
    
    public void RentEquipment(Person person, Sprzet equipment, int days)
    {
        //sprwadzenie warunkow
        if (equipment.Status != StatusDostepnosci.Dostepny)
        {
            throw new InvalidOperationException("Sprzęt nie jest w tej chwili dostępny.");
        }
        
        int activeRentalsCount = _rentals.Count(r => r.Person == person && r.IsActive);
        if (activeRentalsCount >= person.MaxRentals)
        {
            throw new InvalidOperationException("Użytkownik przekroczył limit aktywnych wypożyczeń.");
        }
        
        //wlasciwe wypozyczenie
        var rental = new Rental(person, equipment, days);
        _rentals.Add(rental);
        
        //zmiana statusu
        equipment.Status = StatusDostepnosci.Niedostepny;
    }

    public void ReturnEquipment(Rental rental)
    {
        if (!rental.IsActive)
        {
            throw new InvalidOperationException("To wypożyczenie zostało już zakończone");
        }

        DateTime actualReturnDate = DateTime.Now;

        decimal penalty = 0;

        if (actualReturnDate > rental.DueDate)
        {
            int delayDays = (actualReturnDate - rental.DueDate).Days;
            penalty = delayDays * _dailyPenaltyRate;
        }
        
        rental.MarkAsReturned(actualReturnDate, penalty);
        
        rental.Equipment.Status = StatusDostepnosci.Dostepny;
    }

    public void MarkAsUnavailable(Sprzet sprzet)
    {
        sprzet.Status = StatusDostepnosci.Niedostepny;
    }
    
    public List<Rental> GetActiveRentalsForPerson(Person person)
    {
        return _rentals.Where(r => r.Person == person && r.IsActive).ToList();
    }

    public List<Rental> GetOutDatedRentals()
    {
        return _rentals.Where(r => r.IsActive && DateTime.Now > r.DueDate).ToList();
    }
}
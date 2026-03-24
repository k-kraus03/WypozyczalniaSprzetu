using WypozyczalniaSprzetu.Models.Users;
using WypozyczalniaSprzetu.Services;

namespace WypozyczalniaSprzetu;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("=== SYSTEM WYPOŻYCZALNI SPRZĘTU IT ===");
        var rentalService = new RentalService();

        //Dodanie kilku egzemplarzy sprzętu różnych typów
        
        Console.WriteLine("\nDodawanie sprzętu...");
        var laptop1 = new Laptop("Dell XPS 15", "SN123", "Dell", 16, 512);
        var camera1 = new Camera("Sony A7 III", "CAM999", "Sony", 24.2, "4K");
        var monitor1 = new Monitor("LG UltraGear", "MON001", "LG", 27.0, PortType.HDMI);
        var laptop2 = new Laptop("MacBook Pro", "MAC777", "Apple", 32, 1024);

        rentalService.AddEquipment(laptop1);
        rentalService.AddEquipment(camera1);
        rentalService.AddEquipment(monitor1);
        rentalService.AddEquipment(laptop2);
        Console.WriteLine("Dodano 4 urządzenia.");

        //Dodanie kilku użytkowników różnych typów
        Console.WriteLine("\n[12] Dodawanie użytkowników...");
        var student1 = new Student("Jan", "Kowalski");
        var pracownik1 = new Employee("Anna", "Nowak");

        rentalService.AddUser(student1);
        rentalService.AddUser(pracownik1);
        Console.WriteLine("Dodano 1 studenta i 1 pracownika.");

        //Poprawne wypożyczenie sprzętu
        Console.WriteLine("\n[13] Poprawne wypożyczenie sprzętu...");
        rentalService.RentEquipment(student1, laptop1, 5); // Wypożycza na 5 dni
        Console.WriteLine($"Student {student1.FirstName} wypożyczył {laptop1.Name}. Status sprzętu: {laptop1.Status}");
        
        Console.WriteLine("\n[14] Próba wykonania niepoprawnych operacji");
        try
        {
            Console.WriteLine("-> Próba wypożyczenia niedostępnego sprzętu:");
            rentalService.RentEquipment(pracownik1, laptop1, 3); // laptop1 jest już u studenta
        }
        catch (Exception ex)
        {
            Console.WriteLine($"ZŁAPANO BŁĄD: {ex.Message}");
        }

        try
        {
            Console.WriteLine("-> Próba przekroczenia limitu studenta (limit = 2):");
            rentalService.RentEquipment(student1, camera1, 3); // 2. aktywne wypożyczenie (OK)
            rentalService.RentEquipment(student1, monitor1, 3); // 3. aktywne wypożyczenie (BŁĄD!)
        }
        catch (Exception ex)
        {
            Console.WriteLine($"ZŁAPANO BŁĄD: {ex.Message}");
        }

        //Zwrot sprzętu w terminie
        Console.WriteLine("\n[15] Zwrot sprzętu w terminie...");
        var aktywneWypozyczeniaStudenta = rentalService.GetActiveRentalsForPerson(student1);
        var wypozyczenieLaptopa = aktywneWypozyczeniaStudenta.First(r => r.Equipment == laptop1);
        
        rentalService.ReturnEquipment(wypozyczenieLaptopa);
        Console.WriteLine($"Zwrócono {laptop1.Name}. Naliczona kara: {wypozyczenieLaptopa.PenaltyFee} zł.");

        //Zwrot opóźniony skutkujący naliczeniem kary
        Console.WriteLine("\nSymulacja opóźnionego zwrotu i naliczenia kary...");
        //Wypożyczamy na -5 dni, żeby zasymulować, że termin zwrotu minął
        rentalService.RentEquipment(pracownik1, laptop2, -5); 
        var wypozyczeniePracownika = rentalService.GetActiveRentalsForPerson(pracownik1).First();
        
        rentalService.ReturnEquipment(wypozyczeniePracownika);
        Console.WriteLine($"Zwrócono {laptop2.Name} po terminie. Naliczona kara: {wypozyczeniePracownika.PenaltyFee} zł.");
        
        
        Console.WriteLine("Dostępny sprzęt w magazynie:");
        foreach (var eq in rentalService.GetAvailableEquipment())
        {
            Console.WriteLine($"- {eq.Name} (ID: {eq.Id})");
        }

        Console.WriteLine("\nAktualnie aktywne wypożyczenia w systemie:");
        foreach (var user in rentalService.GetAllUsers())
        {
            var aktywne = rentalService.GetActiveRentalsForPerson(user);
            if (aktywne.Any())
            {
                Console.WriteLine($"{user.FirstName} {user.LastName} ma {aktywne.Count} wypożyczony(e) sprzęt(y).");
            }
        }
        
        Console.WriteLine("\nSprzęt niedostępny / uszkodzony:");
        rentalService.MarkAsUnavailable(monitor1); // Psujemy monitor dla testu
        var zepsute = rentalService.GetAllEquipment().Where(e => e.Status == StatusDostepnosci.Niedostepny);
        foreach (var eq in zepsute)
        {
            Console.WriteLine($"- {eq.Name}");
        }
        
        Console.ReadLine();
    }
}
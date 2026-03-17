public abstract class Sprzet
{
    public Guid Id { get; } = Guid.NewGuid();

    public string Name { get; set; }

    public string SerialNumber { get; set; }

    public string Vendor { get; set; }

    public StatusDostepnosci Status { get; set; }

    protected Sprzet(string name, string serialNumber, string vendor, StatusDostepnosci status)
    {
        Name = name;
        SerialNumber = serialNumber;
        Vendor = vendor;
        Status = StatusDostepnosci.Dostepny;
    }
    
}

public class Laptop : Sprzet
{
    public Laptop(string name, string serialNumber, string vendor, 
        StatusDostepnosci status, int ramSize, int diskSize) : base(name, serialNumber, vendor, status)
    {
        RamSize = ramSize;
        DiskSize = diskSize;
    }

    public int RamSize { get; set; }
    public int DiskSize { get; set; }
}
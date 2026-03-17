public class Monitor : Sprzet
{
    public double Inches { get; set; }
    public PortType PortType { get; set; }
    
    public Monitor(string name, string serialNumber, string vendor, StatusDostepnosci status, double inches,
        PortType portType) : base(name, serialNumber, vendor, status)
    {
        Inches = inches;
        PortType = portType;
    }
}
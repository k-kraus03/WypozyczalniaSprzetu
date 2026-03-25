public class Monitor : Sprzet
{
    public double Inches { get; set; }
    public PortType PortType { get; set; }
    
    public Monitor(string name, string serialNumber, string vendor, double inches, PortType portType) 
        : base(name, serialNumber, vendor)
    {
        Inches = inches;
        PortType = portType;
    }
}
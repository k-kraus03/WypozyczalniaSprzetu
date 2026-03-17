public class Camera : Sprzet
{
    public Camera(string name, string serialNumber, string vendor, StatusDostepnosci status, double megaPixels,
        string videoResolution) : base(name, serialNumber, vendor, status)
    {
        MegaPixels = megaPixels;
        VideoResolution = videoResolution;
    }

    public double MegaPixels { get; set; }
    public string VideoResolution { get; set; }
    
    
}
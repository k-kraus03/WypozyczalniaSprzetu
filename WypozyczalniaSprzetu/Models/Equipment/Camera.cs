public class Camera : Sprzet
{
    public Camera(string name, string serialNumber, string vendor, double megaPixels, string videoResolution) 
        : base(name, serialNumber, vendor)
    {
        MegaPixels = megaPixels;
        VideoResolution = videoResolution;
    }

    public double MegaPixels { get; set; }
    public string VideoResolution { get; set; }
}
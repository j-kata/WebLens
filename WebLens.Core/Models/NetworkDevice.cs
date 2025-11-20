using SharpPcap;

namespace WebLens.Core.Models;

public class NetworkDevice
{
    private readonly ICaptureDevice device;

    internal NetworkDevice(ICaptureDevice device)
    {
        this.device = device;
        Name = device.Name;
        Description = device.Description ?? string.Empty;
    }

    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;

    internal ICaptureDevice CaptureDevice => device;
}

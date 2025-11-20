using WebLens.Core.Models;
using WebLens.Core.Services.Contracts;

namespace WebLens.Core.Services;

public class NetworkDeviceService() : INetworkDeviceService
{
    public IEnumerable<NetworkDevice> GetNetworkDevices()
    {
        var devices = SharpPcap.CaptureDeviceList.Instance;
        foreach (var device in devices)
            yield return new NetworkDevice(device);
    }
}
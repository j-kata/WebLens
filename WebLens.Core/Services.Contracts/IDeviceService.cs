using WebLens.Core.Models;

namespace WebLens.Core.Services.Contracts;

public interface IDeviceService
{
    IEnumerable<NetworkDevice> GetNetworkDevices();
}
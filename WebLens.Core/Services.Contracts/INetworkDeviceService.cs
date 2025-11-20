using WebLens.Core.Models;

namespace WebLens.Core.Services.Contracts;

public interface INetworkDeviceService
{
    IEnumerable<NetworkDevice> GetNetworkDevices();
}
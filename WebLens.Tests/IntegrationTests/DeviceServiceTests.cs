using WebLens.Core.Models;
using WebLens.Core.Services;

namespace WebLens.Tests.IntegrationTests;

[Trait("Category", "Integration")]
public class DeviceServiceIntegrationTests
{
    private readonly DeviceService _deviceService;
    private readonly List<NetworkDevice> _devices;

    public DeviceServiceIntegrationTests()
    {
        _deviceService = new DeviceService();
        _devices = [.. _deviceService.GetNetworkDevices()];
    }

    [Fact]
    public void GetNetworkDevices_ReturnsDevices()
    {
        Assert.NotEmpty(_devices);
    }

    [Fact]
    public void GetNetworkDevices_ReturnsCorrectType()
    {
        Assert.All(_devices, (device) => Assert.IsType<NetworkDevice>(device));
    }

    [Fact]
    public void GetNetworkDevices_DevicePropertiesAreSet()
    {
        Assert.All(_devices, device =>
        {
            Assert.False(string.IsNullOrWhiteSpace(device.Name));
            Assert.NotNull(device.Description);
        });
    }

    [Fact]
    public void GetNetworkDevices_ReturnsConsistentResult()
    {
        List<NetworkDevice> devicesAgain = [.. _deviceService.GetNetworkDevices()];
        Assert.Equal(_devices.Count, devicesAgain.Count);
        Assert.Equal(_devices.Select(d => d.Name), devicesAgain.Select(d => d.Name));
    }
}
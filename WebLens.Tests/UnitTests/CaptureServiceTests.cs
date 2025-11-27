using Moq;
using SharpPcap;
using WebLens.Core.Models;
using WebLens.Core.Services;

namespace WebLens.Tests.UnitTests;

public class CaptureServiceTests
{
    private readonly Mock<ICaptureDevice> _mockDevice;
    private readonly NetworkDevice _networkDevice;
    private readonly CaptureService _service;

    public CaptureServiceTests()
    {
        _mockDevice = new Mock<ICaptureDevice>();
        _networkDevice = new NetworkDevice(_mockDevice.Object)
        {
            Name = "Test Device",
            Description = "Mock capture device"
        };
        _service = new CaptureService(_networkDevice);
    }

    [Fact]
    public void Constructor_AcceptsNetworkDevice()
    {
        var device = new Mock<ICaptureDevice>();
        var networkDevice = new NetworkDevice(device.Object);

        var service = new CaptureService(networkDevice);

        Assert.NotNull(service);
    }

    [Fact]
    public void StartCapture_StartsCapture()
    {
        _service.StartCapture();

        _mockDevice.Verify(d => d.StartCapture(), Times.Once);
    }

    [Fact]
    public void StartCapture_ThrowsIfAlreadyCapturing()
    {
        _service.StartCapture();

        Assert.Throws<InvalidOperationException>(() => _service.StartCapture());
    }

    [Fact]
    public void StartCapture_SubscribesToPacketArrivalEvent()
    {
        _service.StartCapture();

        _mockDevice.VerifyAdd(d => d.OnPacketArrival += It.IsAny<PacketArrivalEventHandler>(), Times.Once);
    }

    [Fact]
    public void StopCapture_StopsCapture()
    {
        _service.StartCapture();
        _service.StopCapture();

        _mockDevice.Verify(d => d.StopCapture(), Times.Once);
    }

    [Fact]
    public void StopCapture_ClosesDevice()
    {
        _service.StartCapture();
        _service.StopCapture();

        _mockDevice.Verify(d => d.Close(), Times.Once);
    }

    [Fact]
    public void StopCapture_UnsubscribesFromPacketArrivalEvent()
    {
        _service.StartCapture();
        _service.StopCapture();

        _mockDevice.VerifyRemove(d => d.OnPacketArrival -= It.IsAny<PacketArrivalEventHandler>(), Times.Once);
    }

    [Fact]
    public void StopCapture_CallsMethodsInCorrectOrder()
    {
        var callOrder = new List<string>();

        _mockDevice.Setup(d => d.StopCapture())
            .Callback(() => callOrder.Add("StopCapture"));
        _mockDevice.Setup(d => d.Close())
            .Callback(() => callOrder.Add("Close"));

        _service.StartCapture();
        _service.StopCapture();

        Assert.Equal(new[] { "StopCapture", "Close" }, callOrder);
    }

    [Fact]
    public void StopCapture_ReturnsImmediately_IfNotCapturing()
    {
        _service.StopCapture();

        _mockDevice.Verify(d => d.StopCapture(), Times.Never);
        _mockDevice.Verify(d => d.Close(), Times.Never);
    }

    [Fact]
    public void OnPacketCaptured_CanSubscribeToEvent()
    {
        _service.OnPacketCaptured += (sender, packet) => { };

        Assert.True(true);
    }

    [Fact]
    public void OnPacketCaptured_CanUnsubscribeFromEvent()
    {
        EventHandler<CapturedPacket> handler = (sender, packet) => { };

        _service.OnPacketCaptured += handler;
        _service.OnPacketCaptured -= handler;

        Assert.True(true);
    }
}
using SharpPcap;
using WebLens.Core.Services.Contracts;
using WebLens.Core.Models;
using WebLens.Core.Constants;

namespace WebLens.Core.Services;

public class NetworkCaptureService(NetworkDevice networkDevice) :
    INetworkCaptureService
{
    private readonly ICaptureDevice device = networkDevice.CaptureDevice;
    public event EventHandler<PacketData>? OnPacketCaptured;

    public void StartCapture(
        CaptureMode mode = CaptureMode.Promiscuous,
        int readTimeoutMilliseconds = 1000)
    {
        device.OnPacketArrival += OnPacketArrival;
        device.Open(MapToDeviceModes(mode), readTimeoutMilliseconds);
        device.StartCapture();
    }

    public void StopCapture()
    {
        device.OnPacketArrival -= OnPacketArrival;
        device.StopCapture();
        device.Close();
    }

    private void OnPacketArrival(object sender, PacketCapture e) =>
        OnPacketCaptured?.Invoke(this, new PacketData(e));

    private static DeviceModes MapToDeviceModes(CaptureMode mode) =>
        mode switch
        {
            CaptureMode.None => DeviceModes.None,
            CaptureMode.Promiscuous => DeviceModes.Promiscuous,
            CaptureMode.DataTransferUdp => DeviceModes.DataTransferUdp,
            CaptureMode.NoCaptureRemote => DeviceModes.NoCaptureRemote,
            CaptureMode.NoCaptureLocal => DeviceModes.NoCaptureLocal,
            CaptureMode.MaxResponsiveness => DeviceModes.MaxResponsiveness,
            _ => DeviceModes.None
        };
}
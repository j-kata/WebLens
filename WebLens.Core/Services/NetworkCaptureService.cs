namespace WebLens.Core.Services;

using SharpPcap;
using WebLens.Core.Services.Contracts;
using WebLens.Core.Models;

public class NetworkCaptureService(ICaptureDevice device) : INetworkCaptureService
{
    public event EventHandler<PacketData>? OnPacketCaptured;

    public void StartCapture()
    {
        device.OnPacketArrival += OnPacketArrival;
        device.Open(DeviceModes.Promiscuous, 1000);
        device.StartCapture();
    }

    public void StopCapture()
    {
        device.OnPacketArrival -= OnPacketArrival;
        device.StopCapture();
        device.Close();
    }

    private void OnPacketArrival(object sender, PacketCapture e)
    {
        OnPacketCaptured?.Invoke(this, new PacketData(e));
    }
}
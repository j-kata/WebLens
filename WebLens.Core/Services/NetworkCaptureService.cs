namespace WebLens.Core.Services;

using SharpPcap;
using WebLens.Core.Services.Contracts;

public class PacketData(RawCapture rawPacket)
{
    public readonly string date = rawPacket.Timeval.Date.ToString();
    public readonly int milliseconds = rawPacket.Timeval.Date.Millisecond;
    public readonly string linkLayerType = rawPacket.LinkLayerType.ToString();
    public readonly byte[] data = rawPacket.Data;

    override public string ToString() =>
        $"At: {date}:{milliseconds}: MAC:{linkLayerType} -> MAC:{data}";
}

public class NetworkCaptureService(ICaptureDevice device) : INetworkCaptureService
{
    public event EventHandler<PacketData>? OnPacketCaptured;

    public void StartCapture()
    {
        device.OnPacketArrival += OnPacketArrival;
        device.Open(DeviceModes.Promiscuous, 1000);
        device.StartCapture();
    }

    private void OnPacketArrival(object sender, PacketCapture e)
    {
        var rawPacket = e.GetPacket();
        var packetInfo = new PacketData(rawPacket);
        OnPacketCaptured?.Invoke(this, packetInfo);
    }

    public void StopCapture()
    {
        device.OnPacketArrival -= OnPacketArrival;
        device.StopCapture();
        device.Close();
    }
}
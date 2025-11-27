using PacketDotNet;
using SharpPcap;

namespace WebLens.Core.Models;

public class CapturedPacket(PacketCapture packetCapture)
{
    private readonly RawCapture rawPacket = packetCapture.GetPacket();

    public byte[] RawData => rawPacket.Data;
    public LinkLayers LinkLayerType => rawPacket.LinkLayerType;
    public int Length => rawPacket.Data.Length;
    public DateTime Timestamp => rawPacket.Timeval.Date;

    public override string ToString() =>
        $"Packet captured at {Timestamp}, Length: {Length} bytes";
}
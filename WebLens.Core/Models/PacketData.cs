using SharpPcap;

namespace WebLens.Core.Models;

public class PacketData(PacketCapture packetCapture)
{
    public readonly RawCapture packet = packetCapture.GetPacket();

    public override string ToString()
    {
        return $"Packet captured at {packet.Timeval.Date}, Length: {packet.Data.Length} bytes";
    }

}
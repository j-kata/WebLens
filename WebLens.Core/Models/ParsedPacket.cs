using System.Text;
using WebLens.Core.Models.ProtocolData;

namespace WebLens.Core.Models;

public class ParsedPacket(
    TcpInfo? tcpData, UdpInfo? udpData,
    IpInfo? ipData, EthernetInfo? ethernetData,
    ArpInfo? arpData,
    DateTime timestamp, int length)
{
    public TcpInfo? TcpData { get; init; } = tcpData;
    public UdpInfo? UdpData { get; init; } = udpData;
    public IpInfo? IpData { get; init; } = ipData;
    public EthernetInfo? EthernetData { get; init; } = ethernetData;
    public ArpInfo? ArpData { get; init; } = arpData;
    public DateTime Timestamp { get; init; } = timestamp;
    public int Length { get; init; } = length;

    override public string ToString()
    {
        StringBuilder sb = new();
        sb.AppendLine($"Parsed Packet at {Timestamp}, Length: {Length} bytes");
        if (TcpData != null) sb.AppendLine($"TCP: {TcpData}");
        if (UdpData != null) sb.AppendLine($"UDP: {UdpData}");
        if (IpData != null) sb.AppendLine($"IP: {IpData}");
        if (EthernetData != null) sb.AppendLine($"Ethernet: {EthernetData}");
        if (ArpData != null) sb.AppendLine($"ARP: {ArpData}");
        return sb.ToString();
    }
}
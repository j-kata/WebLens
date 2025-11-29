using System.Text;
using WebLens.Core.Models.ProtocolData;

namespace WebLens.Core.Models;

public class ParsedPacket(
    ApplicationInfo? appInfo,
    TcpInfo? tcpInfo, UdpInfo? udpInfo,
    IpInfo? ipInfo,
    EthernetInfo? ethernetInfo, ArpInfo? arpInfo,
    DateTime timestamp, int length)
{
    public ApplicationInfo? AppInfo { get; init; } = appInfo;
    public TcpInfo? TcpInfo { get; init; } = tcpInfo;
    public UdpInfo? UdpInfo { get; init; } = udpInfo;
    public IpInfo? IpInfo { get; init; } = ipInfo;
    public EthernetInfo? EthernetInfo { get; init; } = ethernetInfo;
    public ArpInfo? ArpInfo { get; init; } = arpInfo;
    public DateTime Timestamp { get; init; } = timestamp;
    public int Length { get; init; } = length;

    override public string ToString()
    {
        StringBuilder sb = new();
        sb.AppendLine($"Parsed Packet at {Timestamp}, Length: {Length} bytes");
        if (AppInfo != null) sb.AppendLine($"{AppInfo}");
        if (TcpInfo != null) sb.AppendLine($"TCP: {TcpInfo}");
        if (UdpInfo != null) sb.AppendLine($"UDP: {UdpInfo}");
        if (IpInfo != null) sb.AppendLine($"IP: {IpInfo}");
        if (EthernetInfo != null) sb.AppendLine($"Ethernet: {EthernetInfo}");
        if (ArpInfo != null) sb.AppendLine($"ARP: {ArpInfo}");
        return sb.ToString();
    }
}
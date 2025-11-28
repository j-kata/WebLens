using PacketDotNet;
using WebLens.Core.Constants;
using WebLens.Core.Models;
using WebLens.Core.Models.ProtocolData;

namespace WebLens.Core.Services;

public static class ParsingService
{
    public static ParsedPacket Parse(CapturedPacket capturedPacket)
    {
        var parsed = Packet.ParsePacket(capturedPacket.LinkLayerType, capturedPacket.RawData);

        var ethernetInfo = ExtractEthernetInfo(parsed);
        var arpInfo = ExtractArpInfo(parsed);
        var ipInfo = ExtractIpInfo(parsed);
        var udpInfo = ExtractUdpInfo(parsed);
        var tcpInfo = ExtractTcpInfo(parsed);
        var appInfo = ExtractAppInfo(tcpInfo, udpInfo);

        return new ParsedPacket(
            appInfo: appInfo,
            tcpInfo: tcpInfo,
            udpInfo: udpInfo,
            ipInfo: ipInfo,
            ethernetInfo: ethernetInfo,
            arpInfo: arpInfo,
            timestamp: capturedPacket.Timestamp,
            length: capturedPacket.Length);
    }

    // private static HttpInfo? ExtractHttpInfo(Packet packet)
    // {
    //     var tcp = packet.Extract<TcpPacket>();
    //     if (tcp == null) return null;

    //     var payloadData = tcp.PayloadData;
    //     if (payloadData == null || payloadData.Length == 0) return null;

    //     var payloadString = System.Text.Encoding.ASCII.GetString(payloadData);
    //     if (payloadString.StartsWith("HTTP/") || payloadString.Contains("HTTP/"))
    //     {
    //         // Simple parsing for demonstration; real HTTP parsing would be more complex
    //         var lines = payloadString.Split(new[] { "\r\n", "\n" }, StringSplitOptions.None);
    //         var requestLine = lines[0];
    //         var parts = requestLine.Split(' ');
    //         if (parts.Length >= 3)
    //         {
    //             return new HttpInfo(method: parts[0], url: parts[1], version: parts[2]);
    //         }
    //     }

    //     return null;
    // }

    private static AppInfo? ExtractAppInfo(TcpInfo? tcpInfo, UdpInfo? udpInfo)
    {
        if (tcpInfo == null && udpInfo == null) return null;

        string? protocol = null;
        if (tcpInfo != null)
        {
            PortProtocol.WellKnownPorts.TryGetValue(tcpInfo.DestinationPort, out var destProtocol);
            PortProtocol.WellKnownPorts.TryGetValue(tcpInfo.SourcePort, out var srcProtocol);
            protocol = destProtocol ?? srcProtocol;
        }
        else if (udpInfo != null)
        {
            PortProtocol.WellKnownPorts.TryGetValue(udpInfo.DestinationPort, out var destProtocol);
            PortProtocol.WellKnownPorts.TryGetValue(udpInfo.SourcePort, out var srcProtocol);
            protocol = destProtocol ?? srcProtocol;
        }
        return new AppInfo(protocol: protocol ?? "Unknown", details: null);
    }

    private static UdpInfo? ExtractUdpInfo(Packet packet)
    {
        var udp = packet.Extract<UdpPacket>();
        if (udp == null) return null;

        return new UdpInfo(sourcePort: udp.SourcePort,
                           destinationPort: udp.DestinationPort,
                           length: udp.Length);
    }

    private static TcpInfo? ExtractTcpInfo(Packet packet)
    {
        var tcp = packet.Extract<TcpPacket>();
        if (tcp == null) return null;

        return new TcpInfo(sourcePort: tcp.SourcePort,
                           destinationPort: tcp.DestinationPort,
                           sequenceNumber: tcp.SequenceNumber,
                           acknowledgmentNumber: tcp.AcknowledgmentNumber,
                           windowSize: tcp.WindowSize,
                           flags: GetTcpFlags(tcp));
    }

    private static TcpFlags GetTcpFlags(TcpPacket tcp)
    {
        TcpFlags flags = 0;
        if (tcp.Synchronize) flags |= TcpFlags.SYN;
        if (tcp.Acknowledgment) flags |= TcpFlags.ACK;
        if (tcp.Finished) flags |= TcpFlags.FIN;
        if (tcp.Reset) flags |= TcpFlags.RST;
        if (tcp.Push) flags |= TcpFlags.PSH;
        if (tcp.Urgent) flags |= TcpFlags.URG;
        return flags;
    }

    private static IpInfo? ExtractIpInfo(Packet packet)
    {
        var ip = packet.Extract<IPPacket>();
        if (ip == null) return null;

        return new IpInfo(sourceIp: ip.SourceAddress.ToString(),
                          destinationIp: ip.DestinationAddress.ToString(),
                          version: ip.Version.ToString(),
                          protocol: ip.Protocol.ToString(),
                          ttl: ip.TimeToLive);
    }

    private static EthernetInfo? ExtractEthernetInfo(Packet packet)
    {
        var ethernet = packet.Extract<EthernetPacket>();
        if (ethernet == null) return null;

        return new EthernetInfo(sourceMac: ethernet.SourceHardwareAddress.ToString(),
                                destinationMac: ethernet.DestinationHardwareAddress.ToString(),
                                type: ethernet.Type.ToString());
    }

    private static ArpInfo? ExtractArpInfo(Packet packet)
    {
        var arp = packet.Extract<ArpPacket>();
        if (arp == null) return null;

        return new ArpInfo(
            senderMac: arp.SenderHardwareAddress.ToString(),
            senderIp: arp.SenderProtocolAddress.ToString(),
            targetMac: arp.TargetHardwareAddress.ToString(),
            targetIp: arp.TargetProtocolAddress.ToString(),
            operation: arp.Operation.ToString());
    }
}
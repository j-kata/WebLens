namespace WebLens.Core.Models.ProtocolData;

public class IpInfo(
    string sourceIp, string destinationIp,
    string version, string protocol,
    int ttl)
{
    public string SourceIp { get; init; } = sourceIp;
    public string DestinationIp { get; init; } = destinationIp;
    public string Protocol { get; init; } = protocol;
    public string Version { get; init; } = version;
    public int Ttl { get; init; } = ttl;

    public override string ToString() =>
        $"IP Packet: {SourceIp} -> {DestinationIp}, " +
        $"Version: {Version}, Protocol: {Protocol} " +
        $"TTL: {Ttl}, ";
}
namespace WebLens.Core.Models.ProtocolData;

public class ArpInfo(
    string sourceMac, string sourceIp,
    string destinationMac, string destinationIp,
    string operation)
{
    public string SourceMac { get; init; } = sourceMac;
    public string SourceIp { get; init; } = sourceIp;
    public string DestinationMac { get; init; } = destinationMac;
    public string DestinationIp { get; init; } = destinationIp;
    public string Operation { get; init; } = operation;

    override public string ToString() =>
        $"ARP Packet: {Operation} from {SourceIp} ({SourceMac}) to {DestinationIp} ({DestinationMac})";
}
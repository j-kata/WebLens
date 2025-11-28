namespace WebLens.Core.Models.ProtocolData;

public class UdpInfo(
    ushort sourcePort, ushort destinationPort, int length)
{
    public ushort SourcePort { get; init; } = sourcePort;
    public ushort DestinationPort { get; init; } = destinationPort;
    public int Length { get; init; } = length;

    public override string ToString() =>
        $"UDP Datagram: {SourcePort} -> {DestinationPort}, " +
        $"Length: {Length}";
}
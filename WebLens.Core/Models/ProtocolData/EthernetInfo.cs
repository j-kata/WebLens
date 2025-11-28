namespace WebLens.Core.Models.ProtocolData;

public class EthernetInfo(string sourceMac, string destinationMac, string type)
{
    public string SourceMac { get; init; } = sourceMac;
    public string DestinationMac { get; init; } = destinationMac;
    public string Type { get; init; } = type;

    public override string ToString() =>
        $"Ethernet Frame: {SourceMac} -> {DestinationMac}, Type: {Type}";
}
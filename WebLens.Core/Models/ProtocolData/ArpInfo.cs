namespace WebLens.Core.Models.ProtocolData;

public class ArpInfo(
    string senderMac, string senderIp,
    string targetMac, string targetIp,
    string operation)
{
    public string SenderMac { get; init; } = senderMac;
    public string SenderIp { get; init; } = senderIp;
    public string TargetMac { get; init; } = targetMac;
    public string TargetIp { get; init; } = targetIp;
    public string Operation { get; init; } = operation;

    override public string ToString() =>
        $"ARP Packet: {Operation} from {SenderIp} ({SenderMac}) to {TargetIp} ({TargetMac})";
}
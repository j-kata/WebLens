using WebLens.Core.Constants;

namespace WebLens.Core.Models.ProtocolData;

public class TcpInfo(
    ushort sourcePort, ushort destinationPort,
    uint sequenceNumber, uint acknowledgmentNumber,
    int windowSize, TcpFlags flags)
{
    public ushort SourcePort { get; init; } = sourcePort;
    public ushort DestinationPort { get; init; } = destinationPort;
    public uint SequenceNumber { get; init; } = sequenceNumber;
    public uint AcknowledgmentNumber { get; init; } = acknowledgmentNumber;
    public int WindowSize { get; init; } = windowSize;
    public TcpFlags Flags { get; init; } = flags;

    public override string ToString() =>
        $"TCP Segment: {SourcePort} -> {DestinationPort}, " +
        $"Seq: {SequenceNumber}, Ack: {AcknowledgmentNumber}, " +
        $"Flags: {Flags}, " +
        $"Window Size: {WindowSize}";
}
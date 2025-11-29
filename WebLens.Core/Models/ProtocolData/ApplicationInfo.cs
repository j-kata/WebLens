namespace WebLens.Core.Models.ProtocolData;

public class ApplicationInfo(string protocol, string? details)
{
    public string Protocol { get; init; } = protocol;
    public string? Details { get; init; } = details;

    public override string ToString() =>
        Protocol.ToString() +
        (Details != null ? $", Details: {Details}" : "");
}
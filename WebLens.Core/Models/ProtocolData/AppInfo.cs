namespace WebLens.Core.Models.ProtocolData;

public class AppInfo(string protocol, string? details)
{
    public string Protocol { get; init; } = protocol;
    public string? Details { get; init; } = details;

    public override string ToString() =>
        $"Protocol: {Protocol} " +
        (Details != null ? $", Details: {Details}" : "");
}
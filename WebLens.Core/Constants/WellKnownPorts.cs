using System.Collections.Frozen;

namespace WebLens.Core.Constants;

public static class WellKnownPorts
{
    private static readonly FrozenDictionary<ushort, string> _portToProtocol =
        new Dictionary<ushort, string>
        {
            { 80, Protocols.HTTP },
            { 443, Protocols.HTTPS },
            { 22, Protocols.SSH },
            { 53, Protocols.DNS },
            { 67, Protocols.DHCP },
            { 68, Protocols.DHCP }
        }.ToFrozenDictionary();

    public static string? GetProtocolForPort(ushort port) =>
        _portToProtocol.TryGetValue(port, out var protocol)
        ? protocol
        : null;
}
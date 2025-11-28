using System.Collections.Frozen;

namespace WebLens.Core.Constants;

public static class PortProtocol
{
    public static readonly FrozenDictionary<ushort, string> WellKnownPorts =
        new Dictionary<ushort, string>
        {
            { 80, "HTTP" },
            { 443, "HTTPS" },
            { 22, "SSH" },
            { 53, "DNS" },
            { 67, "DHCP" },
            { 68, "DHCP" }
        }.ToFrozenDictionary();
}
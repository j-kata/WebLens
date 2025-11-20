namespace WebLens.Core.Services.Contracts;

using WebLens.Core.Constants;
using WebLens.Core.Models;

public interface INetworkCaptureService
{
    event EventHandler<PacketData>? OnPacketCaptured;
    void StartCapture(CaptureMode mode, int readTimeoutMilliseconds);
    void StopCapture();
}
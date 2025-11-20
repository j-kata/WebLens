namespace WebLens.Core.Services.Contracts;

using WebLens.Core.Services;

public interface INetworkCaptureService
{
    event EventHandler<PacketData>? OnPacketCaptured;
    void StartCapture();
    void StopCapture();
}
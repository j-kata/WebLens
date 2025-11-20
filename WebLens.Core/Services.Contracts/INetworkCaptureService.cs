namespace WebLens.Core.Services.Contracts;

using WebLens.Core.Models;

public interface INetworkCaptureService
{
    event EventHandler<PacketData>? OnPacketCaptured;
    void StartCapture();
    void StopCapture();
}
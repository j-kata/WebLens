using WebLens.Core.Constants;
using WebLens.Core.Models;

namespace WebLens.Core.Services.Contracts;

public interface ICaptureService
{
    event EventHandler<PacketData>? OnPacketCaptured;
    void StartCapture(CaptureMode mode, int readTimeoutMilliseconds);
    void StopCapture();
}
using SharpPcap;
using WebLens.Core.Services.Contracts;
using WebLens.Core.Models;
using WebLens.Core.Constants;

namespace WebLens.Core.Services;

public class CaptureService(NetworkDevice networkDevice) :
    ICaptureService
{
    private readonly ICaptureDevice device = networkDevice.CaptureDevice;
    private bool isCapturing = false;
    public event EventHandler<CapturedPacket>? OnPacketCaptured;

    public void StartCapture(
        CaptureMode mode = CaptureMode.Promiscuous,
        int readTimeoutMilliseconds = 1000)
    {
        if (isCapturing)
            throw new InvalidOperationException("Capture is already running. Call StopCapture() first.");

        device.OnPacketArrival += OnPacketArrival;
        device.Open(MapToDeviceModes(mode), readTimeoutMilliseconds);
        device.StartCapture();
        isCapturing = true;
    }

    public void StopCapture()
    {
        if (!isCapturing) return;

        device.OnPacketArrival -= OnPacketArrival;
        device.StopCapture();
        device.Close();
        isCapturing = false;
    }

    private void OnPacketArrival(object sender, PacketCapture e) =>
        OnPacketCaptured?.Invoke(this, new CapturedPacket(e));

    private static DeviceModes MapToDeviceModes(CaptureMode mode) =>
        mode switch
        {
            CaptureMode.None => DeviceModes.None,
            CaptureMode.Promiscuous => DeviceModes.Promiscuous,
            CaptureMode.DataTransferUdp => DeviceModes.DataTransferUdp,
            CaptureMode.NoCaptureRemote => DeviceModes.NoCaptureRemote,
            CaptureMode.NoCaptureLocal => DeviceModes.NoCaptureLocal,
            CaptureMode.MaxResponsiveness => DeviceModes.MaxResponsiveness,
            _ => DeviceModes.None
        };
}
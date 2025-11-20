using SharpPcap;
using WebLens.Core.Services;

var devices = CaptureDeviceList.Instance;
var device = devices[0];
var networkCaptureService = new NetworkCaptureService(device);

networkCaptureService.OnPacketCaptured += (sender, packet) =>
    Console.WriteLine(packet);

networkCaptureService.StartCapture();

Console.WriteLine("Capturing packets... Press Enter to stop.");
Console.ReadLine();

networkCaptureService.StopCapture();
Console.WriteLine("Capture stopped.");
using WebLens.Core.Services;

var deviceService = new NetworkDeviceService();
var devices = deviceService.GetNetworkDevices().ToList();
var networkCaptureService = new NetworkCaptureService(devices[0]);

networkCaptureService.OnPacketCaptured += (sender, packet) =>
    Console.WriteLine(packet);

networkCaptureService.StartCapture();

Console.WriteLine("Capturing packets... Press Enter to stop.");
Console.ReadLine();

networkCaptureService.StopCapture();
Console.WriteLine("Capture stopped.");
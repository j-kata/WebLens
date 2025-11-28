using PacketDotNet;
using WebLens.Core.Services;

var deviceService = new DeviceService();
var devices = deviceService.GetNetworkDevices().ToList();
var networkCaptureService = new CaptureService(devices[0]);

networkCaptureService.OnPacketCaptured += (sender, packet) =>
{
    var parsedPacket = ParsingService.Parse(packet);
    Console.WriteLine(parsedPacket);
    Console.WriteLine("----");
};

networkCaptureService.StartCapture();

Console.WriteLine("Capturing packets... Press Enter to stop.");
Console.ReadLine();

networkCaptureService.StopCapture();
Console.WriteLine("Capture stopped.");
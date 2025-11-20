using SharpPcap;
using PacketDotNet;

string ver = Pcap.Version;
Console.WriteLine("SharpPcap Version: " + ver);

var devices = CaptureDeviceList.Instance;
Console.WriteLine("Available devices:");

var i = 0;
foreach (var dev in devices)
{
    Console.WriteLine($"{i++}: {dev.Name}");
}

var device = devices[0];
device.OnPacketArrival += device_OnPacketArrival;
device.Open(DeviceModes.Promiscuous, 1000);
device.StartCapture();
Console.ReadLine();
device.StopCapture();

static void device_OnPacketArrival(object sender, PacketCapture e)
{
    var rawPacket = e.GetPacket();

    var packet = Packet.ParsePacket(rawPacket.LinkLayerType, rawPacket.Data);


    Console.WriteLine("At: {0}:{1}: MAC:{2} -> MAC:{3}",
                      rawPacket.Timeval.Date.ToString(),
                      rawPacket.Timeval.Date.Millisecond,
                      rawPacket.LinkLayerType,
                      packet.ToString());
}
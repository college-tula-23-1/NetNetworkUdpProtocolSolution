using System.Net;
using System.Net.Sockets;
using System.Text;

var udpServer = new UdpClient(5000);

Console.WriteLine("Udp server started...");
var result = await udpServer.ReceiveAsync();

var message = Encoding.UTF8.GetString(result.Buffer);

Console.WriteLine($"Received {result.Buffer.Length} bytes");
Console.WriteLine($"Remote endpoint: {result.RemoteEndPoint}");
Console.WriteLine($"Message: {message}");
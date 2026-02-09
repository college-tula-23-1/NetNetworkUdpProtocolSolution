using System.Net;
using System.Net.Sockets;
using System.Text;

using var udpClient = new UdpClient();

string message = "Hello world";
byte[] buffer = Encoding.UTF8.GetBytes(message);
var remoteEndPoint = new IPEndPoint(IPAddress.Loopback, 5000);
int bytes = await udpClient.SendAsync(buffer, remoteEndPoint);
Console.WriteLine($"Sended {bytes} bytes");
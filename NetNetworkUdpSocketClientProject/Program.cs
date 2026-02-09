using System.Net;
using System.Net.Sockets;
using System.Text;

using var udpClientSocket = new Socket(AddressFamily.InterNetwork, 
                                        SocketType.Dgram,
                                        ProtocolType.Udp);
string message = "Hello world";
byte[] buffer = Encoding.UTF8.GetBytes(message);
var remoteEndPoint = new IPEndPoint(IPAddress.Loopback, 5000);

int bytes = await udpClientSocket.SendToAsync(buffer, remoteEndPoint);
Console.WriteLine($"Sended {bytes} bytes");
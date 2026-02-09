using System.Net;
using System.Net.Sockets;
using System.Text;

using var udpServerSocket = new Socket(AddressFamily.InterNetwork,
                                        SocketType.Dgram,
                                        ProtocolType.Udp);

var localEndPoint = new IPEndPoint(IPAddress.Loopback, 5000);

udpServerSocket.Bind(localEndPoint);
Console.WriteLine("UDP Server started...");

byte[] buffer = new byte[1024];

var remoteEndPoint = new IPEndPoint(IPAddress.Any, 0);

var result = await udpServerSocket.ReceiveFromAsync(buffer, remoteEndPoint);
var message = Encoding.UTF8.GetString(buffer, 0, result.ReceivedBytes);

Console.WriteLine($"Received {result.ReceivedBytes} bytes");
Console.WriteLine($"Remote endpoint: {result.RemoteEndPoint}");
Console.WriteLine($"Message: {message}");
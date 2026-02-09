using System.Net;
using System.Net.Sockets;
using System.Text;

Console.Write("Input name: ");
string name = Console.ReadLine()!;

Console.Write("Input local port: ");
int localPort = Int32.Parse(Console.ReadLine()!);
var localEndPoint = new IPEndPoint(IPAddress.Loopback, localPort);

Console.Write("Input remote port: ");
int remotePort = Int32.Parse(Console.ReadLine()!);
var remoteEndPoint = new IPEndPoint(IPAddress.Loopback, remotePort);

var anyEndPoint = new IPEndPoint(IPAddress.Any, 0);

Task.Run(ReceiveMessageAsync);
await SendMessageAsync();

async Task SendMessageAsync()
{
    using var senderSocket = new Socket(AddressFamily.InterNetwork,
        SocketType.Dgram, ProtocolType.Udp);

    while(true)
    {
        Console.Write("Message: ");
        string message = Console.ReadLine()!;
        message = name + ": " + message;
        byte[] buffer = Encoding.UTF8.GetBytes(message);

        await senderSocket.SendToAsync(buffer, remoteEndPoint);
    }
}

async Task ReceiveMessageAsync()
{
    byte[] buffer = new byte[1024 * 1024];
    using var receiverSocket = new Socket(AddressFamily.InterNetwork,
        SocketType.Dgram, ProtocolType.Udp);

    receiverSocket.Bind(localEndPoint);
    while(true)
    {
        var result = await receiverSocket.ReceiveFromAsync(buffer, remoteEndPoint);
        if (result.ReceivedBytes == 0) continue;

        var message = Encoding.UTF8.GetString(buffer);
        Console.WriteLine(message);
    }
}
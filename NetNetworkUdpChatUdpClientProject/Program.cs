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


Task.Run(ReceiveMessageAsync);
await SendMessageAsync();


async Task SendMessageAsync()
{
    using UdpClient udpClient = new UdpClient();

    while (true)
    {
        Console.Write("Message: ");
        string message = Console.ReadLine()!;
        message = name + ": " + message;
        byte[] buffer = Encoding.UTF8.GetBytes(message);

        await udpClient.SendAsync(buffer, remoteEndPoint);
    }
}

async Task ReceiveMessageAsync()
{
    using UdpClient udpClient = new UdpClient(localEndPoint);

    while (true)
    {
        var result = await udpClient.ReceiveAsync();
        if (result.Buffer.Length == 0) continue;

        var message = Encoding.UTF8.GetString(result.Buffer);
        MessagePrint(message);
    }
}

void MessagePrint(string message)
{
    int row = Console.GetCursorPosition().Top;
    int column = Console.GetCursorPosition().Left;

    Console.MoveBufferArea(0, row, column, 1, 0, row + 1);
    Console.SetCursorPosition(0, row);
    Console.WriteLine(message);
    Console.SetCursorPosition(column, row + 1);
}

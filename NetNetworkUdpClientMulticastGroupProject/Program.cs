using System.Net;
using System.Net.Sockets;
using System.Text;

int port = 5000;
IPAddress multicastAddress = IPAddress.Broadcast; //IPAddress.Parse("235.0.0.1");
IPEndPoint multicastEndPoint = new IPEndPoint(multicastAddress, port);


Console.Write("Input name: ");
string name = Console.ReadLine()!;

Task.Run(ReceiveMessageAsync);
await SendMessageAsync();


async Task SendMessageAsync()
{
    using UdpClient sender = new();
    while(true)
    {
        Console.Write("Message: ");
        string message = Console.ReadLine()!;
        message = name + ": " + message;
        byte[] buffer = Encoding.UTF8.GetBytes(message);

        await sender.SendAsync(buffer, multicastEndPoint);
    }
}

async Task ReceiveMessageAsync()
{
    using UdpClient receiver = new(port);
    receiver.JoinMulticastGroup(multicastAddress);
    receiver.MulticastLoopback = false;
    while(true)
    {
        var result = await receiver.ReceiveAsync();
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
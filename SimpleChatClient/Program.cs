using SimpleChatLib.Types;
using SimpleChatClient.Lib;
using System.Net;
using System.Net.Sockets;
using System.Diagnostics;

Console.Write("Server Address> ");
string servAddrStr = Console.ReadLine() ?? string.Empty;
var servAddSplit = servAddrStr.Split(":");

Console.Write("Username> ");
string username = Console.ReadLine() ?? string.Empty;

IPAddress servAddr = Dns.GetHostAddresses(servAddSplit[0], AddressFamily.InterNetwork).FirstOrDefault() ?? IPAddress.Loopback;

IPEndPoint servEndPoint = new IPEndPoint(servAddr, servAddSplit.Length > 1 ? int.Parse(servAddSplit[1]) : 12346);
Console.WriteLine($"Connecting to server at {servEndPoint}...");

var conn = new Connection();
await conn.Connect(servEndPoint, username);

_ = Task.Run(async () =>
{
    while (true)
    {
        var buffer = new byte[1024];
        int bytesRead = await conn.SockConn.ReceiveAsync(buffer, SocketFlags.None);
        if (bytesRead > 0)
        {
            var msgs = System.Text.Encoding.UTF8.GetString(buffer, 0, bytesRead).Trim().Split('|', StringSplitOptions.RemoveEmptyEntries);
            foreach (var msg in msgs)
            {
                var receivedMsg = Message.ParseMessage($"|{msg}|");
                Debug.WriteLine($"Received message: {receivedMsg.Command} from {receivedMsg.Source}");
                await MessageHandler.HandleIncomingMessage(receivedMsg, conn);
            }
        }
    }
});

while (true)
{
    Console.Write("Message> ");
    string messageText = Console.ReadLine() ?? string.Empty;
    if(string.IsNullOrWhiteSpace(messageText))
    {
        continue;
    };
    if(messageText.Equals("/exit", StringComparison.OrdinalIgnoreCase))
    {
        var disconnectMsg = new Message
        {
            Source = username,
            Command = Commands.Disconnect,
        };
        conn.SockConn.Send(disconnectMsg.ToBytes());
        break;
    }
    var sayMsg = new Message
    {
        Source = username,
        Command = Commands.Say,
        Args = new[] { messageText }
    };
    conn.SockConn.Send(sayMsg.ToBytes());
}


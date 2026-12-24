using System.Net;
using System.Net.Sockets;
using SimpleChatLib.Types;
using SimpleChatServ.Lib;
using SimpleChatServ;

var ipEndPoint = new IPEndPoint(IPAddress.Parse(ServConfig.ServerIp), ServConfig.ServerPort);
using var listener = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
listener.Bind(ipEndPoint);
listener.Listen(100);
Console.WriteLine("Server is listening on port " + ServConfig.ServerPort + "...");
var clientQueue = new ClientQueue();
var aliveCheckTimer = new PeriodicTimer(TimeSpan.FromSeconds(ServConfig.HeartbeatInterval));

_ = Task.Run(async () =>
{
    while (await aliveCheckTimer.WaitForNextTickAsync())
    {
        Console.WriteLine("Performing alive check...");
        await clientQueue.AliveCheck();
    }
});

while (true)
{
    var clientSocket = await listener.AcceptAsync();
    Console.WriteLine("Client connected: " + clientSocket.RemoteEndPoint);
    var client = new Client(clientSocket);
    clientQueue.Enqueue(client);
    _ = Task.Run(async () =>
    {
        while (true)
        {
            try
            {
                var message = await client.ReceiveMessage();
                await MessageHandler.HandleMessage(message, client, clientQueue);
            }
            catch (SocketException)
            {
                Console.WriteLine("Client disconnected: " + client.ClientSocket.RemoteEndPoint);
                await clientQueue.DisconnectClient(client);
                break;
            }
        }
    });
}


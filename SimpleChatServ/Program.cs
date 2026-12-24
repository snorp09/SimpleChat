/* Author: Christopher Waschke
 * Project: SimpleChatServ
 * Description: This file contains the entry point for the SimpleChat Server. It sets up the socket listening, handles incoming client connections, and manages the client queue and message handling.
 */

using System.Net;
using System.Net.Sockets;
using SimpleChatLib.Types;
using SimpleChatServ.Lib;
using SimpleChatServ;

// Establish the server's IP endpoint using the configuration settings, create a socket listener, and start listening for incoming client connections.
var ipEndPoint = new IPEndPoint(IPAddress.Parse(ServConfig.ServerIp), ServConfig.ServerPort);
using var listener = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
listener.Bind(ipEndPoint);
listener.Listen(100);
Console.WriteLine("Server is listening on port " + ServConfig.ServerPort + "...");

// Initialize the client queue and set up a periodic timer for alive checks based on the configured heartbeat interval. The alive check will periodically ping all connected clients to ensure they are still responsive.
var clientQueue = new ClientQueue();
var aliveCheckTimer = new PeriodicTimer(TimeSpan.FromSeconds(ServConfig.HeartbeatInterval));

// Start a background task that performs the alive check at regular intervals. This task will run indefinitely, checking the status of all connected clients and disconnecting any that do not respond to the ping.
_ = Task.Run(async () =>
{
    while (await aliveCheckTimer.WaitForNextTickAsync())
    {
        Console.WriteLine("Performing alive check...");
        await clientQueue.AliveCheck();
    }
});

// Main loop to accept incoming client connections. For each accepted client, a new Client object is created and added to the client queue. A separate task is started for each client to handle incoming messages asynchronously.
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
            // Attempt to receive a message from the client and handle it using the MessageHandler. If a SocketException occurs (indicating the client has disconnected), the client is removed from the queue and the loop breaks.
            try
            {
                var message = await client.ReceiveMessage();
                await MessageHandler.HandleMessage(message, client, clientQueue);
            }
            catch (SocketException)
            {
                // Handle client disconnection
                Console.WriteLine("Client disconnected: " + client.ClientSocket.RemoteEndPoint);
                await clientQueue.DisconnectClient(client);
                break;
            }
        }
    });
}


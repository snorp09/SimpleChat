/* Author: Christopher Waschke
 * Project: SimpleChatClient
 * Description: This file contains the main entry point for the SimpleChatClient application. It handles user input for server address and username, establishes a connection to the server, and manages sending and receiving messages.
 */

using SimpleChatLib.Types;
using SimpleChatClient.Lib;
using System.Net;
using System.Net.Sockets;
using System.Diagnostics;

// Gathers the information needed to make the connection to the server, including the server address and port, as well as the username for the client.
string servAddrStr = Console.ReadLine() ?? string.Empty;
var servAddSplit = servAddrStr.Split(":");
Console.Write("Username> ");
string username = Console.ReadLine() ?? string.Empty;

// Resolves the server address and port, defaulting to port 12346 if not specified. It then creates an IPEndPoint for the connection.
IPAddress servAddr = Dns.GetHostAddresses(servAddSplit[0], AddressFamily.InterNetwork).FirstOrDefault() ?? IPAddress.Loopback;
IPEndPoint servEndPoint = new IPEndPoint(servAddr, servAddSplit.Length > 1 ? int.Parse(servAddSplit[1]) : 12346);
Console.WriteLine($"Connecting to server at {servEndPoint}...");


// Establishes a connection to the server using the provided server endpoint and username. It creates a Connection object and connects to the server.
var conn = new Connection();
await conn.Connect(servEndPoint, username);

// Starts a background task to continuously receive messages from the server.
_ = Task.Run(async () =>
{
    while (true)
    {
        var buffer = new byte[1024];
        int bytesRead = await conn.SockConn.ReceiveAsync(buffer, SocketFlags.None);
        if (bytesRead > 0) // If bytesRead is greater than 0, it means we have received data from the server.
        {
            // Split the received data into individual messages based on the '|' delimiter, and process each message.
            var msgs = System.Text.Encoding.UTF8.GetString(buffer, 0, bytesRead).Trim().Split('|', StringSplitOptions.RemoveEmptyEntries);
            foreach (var msg in msgs)
            {
                var receivedMsg = Message.ParseMessage($"|{msg}|");
                Debug.WriteLine($"Received message: {receivedMsg.Command} from {receivedMsg.Source}");
                // Handle the incoming message using the MessageHandler.
                await MessageHandler.HandleIncomingMessage(receivedMsg, conn);
            }
        }
    }
});

// Main loop to read user input for messages to send to the server. It prompts the user for a message, constructs a Say message, and sends it to the server. If the user types "/exit", it sends a Disconnect message and breaks the loop to exit the application.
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


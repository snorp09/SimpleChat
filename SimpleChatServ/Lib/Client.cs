/* Author: Christopher Waschke
 * Project: SimpleChatServ
 * Description: This file contains the Client class which represents a connected client in the SimpleChat server. It manages the client's socket, user information, and provides methods for sending and receiving messages.
 */

using System.Net;
using System.Net.Sockets;
using SimpleChatLib.Types;

namespace SimpleChatServ.Lib;

/// <summary>
/// Class representing a connection to the server. The Client object contains the socket, the UserId of the connection, and the Name of the client.
/// </summary>
/// <param name="_clientSocket">Connected socket of the client.</param>
public class Client(Socket _clientSocket)
{
    public Socket ClientSocket { get; set; } = _clientSocket; // Connected socket of the client.
    public string UserId { get; set; } = string.Empty; // UserId of the client, set as part of the Join command.
    public string Name { get; set; } = string.Empty; // Name of the client, set as part of the Join command.
    public bool StillAlive { get; set; } = true; // Flag indicating if the client is still alive, used for heartbeat checks.

    /// <summary>
    /// Send a Message to a client. Uses the Client Socket configured during initialization.
    /// </summary>
    /// <param name="message"></param>
    /// <returns></returns>
    public Task SendMessage(Message message)
    {
        var messageBytes = message.ToBytes();
        return ClientSocket.SendAsync(messageBytes);
    }

    /// <summary>
    /// Reads incoming messages from the socket, and parses from raw string into a Message object.
    /// </summary>
    /// <returns></returns>
    /// <exception cref="SocketException"></exception>
    public async Task<Message> ReceiveMessage()
    {
        var buffer = new byte[1024];
        var receivedBytes = await ClientSocket.ReceiveAsync(buffer, SocketFlags.None);
        if (receivedBytes == 0)
        {
            throw new SocketException((int)SocketError.ConnectionReset);

        }
        var rawMsg = System.Text.Encoding.UTF8.GetString(buffer, 0, receivedBytes).Trim();
        return Message.ParseMessage(rawMsg);
    }

    /// <summary>
    /// Shuts down the socket, gracefully.
    /// </summary>
    /// <returns></returns>
    public async Task Disconnect()
    {
        ClientSocket.Shutdown(SocketShutdown.Both);
    }
}

/* Author: Christopher Waschke
 * Project: SimpleChatServ
 * Description: This file contains the ClientQueue class which manages a queue of connected clients in the SimpleChat server. It provides methods for adding, removing, and sending messages to clients, as well as performing alive checks to ensure clients are still responsive.
 */

using System.Collections.Generic;
using SimpleChatLib.Types;
using System.Linq;
using System.Threading.Tasks;

namespace SimpleChatServ.Lib;

/// <summary>
/// Represents a pool of all connected clients to the server. Provides methods for adding, removing clients. And sending messages to all clients within pool.
/// The client queue is also responsable for pruning dead clients, by managing the heartbeat.
/// </summary>
public class ClientQueue
{
    private Queue<Client> _clients = new(); // Queue of all connected clients.

    /// <summary>
    /// Add a new client to the queue.
    /// </summary>
    /// <param name="client"></param>
    public void Enqueue(Client client)
    {
        _clients.Enqueue(client);
    }

    /// <summary>
    /// Removes a client from the queue, without disconnecting the socket.
    /// </summary>
    /// <returns></returns>
    public Client Dequeue()
    {
        return _clients.Dequeue();
    }

    /// <summary>
    /// Count of all collected clients.
    /// </summary>
    public int Count => _clients.Count;

    public Task SendMessageToAll(Message message)
    {
        var tasks = _clients.Select(client => client.SendMessage(message));
        return Task.WhenAll(tasks);
    }

    /// <summary>
    /// Performs the Heart Beat check, to determine if clients are still alive.f
    /// </summary>
    /// <returns></returns>
    public async Task AliveCheck()
    {
        int disconnectedCount = 0; // Initialize the client disconnection counter to zero. This will keep track of how many clients are disconnected during the alive check.    

        // Set the StillAlive flag of all clients to false before sending the ping message. This ensures that only clients that respond to the ping will have their StillAlive flag set to true.
        foreach (var client in _clients)
        {
            client.StillAlive = false;
        }
        var tasks = _clients.Select(client => client.SendMessage(new Message
        {
            Source = "Server",
            Command = Commands.Ping,
        }));
        await Task.WhenAll(tasks);

        //This is kind of a hacky sleep trick, giving clients some time to respond to the ping before checking their StillAlive status.
        await Task.Delay(ServConfig.HeartbeatInterval * 1000); // Wait for 30 seconds before checking StillAlive flags.

        // If a client has not responded to the ping (StillAlive is false), disconnect the client and increment the disconnected count.
        foreach (var client in _clients)
        {
            if (!client.StillAlive)
            {
                await DisconnectClient(client);
                disconnectedCount++;
            }
        }
        Console.WriteLine($"Disconnected clients: {disconnectedCount}");
    }

    /// <summary>
    /// Disconnect a client from the client queue.
    /// </summary>
    /// <param name="client"></param>
    /// <returns></returns>
    public async Task DisconnectClient(Client client)
    {
        // Remove the client from the queue and keep only the clients that are still alive.
        _clients = new Queue<Client>(_clients.Where(c => c != client && c.StillAlive));
        foreach (var c in _clients)
        {
            await c.SendMessage(new Message
            {
                Source = client.UserId,
                Command = Commands.Disconnect,
            });
        }
        await client.Disconnect();
    }
}
/* Author: Christoper Waschke.
 * Project: SimpleChatServ
 * Description: This file contains the MessageHandler class which is responsible for handling incoming messages from clients. It processes different commands such as Join, Say, Ping, and Disconnect, and performs the appropriate actions based on the command received.
 */

namespace SimpleChatServ.Lib;
using SimpleChatLib.Types;

/// <summary>
/// Static Class for holding the logic that should be performed by the server upon receiving of a message from a client.
/// </summary>
public static class MessageHandler
{
    /// <summary>
    /// Dispatches an incoming client message to the appropriate command handler.
    /// </summary>
    /// <remarks>Messages with commands not listed in the handler are ignored.</remarks>
    /// <param name="message">The message to process.</param>
    /// <param name="client">The client that sent the message.</param>
    /// <param name="clientQueue">The queue used to manage connected clients.</param>
    /// <returns>A task that represents the asynchronous operation.</returns>
    public static async Task HandleMessage(Message message, Client client, ClientQueue clientQueue)
    {
        Console.WriteLine($"Received message from {client.UserId}: Command={message.Command}, Args=[{string.Join(", ", message.Args)}]");
        switch (message.Command)
        {
            case Commands.Ok:
                await HandleOk(client);
                break;
            case Commands.Join:
                await HandleJoin(message, client, clientQueue);
                break;
            case Commands.Disconnect:
                await HandleDisconnect(client, clientQueue);
                break;
            case Commands.Ping:
                await HandlePing(client);
                break;
            case Commands.Say:
                await HandleSay(message, client, clientQueue);
                break;
        }
    }

    /// <summary>
    /// Task to handle the Join of a client. Sends a confirmation message back to the client, and broadcasts the join message to all other clients in the queue.
    /// </summary>
    /// <param name="message">The message to process.</param>
    /// <param name="client">The client that sent the message.</param>
    /// <param name="clientQueue">The queue used to manage connected clients.</param>
    /// <returns>A task that represents the asynchronous operation.</returns>
    public static async Task HandleJoin(Message message, Client client, ClientQueue clientQueue)
    {
        // Send a confirmation message back to the client that their join request has been received.
        var okMessage = new Message
        {
            Source = "Server",
            Command = Commands.Received,
        };
        await client.SendMessage(okMessage);

        // Set the UserId and Name of the client based on the message received. If the source of the message is "NewUser", we assign the UserId, and sets the name from the first argument of the message.
        // Otherwise, the UserId is set to the source of the message, and the name is set from the first argument of the message.
        if (message.Source == "NewUser")
        {
            client.UserId = message.Args[0]; // To keep things simple, we are using the first argument of the Join message as the UserId for new users. In a real-world application, you would likely have a more robust user management system.
            client.Name = message.Args[0];
        }
        else
        {
            client.UserId = message.Source; // In our simple implementation, we are trusting the client to provide their UserId. In a real-world application, you would likely have a more secure way of assigning and verifying UserIds.
            client.Name = message.Args[0];
        }

        // Broadcast the join message to all other clients in the queue, notifying them that a new client has joined the chat.
        Message joinMessage = new Message
        {
            Source = client.UserId,
            Command = Commands.Join,
            Args = new string[] { client.Name }
        };
        await clientQueue.SendMessageToAll(joinMessage);
    }

    /// <summary>
    /// Handles a client ping message. Sets the client's StillAlive flag to true and sends a Pong message back to the client.
    /// </summary>
    /// <param name="client">The client that sent the ping message.</param>
    /// <returns>A task that represents the asynchronous operation.</returns>
    public static async Task HandlePing(Client client)
    {
        client.StillAlive = true;
        var pongMessage = new Message
        {
            Source = "Server",
            Command = Commands.Ok,
        };
        await client.SendMessage(pongMessage);
    }

    /// <summary>
    /// Handles the Say command from a client. Sends a confirmation message back to the client and broadcasts the message to all other clients in the queue.
    /// </summary>
    /// <param name="message">The message to process.</param>
    /// <param name="client">The client that sent the message.</param>
    /// <param name="clientQueue">The queue used to manage connected clients.</param>
    /// <returns>A task that represents the asynchronous operation.</returns>
    public static async Task HandleSay(Message message, Client client, ClientQueue clientQueue)
    {
        // Handle Say command
        var receivedMessage = new Message
        {
            Source = "Server",
            Command = Commands.Received,
        };
        await client.SendMessage(receivedMessage);
        await clientQueue.SendMessageToAll(message);
    }
    
    /// <summary>
    /// Handles a client disconnect message. Removes the client from the client queue.
    /// </summary>
    /// <param name="client">The client that sent the disconnect message.</param>
    /// <param name="clientQueue">The queue used to manage connected clients.</param>
    /// <returns>A task that represents the asynchronous operation.</returns>
    public static Task HandleDisconnect(Client client, ClientQueue clientQueue)
    {
        return clientQueue.DisconnectClient(client);
    }

    /// <summary>
    /// Handles an OK message from a client. Sets the client's StillAlive flag to true and sends an OK message back to the client. This is the reponse to a heartbeat ping from the server.
    /// </summary>
    /// <param name="client">The client that sent the OK message.</param>
    /// <returns>A task that represents the asynchronous operation.</returns>
    public static Task HandleOk(Client client)
    {
        client.StillAlive = true;
        var response = new Message
        {
            Source = "Server",
            Command = Commands.Ok
        };
        client.SendMessage(response);
        return Task.CompletedTask;
    }
}

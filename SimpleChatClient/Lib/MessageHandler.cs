using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;
using SimpleChatLib.Types;

namespace SimpleChatClient.Lib
{
    internal static class MessageHandler
    {
        public static async Task HandleIncomingMessage(Message message, Connection connection)
        {
            switch (message.Command)
            {
                case Commands.Ok:
                    await HandleOk();
                    break;
                case Commands.Join:
                    await HandleJoin(message);
                    break;
                case Commands.Disconnect:
                    await HandleDisconnect(message);
                    break;
                case Commands.Ping:
                    await HandlePing(message, connection);
                    break;
                case Commands.Say:
                    await HandleIncomingSay(message, connection);
                    break;
            }
        }

        public static async Task HandleOk()
        {
            // Handle Ok command
            Debug.WriteLine("Server acknowledged the message.");
        }

        public static async Task HandleJoin(Message message)
        {
            // Handle Join command
            Debug.WriteLine($"User {message.Source} joined the chat.");
        }

        public static async Task HandleDisconnect(Message message)
        {
            // Handle Disconnect command
            Debug.WriteLine($"User {message.Source} disconnected from the chat.");
        }

        public static async Task HandlePing(Message message, Connection connection)
        {
            // Handle Ping command
            Debug.WriteLine($"Received ping from {message.Source}. Sending pong...");
            var pongMessage = new Message
            {
                Source = connection.User.UserId,
                Command = Commands.Ok,
            };
            await connection.SockConn.SendAsync(pongMessage.ToBytes());
        }

        public static async Task HandleIncomingSay(Message message, Connection conn)
        {
            // Handle Say command
            if(message.Source == conn.User.UserId)
            {
                return; // Ignore messages sent by the client itself
            }
            Console.WriteLine($"\r\x1b[2k[{message.Source}] {string.Join(" ", message.Args)}");
            Console.Write("Message> "); // Lazy, just reprint the prompt after displaying the incoming message.
        }

    }
}

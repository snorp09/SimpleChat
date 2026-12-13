using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;
using SimpleChatLib.Types;

namespace SimpleChatClient.Lib
{
    internal static class MessageHandler
    {
        public static void HandleIncomingMessage(Message message, Connection connection)
        {
            switch (message.Command)
            {
                case Commands.Ok:
                    HandleOk();
                    break;
                case Commands.Join:
                    HandleJoin(message);
                    break;
                case Commands.Disconnect:
                    HandleDisconnect(message);
                    break;
                case Commands.Ping:
                    HandlePing(message, connection);
                    break;
                case Commands.Say:
                    HandleIncomingSay(message);
                    break;
            }
        }

        public static void HandleOk()
        {
            // Handle Ok command
            Debug.WriteLine("Server acknowledged the message.");
        }

        public static void HandleJoin(Message message)
        {
            // Handle Join command
            Debug.WriteLine($"User {message.Source} joined the chat.");
        }

        public static void HandleDisconnect(Message message)
        {
            // Handle Disconnect command
            Debug.WriteLine($"User {message.Source} disconnected from the chat.");
        }

        public static void HandlePing(Message message, Connection connection)
        {
            // Handle Ping command
            Debug.WriteLine($"Received ping from {message.Source}. Sending pong...");
            var pongMessage = new Message
            {
                Source = connection.User.UserId,
                Command = Commands.Ok,
            };
            connection.SockConn.Send(pongMessage.ToBytes());
        }

        public static void HandleIncomingSay(Message message)
        {
            // Handle Say command
            Debug.WriteLine($"[{message.Source}] {string.Join(" ", message.Args)}");
        }

    }
}

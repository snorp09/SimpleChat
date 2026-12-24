
using System.Diagnostics;
using System.Net;
using System.Net.Sockets;
using SimpleChatLib;
using SimpleChatLib.Types;

namespace SimpleChatClient.Lib
{
    /// <summary>
    /// Respresents a connection to the server. Contains the socket connection and the user information.
    /// </summary>
    internal class Connection
    {
        public User User { get; set; } = new User();
        public Socket SockConn { get; set; } = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);

        /// <summary>
        /// Connects to the server using the specified endpoint and username.
        /// </summary>
        /// <param name="endPoint">The server endpoint to connect to.</param>
        /// <param name="username">The username to use for the connection.</param>
        public async Task Connect(IPEndPoint endPoint, string username)
        {
            User.Name = username;
            await SockConn.ConnectAsync(endPoint);
            bool joined = false; // Flag to indicate if the client has successfully joined the server.
            bool heartbeatReceived = false; // Flag to indicate if a heartbeat message was received during the join process.
            while (!joined)
            {
                var joinMsg = new Message
                {
                    Source = "NewUser",
                    Command = Commands.Join,
                    Args = [User.Name]
                };
                SockConn.Send(joinMsg.ToBytes());

                // Waits for a response from the server. If the server responds with a Join message, it sets the UserId and marks the client as joined. If a Ping message is received, it sets the heartbeatReceived flag to true.
                var msgBuff = new byte[1024];
                int bytesRead = await SockConn.ReceiveAsync(msgBuff, SocketFlags.None);
                if (bytesRead > 0)
                {
                    var receivedMsg = Message.ParseMessage(System.Text.Encoding.UTF8.GetString(msgBuff, 0, bytesRead).Trim());
                    if (receivedMsg.Command == Commands.Join)
                    {
                        User.UserId = receivedMsg.Args[0];
                        Console.WriteLine($"Connected to server. Assigned ID: {User.UserId}");
                        joined = true;
                    }
                    else
                    {
                        if(receivedMsg.Command == Commands.Ping)
                        {
                            heartbeatReceived = true;
                            Debug.WriteLine("Received heartbeat from server. Deferring till after join is complete.");
                        }
                    }
                }
            }

            // If a heartbeat message was received during the join process, it sends an Ok response back to the server to acknowledge the heartbeat.
            if (heartbeatReceived)
            {
                Debug.WriteLine("Sending heartbeat response to server.");
                var heartbeatResponse = new Message
                {
                    Source = User.UserId,
                    Command = Commands.Ok,
                    Args = []
                };
                await SockConn.SendAsync(heartbeatResponse.ToBytes());
            }
        }
    }
}

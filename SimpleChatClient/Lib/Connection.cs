
using System.Diagnostics;
using System.Net;
using System.Net.Sockets;
using SimpleChatLib;
using SimpleChatLib.Types;

namespace SimpleChatClient.Lib
{
    internal class Connection
    {
        public User User { get; set; } = new User();
        public Socket SockConn { get; set; } = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);

        public async Task Connect(IPEndPoint endPoint, string username)
        {
            User.Name = username;
            await SockConn.ConnectAsync(endPoint);
            bool joined = false;
            bool heartbeatReceived = false;
            while (!joined)
            {
                var joinMsg = new Message
                {
                    Source = "NewUser",
                    Command = Commands.Join,
                    Args = [User.Name]
                };
                SockConn.Send(joinMsg.ToBytes());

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

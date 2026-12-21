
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
                    }
                    else
                    {
                        Console.WriteLine("Unexpected response from server.");
                    }
                }
            }
        }
    }
}

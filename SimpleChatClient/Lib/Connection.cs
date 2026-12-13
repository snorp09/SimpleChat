using System;
using System.Collections.Generic;
using System.Net.Sockets;
using System.Text;

namespace SimpleChatClient.Lib
{
    internal class Connection
    {
        public User User { get; set; } = new User();
        public Socket SockConn { get; set; } = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
    }
}

using System;
using System.Collections.Generic;
using System.Text;
using SimpleChatLib;
using SimpleChatLib.Types;

namespace SimpleChatClient.Lib
{
    internal class MessageQueue
    {
        private Queue<Message> _messages = new Queue<Message>();

        public void Enqueue(Message message)
        {
            _messages.Enqueue(message);
        }

        public Message Dequeue()
        {
            return _messages.Dequeue();
        }

        public int Count => _messages.Count;
    }
}

using System;
using System.Collections.Generic;
using System.Text;

namespace SimpleChatClient.Lib
{
    /// <summary>
    /// A class representing a user on the server.
    /// </summary>
    internal class User
    {
        /// <summary>
        /// The unique identifier for the user.
        /// </summary>
        public string UserId { get; set; } = string.Empty;
        /// <summary>
        /// The display name of the user.
        /// </summary>
        public string Name { get; set; } = string.Empty;
    }
}

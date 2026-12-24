/* Author: Christopher Waschke
 * Project: SimpleChatLib
 * Description: This file contains the Commands class which defines the command strings used in the SimpleChat protocol. These commands are used to identify the type of message being sent or received between clients and the server.
 */

namespace SimpleChatLib.Types;

/// <summary>
/// A static class containing the names of the commands found within the Simple Chat Protocol, as string constants.
/// </summary>
public static class Commands
{
    public const string Received = "Received";
    public const string Ok = "Ok";
    public const string Err = "Err";
    public const string Join = "Join";
    public const string Ping = "Ping";
    public const string Disconnect = "Disconnect";
    public const string Say = "Say";
}

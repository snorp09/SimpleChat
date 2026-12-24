/* Author: Christopher Waschke
 * Project: SimpleChatLib
 * Description: This file contains the Message class which represents a message in the SimpleChat protocol. It provides methods for parsing messages from strings and converting messages to byte arrays for transmission over sockets.
 */

namespace SimpleChatLib.Types;

/* Barrowing from IRC, a command is a plain text message sent over a socket. It is deliminated by ||
A command is structred as the following:
    | [SOURCE] [COMMAND] [ARGUMENTS] |
A Client message to send a message would look like this:
 | Username message All parameters are concated into a message. |
*/

/// <summary>
/// Represents a Message following the Simple Chat Protocol.
/// </summary>
public class Message
{
    public string Source { get; set; } = String.Empty; // The source of the message, typically the UserId of the client sending the message.
    public string Command { get; set; } = String.Empty; // The command of the message, indicating the action to be performed. This can be one of the predefined commands in the Commands class.
    public string[] Args = []; // The arguments of the message, providing additional information required for the command. This can be an array of strings, allowing for multiple arguments to be passed with a single message.

    /// <summary>
    /// Converts a string, if in the proper format, to a Message. If the string is not in the proper format, returns a Message with Command and Source set to "Err".
    /// </summary>
    /// <remarks>
    /// A valid message string must start and end with a pipe character (|), and contain a source, command, and optional arguments separated by spaces. The source and command must be alphanumeric, while the arguments can contain any characters except for the pipe character.
    /// </remarks>
    /// <param name="rawMsg">The raw message string to parse.</param>
    /// <returns>A Message object representing the parsed message.</returns>
    public static Message ParseMessage(string rawMsg)
    {
        Message msg = new();
        var match = System.Text.RegularExpressions.Regex.Match(rawMsg, @"^\|\s*(?<name>[a-zA-Z0-9]+)\s+(?<command>[a-zA-Z0-9]+)(?:\s+(?<args>[^|]+?))?\s*\|$");
        if (!match.Success)
        {
            msg.Source = "Err";
            msg.Command = "Err";
        }
        msg.Source = match.Groups["name"].Value;
        msg.Command = match.Groups["command"].Value;
        msg.Args = match.Groups["args"].Value.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        return msg;
    }

    /// <summary>
    /// Returns a string representation of a command.
    /// </summary>
    /// <returns></returns>
    public override string ToString()
    {
        return $"Command: {Command}\nSource: {Source}\nArgs: {string.Join(" ", Args)}";
    }

    /// <summary>
    /// Converts the Message object into bytes in a UTF8 Format, for sending over a socket.
    /// </summary>
    /// <returns>Byte Array of the Message in Simple Chat Message format.</returns>
    public byte[] ToBytes()
    {
        var rawMsg = $"|{Source} {Command}{(Args.Length > 0 ? " " + string.Join(" ", Args) : "")}|";
        return System.Text.Encoding.UTF8.GetBytes(rawMsg);
    }

}
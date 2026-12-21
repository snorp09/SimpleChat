namespace SimpleChatLib.Types;

/* Barrowing from IRC, a command is a plain text message sent over a socket. It is deliminated by ||
A command is structred as the following:
    | [SOURCE] [COMMAND] [ARGUMENTS] |
A Client message to send a message would look like this:
 | Username message All parameters are concated into a message. |
*/
public class Message
{
    public string Source { get; set; } = String.Empty;
    public string Command { get; set; } = String.Empty;
    public string[] Args = [];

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

    public override string ToString()
    {
        return $"Command: {Command}\nSource: {Source}\nArgs: {string.Join(" ", Args)}";
    }

    public byte[] ToBytes()
    {
        var rawMsg = $"|{Source} {Command}{(Args.Length > 0 ? " " + string.Join(" ", Args) : "")}|";
        return System.Text.Encoding.UTF8.GetBytes(rawMsg);
    }

}
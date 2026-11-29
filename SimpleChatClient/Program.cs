using System.Net;

Console.Write("Server Address> ");
string servAddrStr = Console.ReadLine() ?? string.Empty;
var servAddSplit = servAddrStr.Split(":");

IPAddress servAddr = Dns.GetHostAddresses(servAddSplit[0]).FirstOrDefault() ?? IPAddress.Loopback;

IPEndPoint servEndPoint = new IPEndPoint(servAddr, servAddSplit.Length > 1 ? int.Parse(servAddSplit[1]) : 12346);
Console.WriteLine($"Connecting to server at {servEndPoint}...");
using Microsoft.Extensions.Configuration;

namespace SimpleChatServ;

public static class ServConfig
{
    public static string ServerIp { get; set; } = "127.0.0.1";
    public static int ServerPort { get; set; } = 12346;
    public static int HeartbeatInterval { get; set; } = 30;

    static ServConfig()
    {
        try
        {
            var config = new ConfigurationBuilder()
                .AddJsonFile("appsettings.json", optional: true, reloadOnChange: true)
                .Build();
            ServerIp = config["ServerIp"] ?? ServerIp;
            ServerPort = int.TryParse(config["ServerPort"], out var port) ? port : ServerPort;
            HeartbeatInterval = int.TryParse(config["HeartbeatInterval"], out var interval) ? interval : HeartbeatInterval;
        } catch(System.IO.InvalidDataException)
        {
            Console.WriteLine("Unable to read configuration, exitting.");
            Console.ReadKey();
            Environment.Exit(1);
        }
    }
}
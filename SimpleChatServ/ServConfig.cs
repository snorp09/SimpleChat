/* Author: Christopher Waschke
 * Project: SimpleChatServ
 * Description: This file contains the configuration settings for the SimpleChat server. The settings can be loaded from an appsettings.json file or set to default values.
 */

using Microsoft.Extensions.Configuration;

namespace SimpleChatServ;

/// <summary>
/// Configuration class for the SimpleChat server.
/// Will load settings from appsettings.json if available, otherwise will use default values.
/// Exits the program if no config file is found.
/// </summary>
public static class ServConfig
{
    /// <summary>
    /// IP address for the server to listen on. Default is localhost.
    /// </summary>
    public static string ServerIp { get; set; } = "127.0.0.1"; 

    /// <summary>
    /// Port number for the server to listen on. Default is 12346.
    /// </summary>
    public static int ServerPort { get; set; } = 12346; 

    /// <summary>
    /// Interval in seconds for the server to check if clients are still alive. Default is 30 seconds.
    /// </summary>
    public static int HeartbeatInterval { get; set; } = 30; 

    /// <summary>
    /// Static constructor to load configuration from appsettings.json
    /// </summary>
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
            // If configuration is invalid, log the error and exit the application.
            Console.WriteLine("Unable to read configuration, exitting.");
            Console.ReadKey();
            Environment.Exit(1);
        }
    }
}
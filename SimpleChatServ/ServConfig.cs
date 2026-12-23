public static class ServConfig
{
    public static string ServerIp { get; set; } = "127.0.0.1";
    public static int ServerPort { get; set; } = 12346;

    public static int HeartbeatInterval { get; set; } = 30;
}
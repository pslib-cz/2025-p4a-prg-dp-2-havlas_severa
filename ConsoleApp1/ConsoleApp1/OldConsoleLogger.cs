namespace ConsoleApp1.Loggers;

/// <summary>
/// Pùvodní implementace loggeru používaná v aplikaci
/// </summary>
public class OldConsoleLogger : ILogger
{
    public void Log(string message)
    {
        Console.WriteLine($"[LOG] {message}");
    }
}

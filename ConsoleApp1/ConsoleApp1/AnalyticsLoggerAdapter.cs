namespace ConsoleApp1.Adapters;

using ConsoleApp1.ThirdParty;

/// <summary>
/// Adapter, který "pøizpùsobí" rozhraní AnalyticsLibrary našemu ILogger rozhraní
/// Tento adapter umožòuje používat novou knihovnu bez zmìny existujícího kódu
/// </summary>
public class AnalyticsLoggerAdapter : ILogger
{
    private readonly AnalyticsLibrary _analyticsLibrary;
    private readonly int _defaultSeverity;

    public AnalyticsLoggerAdapter(AnalyticsLibrary analyticsLibrary, int defaultSeverity = 1)
    {
        _analyticsLibrary = analyticsLibrary ?? throw new ArgumentNullException(nameof(analyticsLibrary));
        _defaultSeverity = defaultSeverity;
    }

    /// <summary>
    /// Implementace ILogger.Log - adaptuje volání na TrackEvent
    /// </summary>
    public void Log(string message)
    {
        // Zde probíhá adaptace:
        // - message se použije jako eventName
        // - mùžeme pøidat logiku pro detekci severity z textu zprávy
        int severity = DetermineSeverity(message);
        
        _analyticsLibrary.TrackEvent(message, severity);
    }

    /// <summary>
    /// Pomocná metoda pro urèení závažnosti na základì obsahu zprávy
    /// </summary>
    private int DetermineSeverity(string message)
    {
        if (string.IsNullOrEmpty(message))
            return _defaultSeverity;

        string lowerMessage = message.ToLower();
        
        if (lowerMessage.Contains("error") || lowerMessage.Contains("chyba"))
            return 3; // Vysoká závažnost
        else if (lowerMessage.Contains("warning") || lowerMessage.Contains("varování"))
            return 2; // Støední závažnost
        else
            return 1; // Nízká závažnost (info)
    }
}

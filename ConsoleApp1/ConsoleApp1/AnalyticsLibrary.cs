namespace ConsoleApp1.ThirdParty;

/// <summary>
/// Simulace externí analytické knihovny (.dll) od tøetí strany
/// Tuto tøídu NEMÙŽEME mìnit - je to hotová knihovna
/// </summary>
public class AnalyticsLibrary
{
    public void TrackEvent(string eventName, int severity)
    {
        Console.WriteLine($"[ANALYTICS] Event: {eventName}, Severity: {severity}, Time: {DateTime.Now:HH:mm:ss}");
        // Zde by byla logika pro odesílání dat do cloudové analytiky, vytváøení statistik, atd.
    }
}

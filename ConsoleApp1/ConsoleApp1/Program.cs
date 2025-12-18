using ConsoleApp1;
using ConsoleApp1.Adapters;
using ConsoleApp1.Loggers;
using ConsoleApp1.ThirdParty;

Console.WriteLine("=== DEMONSTRACE ADAPTER PATTERN PRO LOGOVÁNÍ ===\n");

// Simulace existujícího kódu v aplikaci
SimulateApplicationCode();

void SimulateApplicationCode()
{
    // === PŮVODNÍ ŘEŠENÍ ===
    Console.WriteLine("1. PŮVODNÍ ŘEŠENÍ (starý logger):");
    ILogger oldLogger = new OldConsoleLogger();
    PerformBusinessLogic(oldLogger);
    
    Console.WriteLine("\n" + new string('-', 50) + "\n");
    
    // === NOVÉ ŘEŠENÍ S ADAPTER PATTERN ===
    Console.WriteLine("2. NOVÉ ŘEŠENÍ (adapter pro analytickou knihovnu):");
    
    // Vytvoříme instanci nové analytické knihovny
    var analyticsLibrary = new AnalyticsLibrary();
    
    // Zabalíme ji do adapteru, který implementuje ILogger
    ILogger modernLogger = new AnalyticsLoggerAdapter(analyticsLibrary);
    
    // Stejný kód jako předtím - ŽÁDNÁ ZMĚNA V BUSINESS LOGICE!
    PerformBusinessLogic(modernLogger);
    

}


void PerformBusinessLogic(ILogger logger)
{
    logger.Log("Aplikace spuštěna");
    
    // Simulace nějaké business logiky
    logger.Log("Zpracovávám objednávku #12345");
    
    try
    {
        // Simulace nějaké operace
        ProcessOrder();
        logger.Log("Objednávka úspěšně zpracována");
    }
    catch (Exception ex)
    {
        logger.Log($"ERROR: Chyba při zpracování - {ex.Message}");
    }
    
    logger.Log("WARNING: Nízká zásoba produktu XYZ");
}

void ProcessOrder()
{
    // Simulace zpracování objednávky
    Thread.Sleep(100);
}

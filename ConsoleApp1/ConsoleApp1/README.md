# Adapter Pattern pro Integraci Analytické Knihovny

## ?? Problém
Firma má aplikaci s rozhraním `ILogger` používaným na stovkách míst. Potøebujeme integrovat novou analytickou knihovnu (.dll) od tøetí strany, kterou nemùžeme mìnit, a která má jiné API.

## ? Øešení: Adapter Pattern

### Struktura øešení

```
ILogger (interface)                    AnalyticsLibrary (tøetí strana)
??? Log(string message)                ??? TrackEvent(string, int)
?                                      ?
??? OldConsoleLogger                   ??? (nemùžeme mìnit!)
?   ??? implementuje ILogger                    ?
?                                              /
??? AnalyticsLoggerAdapter                   /
    ??? implementuje ILogger                /
    ??? ADAPTUJE volání ??????????????????
```

### Komponenty

1. **ILogger** - Pùvodní rozhraní používané v celé aplikaci
   ```csharp
   public interface ILogger
   {
       void Log(string message);
   }
   ```

2. **AnalyticsLibrary** - Externí knihovna od tøetí strany (nemùžeme mìnit)
   ```csharp
   public class AnalyticsLibrary
   {
       public void TrackEvent(string eventName, int severity)
   }
   ```

3. **AnalyticsLoggerAdapter** - ? KLÍÈOVÁ TØÍDA
   - Implementuje `ILogger`
   - Uvnitø drží instanci `AnalyticsLibrary`
   - Adaptuje volání `Log(message)` na `TrackEvent(eventName, severity)`

## ?? Výhody øešení

1. ? **Žádné zmìny v existujícím kódu** - Stovky míst zùstávají beze zmìny
2. ? **Závislost na abstrakci** - Používáme rozhraní, ne konkrétní implementace
3. ? **Flexibilita** - Snadné pøepínání mezi rùznými loggery
4. ? **Open/Closed Principle** - Otevøeno pro rozšíøení, zavøeno pro modifikaci
5. ? **Single Responsibility** - Každá tøída má jednu odpovìdnost

## ?? Jak to funguje

### Pøed (bez adapteru):
```csharp
// Problém: Museli bychom mìnit kód na stovkách míst!
// analyticsLibrary.TrackEvent("nìjaká zpráva", 1);
```

### Po (s adapterem):
```csharp
// Vytvoøíme adapter
var analyticsLibrary = new AnalyticsLibrary();
ILogger logger = new AnalyticsLoggerAdapter(analyticsLibrary);

// Používáme stejnì jako døív - BEZ ZMÌN!
logger.Log("nìjaká zpráva");

// Adapter internì zavolá: analyticsLibrary.TrackEvent("nìjaká zpráva", 1);
```

## ?? Pokroèilé funkce adapteru

Adapter mùže navíc pøidávat inteligentní logiku:
- **Automatická detekce závažnosti** z textu zprávy (ERROR, WARNING, INFO)
- **Obohacení dat** pøed odesláním do analytiky
- **Cachování** nebo **batching** pro optimalizaci

## ?? UML Diagram

```
???????????????
?  <<interface>>  ?
?    ILogger      ?
???????????????????
? + Log(string)   ?
???????????????????
         ?
         ? implements
    ????????????????????????????
    ?                           ?
????????????????????  ????????????????????????????
? OldConsoleLogger ?  ? AnalyticsLoggerAdapter   ?
????????????????????  ????????????????????????????
? + Log()          ?  ? - _analyticsLibrary      ????
????????????????????  ? + Log()                  ?  ?
                      ????????????????????????????  ?
                                                     ? používá
                                        ?????????????????????????
                                        ?  AnalyticsLibrary     ?
                                        ?   (tøetí strana)      ?
                                        ?????????????????????????
                                        ? + TrackEvent(str,int) ?
                                        ?????????????????????????
```

## ?? Použití v praxi

### Dependency Injection (doporuèeno)
```csharp
// Startup.cs nebo Program.cs
services.AddSingleton<AnalyticsLibrary>();
services.AddSingleton<ILogger, AnalyticsLoggerAdapter>();

// Kdekoli v aplikaci
public class OrderService
{
    private readonly ILogger _logger;
    
    public OrderService(ILogger logger)
    {
        _logger = logger; // Automaticky dostane adapter!
    }
    
    public void ProcessOrder()
    {
        _logger.Log("Zpracovávám objednávku"); // Funguje!
    }
}
```

## ?? Design Pattern: Adapter (Wrapper)

**Úèel**: Umožnit spolupráci nekompatibilních rozhraní

**Kdy použít**:
- Chcete používat existující tøídu, ale její rozhraní neodpovídá vašim potøebám
- Máte knihovnu tøetí strany, kterou nemùžete mìnit
- Chcete vytvoøit znovupoužitelnou tøídu spolupracující s nepøedvídatelnými tøídami

**Varianty**:
- **Object Adapter** (použito zde) - používá kompozici
- **Class Adapter** - používá vícenásobnou dìdiènost (C# nepodporuje)

## ?? Závìr

Adapter pattern je elegantní øešení pro integraci nekompatibilních rozhraní. 
V tomto pøípadì umožòuje:
- Zachovat existující kód beze zmìn
- Integrovat novou analytickou knihovnu
- Udržet èistou architekturu aplikace
- Flexibilnì mìnit implementace v budoucnu

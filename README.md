# ShopItems

Ett litet exempel i C# för kursen GIK299 Objektorienterad programmering. Klassen `ShopItems` håller varor och priser i två privata arrayer och kan visa de varor som kostar mer än ett belopp som användaren skriver in.

Exemplet visar:

- inkapsling: arrayerna är privata och nås bara via klassens metoder
- metoder som namnges efter vad de gör (`PrintAll`, `CountItemsAbove`, `PrintItemsAbove`)
- skillnaden mellan en metod som returnerar ett värde och en som skriver ut
- filtrering med en `for`-loop och `if`
- `decimal` för pengar och inmatning med `decimal.TryParse`, med en ny chans vid fel

## Filer

- `ShopDemo/ShopItems.cs` – klassen med varorna och metoderna
- `ShopDemo/Program.cs` – `Main` och hjälpmetoden `ReadAmount`

## Köra

Öppna `ShopDemo/ShopDemo.csproj` i Visual Studio eller Rider, eller kör från terminalen:

```
cd ShopDemo
dotnet run
```

Skriv beloppet med decimalkomma, till exempel `27,50`, om datorn har svenska inställningar.

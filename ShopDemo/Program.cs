// ============================================================================
// GIK299 – Exempel: ShopItems
// Startpunkt. Skapar ett ShopItems-objekt, läser in ett belopp och visar
// varorna som kostar mer än beloppet. Felaktig inmatning ger en ny chans.
// ============================================================================

namespace ShopDemo;

internal class Program
{
    static void Main(string[] args)
    {
        string[] names = { "Kaffe", "Kanelbulle", "Smörgås", "Te", "Lunchlåda", "Vatten" };
        decimal[] prices = { 32m, 28.50m, 65m, 25m, 95m, 18m };
        ShopItems shop = new ShopItems(names, prices);

        Console.WriteLine("Sortimentet:");
        shop.PrintAll();
        Console.WriteLine();

        decimal limit = ReadAmount("Visa varor som kostar mer än (kr): ");
        shop.PrintItemsAbove(limit);
    }

    // Frågar tills användaren skriver ett tal som är 0 eller större
    static decimal ReadAmount(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string? input = Console.ReadLine();

            if (!decimal.TryParse(input, out decimal amount))
            {
                Console.WriteLine("Skriv ett belopp, till exempel 30 eller 27,50.");
            }
            else if (amount < 0)
            {
                Console.WriteLine("Beloppet kan inte vara negativt.");
            }
            else
            {
                return amount;
            }
        }
    }
}

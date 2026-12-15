// ============================================================================
// GIK299 – Exempel: ShopItems
// En klass som håller varor och priser i två privata arrayer och kan visa
// alla varor eller bara de som kostar mer än ett visst belopp.
// ============================================================================

namespace ShopDemo;

public class ShopItems
{
    // names[i] kostar prices[i]
    private string[] names;
    private decimal[] prices;

    public ShopItems(string[] names, decimal[] prices)
    {
        this.names = names;
        this.prices = prices;
    }

    public void PrintAll()
    {
        for (int i = 0; i < names.Length; i++)
        {
            PrintItem(i);
        }
    }

    public int CountItemsAbove(decimal limit)
    {
        int count = 0;
        for (int i = 0; i < prices.Length; i++)
        {
            if (prices[i] > limit)
            {
                count++;
            }
        }

        return count;
    }

    public void PrintItemsAbove(decimal limit)
    {
        int count = CountItemsAbove(limit);
        if (count == 0)
        {
            Console.WriteLine($"Ingen vara kostar mer än {limit:F2} kr.");
            return;
        }

        Console.WriteLine($"{count} varor kostar mer än {limit:F2} kr:");
        for (int i = 0; i < prices.Length; i++)
        {
            if (prices[i] > limit)
            {
                PrintItem(i);
            }
        }
    }

    private void PrintItem(int index)
    {
        Console.WriteLine($"  {names[index],-12}{prices[index],8:F2} kr");
    }
}

namespace day22;

public static class Program
{
    public const int SecretsPerDay = 2000;
    private const long PruneModulo = 16777216; // 2^24

    public static void Main()
    {
        var lines = File.ReadAllLines("input.txt").Where(l => l.Trim().Length > 0).ToList();

        var part1 = SumOfSecrets1(lines);
        Console.WriteLine(part1);

        var part2 = MostBananas2(lines);
        Console.WriteLine(part2);
    }

    /// <summary>The most bananas any single sequence of four price changes can earn across all buyers.</summary>
    public static int MostBananas2(List<string> lines) => BestSequence(lines).Bananas;

    /// <summary>
    /// Finds the sequence of four price changes that earns the most bananas in total, and that total.
    /// </summary>
    /// <remarks>
    /// Rather than trying all 19^4 possible sequences against every buyer, this goes through each
    /// buyer's prices once. Every window of four changes is a sequence the monkey could be told;
    /// the first time a buyer shows a given sequence, that buyer's price at that moment is added to
    /// the sequence's running total (later repeats for the same buyer are ignored, since the monkey
    /// sells only once per buyer). The best sequence is the one with the highest total at the end.
    /// Each change is -9..9, so a sequence is stored as a number in base 19.
    /// </remarks>
    public static (int Bananas, int[] Changes) BestSequence(List<string> lines)
    {
        const int combinations = 19 * 19 * 19 * 19;
        var totals = new int[combinations];
        var lastBuyer = new int[combinations]; // which buyer last counted this sequence (1-based)

        var buyer = 0;
        foreach (var line in lines)
        {
            buyer++;
            var prices = Prices(long.Parse(line.Trim()), SecretsPerDay);

            var key = 0;
            for (var i = 1; i < prices.Length; i++)
            {
                var change = prices[i] - prices[i - 1];
                key = (key * 19 + change + 9) % combinations; // keep only the last four changes
                if (i < 4) continue;

                if (lastBuyer[key] == buyer) continue;
                lastBuyer[key] = buyer;
                totals[key] += prices[i];
            }
        }

        var bestKey = 0;
        for (var k = 1; k < combinations; k++)
            if (totals[k] > totals[bestKey]) bestKey = k;

        return (totals[bestKey], DecodeChanges(bestKey));
    }

    /// <summary>The initial price plus the next <paramref name="count"/> prices: the ones digit of each secret.</summary>
    public static int[] Prices(long secret, int count)
    {
        var prices = new int[count + 1];
        prices[0] = (int)(secret % 10);
        for (var i = 1; i <= count; i++)
        {
            secret = Next(secret);
            prices[i] = (int)(secret % 10);
        }
        return prices;
    }

    /// <summary>
    /// The price at which the monkey sells to this buyer when told <paramref name="changes"/>,
    /// or null if the sequence never shows up in the first <paramref name="count"/> changes.
    /// </summary>
    public static int? SellingPrice(long secret, int[] changes, int count)
    {
        var prices = Prices(secret, count);
        for (var i = 4; i < prices.Length; i++)
        {
            if (Enumerable.Range(0, 4).All(j => prices[i - 3 + j] - prices[i - 4 + j] == changes[j]))
                return prices[i];
        }
        return null;
    }

    private static int[] DecodeChanges(int key)
    {
        var changes = new int[4];
        for (var j = 3; j >= 0; j--)
        {
            changes[j] = key % 19 - 9;
            key /= 19;
        }
        return changes;
    }

    /// <summary>Sum over all buyers of their 2000th new secret number.</summary>
    public static long SumOfSecrets1(List<string> lines) =>
        lines.Select(l => long.Parse(l.Trim())).Sum(secret => Evolve(secret, SecretsPerDay));

    /// <summary>Applies <see cref="Next"/> <paramref name="times"/> times.</summary>
    public static long Evolve(long secret, int times)
    {
        for (var i = 0; i < times; i++)
            secret = Next(secret);
        return secret;
    }

    /// <summary>
    /// The next secret number: multiply by 64, divide by 32, multiply by 2048, each time
    /// mixing (XOR) the result into the secret and pruning (mod 2^24).
    /// </summary>
    public static long Next(long secret)
    {
        secret = Prune(Mix(secret, secret * 64));
        secret = Prune(Mix(secret, secret / 32));
        secret = Prune(Mix(secret, secret * 2048));
        return secret;
    }

    public static long Mix(long secret, long value) => secret ^ value;

    public static long Prune(long secret) => secret % PruneModulo;
}

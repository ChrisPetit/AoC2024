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

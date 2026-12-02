using System.Text.RegularExpressions;

namespace day13;

public static partial class Program
{
    private const long CostA = 3;
    private const long CostB = 1;

    public readonly record struct Machine(long Ax, long Ay, long Bx, long By, long PrizeX, long PrizeY);

    public static void Main()
    {
        var lines = File.ReadAllLines("input.txt").ToList();

        var part1 = ClawContraption1(lines);
        Console.WriteLine(part1);

        var part2 = ClawContraption2(lines);
        Console.WriteLine(part2);
    }

    public const long PrizeOffset = 10_000_000_000_000;

    /// <summary>
    /// Same as part 1, but every prize is <see cref="PrizeOffset"/> further away on both axes
    /// and there's no 100-press limit. Returns the total tokens for all machines that can be won.
    /// </summary>
    public static long ClawContraption2(List<string> lines)
    {
        return ParseMachines(lines)
            .Select(WithCorrectedPrize)
            .Select(m => CheapestWin(m))
            .Where(cost => cost.HasValue)
            .Sum(cost => cost!.Value);
    }

    public static Machine WithCorrectedPrize(Machine m) =>
        m with { PrizeX = m.PrizeX + PrizeOffset, PrizeY = m.PrizeY + PrizeOffset };

    /// <summary>
    /// For every machine, finds the cheapest number of A presses (3 tokens) and B presses
    /// (1 token) that puts the claw exactly on the prize, using at most 100 presses per
    /// button. Machines that can't be won are skipped. Returns the total tokens spent.
    /// </summary>
    public static long ClawContraption1(List<string> lines)
    {
        return ParseMachines(lines)
            .Select(m => CheapestWin(m, maxPresses: 100))
            .Where(cost => cost.HasValue)
            .Sum(cost => cost!.Value);
    }

    /// <summary>
    /// Solves a*A + b*B = Prize for whole numbers a, b >= 0 and returns the cheapest cost,
    /// or null if the prize can't be reached.
    /// </summary>
    /// <remarks>
    /// When A and B point in different directions there is exactly one (a, b) that works, found
    /// with Cramer's rule; it only counts if it comes out as whole, non-negative numbers. If A and
    /// B point the same way (determinant 0), the system has none or many solutions, so it tries
    /// every a and keeps the cheapest.
    /// </remarks>
    public static long? CheapestWin(Machine m, long? maxPresses = null)
    {
        var det = m.Ax * m.By - m.Ay * m.Bx;
        if (det != 0)
        {
            var aNum = m.PrizeX * m.By - m.PrizeY * m.Bx;
            var bNum = m.Ax * m.PrizeY - m.Ay * m.PrizeX;
            if (aNum % det != 0 || bNum % det != 0) return null;

            var a = aNum / det;
            var b = bNum / det;
            if (a < 0 || b < 0) return null;
            if (maxPresses.HasValue && (a > maxPresses || b > maxPresses)) return null;

            return a * CostA + b * CostB;
        }

        // A and B move along the same line: try every number of A presses.
        var limit = maxPresses ?? (m.Ax != 0 ? m.PrizeX / m.Ax : m.PrizeY / Math.Max(1, m.Ay));
        long? best = null;
        for (long a = 0; a <= limit; a++)
        {
            var restX = m.PrizeX - a * m.Ax;
            var restY = m.PrizeY - a * m.Ay;
            if (restX < 0 || restY < 0) break;

            long b;
            if (m.Bx != 0)
            {
                if (restX % m.Bx != 0) continue;
                b = restX / m.Bx;
            }
            else if (m.By != 0)
            {
                if (restY % m.By != 0) continue;
                b = restY / m.By;
            }
            else
            {
                if (restX != 0 || restY != 0) continue;
                b = 0;
            }

            if (b * m.Bx != restX || b * m.By != restY) continue;
            if (maxPresses.HasValue && b > maxPresses) continue;

            var cost = a * CostA + b * CostB;
            if (best is null || cost < best) best = cost;
        }

        return best;
    }

    public static List<Machine> ParseMachines(List<string> lines)
    {
        var numbers = lines
            .SelectMany(line => NumberRegex().Matches(line))
            .Select(match => long.Parse(match.Value))
            .ToList();

        if (numbers.Count % 6 != 0)
            throw new FormatException("Each machine needs exactly 6 numbers (A, B and Prize X/Y).");

        return numbers
            .Chunk(6)
            .Select(n => new Machine(n[0], n[1], n[2], n[3], n[4], n[5]))
            .ToList();
    }

    [GeneratedRegex(@"\d+")]
    private static partial Regex NumberRegex();
}

namespace day19;

public static class Program
{
    public static void Main()
    {
        var lines = File.ReadAllLines("input.txt").ToList();

        var part1 = PossibleDesigns1(lines);
        Console.WriteLine(part1);

        var part2 = TotalArrangements2(lines);
        Console.WriteLine(part2);
    }

    /// <summary>Adds up the number of different ways each design can be made.</summary>
    public static long TotalArrangements2(List<string> lines)
    {
        var (patterns, designs) = Parse(lines);
        return designs.Sum(design => CountWays(design, patterns));
    }

    /// <summary>Counts the designs that can be made from the available towel patterns.</summary>
    public static int PossibleDesigns1(List<string> lines)
    {
        var (patterns, designs) = Parse(lines);
        return designs.Count(design => CountWays(design, patterns) > 0);
    }

    /// <summary>
    /// Counts the different ways to build <paramref name="design"/> by laying towels end to end.
    /// </summary>
    /// <remarks>
    /// ways[i] is the number of ways to build the first i stripes. Starting from ways[0] = 1
    /// (the empty start), every pattern that matches the design at position i adds ways[i]
    /// to ways[i + pattern length]. The answer is ways[design length].
    /// </remarks>
    public static long CountWays(string design, IReadOnlyList<string> patterns)
    {
        var ways = new long[design.Length + 1];
        ways[0] = 1;

        for (var i = 0; i < design.Length; i++)
        {
            if (ways[i] == 0) continue;

            foreach (var pattern in patterns)
            {
                if (string.CompareOrdinal(design, i, pattern, 0, pattern.Length) == 0
                    && i + pattern.Length <= design.Length)
                {
                    ways[i + pattern.Length] += ways[i];
                }
            }
        }

        return ways[design.Length];
    }

    public static (List<string> Patterns, List<string> Designs) Parse(List<string> lines)
    {
        var nonEmpty = lines.Where(l => l.Trim().Length > 0).ToList();
        if (nonEmpty.Count == 0)
            throw new FormatException("The input is empty.");

        var patterns = nonEmpty[0]
            .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .ToList();
        var designs = nonEmpty.Skip(1).Select(l => l.Trim()).ToList();

        return (patterns, designs);
    }
}

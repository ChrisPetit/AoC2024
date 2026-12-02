namespace day11;

public static class Program
{
    public static void Main()
    {
        var stones = File.ReadAllText("input.txt");

        var part1 = CountStones(stones, 25);
        Console.WriteLine(part1);

        var part2 = CountStones(stones, 75);
        Console.WriteLine(part2);
    }

    /// <summary>
    /// Applies the blink rules to every stone at once, <paramref name="blinks"/> times:
    /// 0 becomes 1; a number with an even number of digits splits into its left and right
    /// halves; anything else is multiplied by 2024. Returns the number of stones at the end.
    /// </summary>
    /// <remarks>
    /// The order of the stones never affects how any single stone evolves, so only how
    /// many stones carry each number is tracked. That keeps the work small even when the
    /// stone count grows exponentially.
    /// </remarks>
    public static long CountStones(string stones, int blinks)
    {
        var counts = new Dictionary<long, long>();
        foreach (var token in stones.Split(' ', '\t', '\r', '\n').Where(t => t.Length > 0))
            Add(counts, long.Parse(token), 1);

        for (var blink = 0; blink < blinks; blink++)
        {
            var next = new Dictionary<long, long>();
            foreach (var (stone, count) in counts)
            {
                if (stone == 0)
                {
                    Add(next, 1, count);
                    continue;
                }

                var digits = stone.ToString();
                if (digits.Length % 2 == 0)
                {
                    var half = digits.Length / 2;
                    Add(next, long.Parse(digits[..half]), count);
                    Add(next, long.Parse(digits[half..]), count);
                }
                else
                {
                    Add(next, stone * 2024, count);
                }
            }

            counts = next;
        }

        return counts.Values.Sum();
    }

    private static void Add(Dictionary<long, long> counts, long stone, long count)
    {
        counts[stone] = counts.GetValueOrDefault(stone) + count;
    }
}

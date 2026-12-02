namespace day25;

public static class Program
{
    public static void Main()
    {
        var lines = File.ReadAllLines("input.txt").ToList();

        var part1 = FittingPairs1(lines);
        Console.WriteLine(part1);
    }

    /// <summary>Counts the lock/key pairs whose heights don't overlap in any column.</summary>
    public static int FittingPairs1(List<string> lines)
    {
        var (locks, keys, space) = Parse(lines);
        return locks.Sum(lockHeights => keys.Count(key => Fits(lockHeights, key, space)));
    }

    /// <summary>A key fits a lock when, in every column, lock height + key height stays within the available space.</summary>
    public static bool Fits(int[] lockHeights, int[] keyHeights, int space) =>
        lockHeights.Zip(keyHeights).All(pair => pair.First + pair.Second <= space);

    /// <summary>
    /// Splits the input into schematics (separated by blank lines). A schematic with a filled top row
    /// is a lock, one with a filled bottom row is a key. Each column's height is its number of '#'
    /// minus the full top or bottom row, and the space available in a column is the rows in between.
    /// </summary>
    public static (List<int[]> Locks, List<int[]> Keys, int Space) Parse(List<string> lines)
    {
        var locks = new List<int[]>();
        var keys = new List<int[]>();
        int? space = null;

        foreach (var schematic in SplitOnBlankLines(lines))
        {
            var rows = schematic.Count;
            var columns = schematic[0].Length;
            var heights = Enumerable.Range(0, columns)
                .Select(c => schematic.Count(row => row[c] == '#') - 1)
                .ToArray();

            var thisSpace = rows - 2;
            if (space is not null && space != thisSpace)
                throw new FormatException("All schematics must have the same number of rows.");
            space = thisSpace;

            if (schematic[0].All(ch => ch == '#') && schematic[^1].All(ch => ch == '.'))
                locks.Add(heights);
            else if (schematic[0].All(ch => ch == '.') && schematic[^1].All(ch => ch == '#'))
                keys.Add(heights);
            else
                throw new FormatException("A schematic must have a full top row (lock) or a full bottom row (key).");
        }

        return (locks, keys, space ?? 0);
    }

    private static IEnumerable<List<string>> SplitOnBlankLines(List<string> lines)
    {
        var current = new List<string>();
        foreach (var raw in lines)
        {
            var line = raw.Trim();
            if (line.Length == 0)
            {
                if (current.Count > 0) yield return current;
                current = [];
            }
            else
            {
                current.Add(line);
            }
        }

        if (current.Count > 0) yield return current;
    }
}

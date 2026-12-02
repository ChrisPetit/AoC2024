namespace day12;

public static class Program
{
    private static readonly (int Dx, int Dy)[] Directions = [(0, -1), (1, 0), (0, 1), (-1, 0)];

    public static void Main()
    {
        var lines = File.ReadAllLines("input.txt").Where(l => l.Length > 0).ToList();

        var part1 = FencePrice1(lines);
        Console.WriteLine(part1);

        var part2 = FencePrice2(lines);
        Console.WriteLine(part2);
    }

    /// <summary>
    /// Bulk discount: the price is area * number of sides, where a side is one straight
    /// stretch of fence of any length. Returns the sum over all regions.
    /// </summary>
    /// <remarks>
    /// A closed fence has as many sides as it has corners, so this counts corners. For each
    /// plot and each pair of neighbouring directions (e.g. up and right):
    /// - outer corner: neither neighbour is in the region;
    /// - inner corner: both neighbours are in the region but the diagonal between them is not.
    /// That also gets regions like the A one right, where two B regions touch diagonally:
    /// the fences there meet at a point but are counted as separate corners.
    /// </remarks>
    public static long FencePrice2(List<string> lines)
    {
        long total = 0;
        foreach (var region in FindRegions(lines))
        {
            var corners = 0;
            foreach (var (x, y) in region)
            {
                var plant = lines[y][x];
                for (var d = 0; d < Directions.Length; d++)
                {
                    var (ax, ay) = Directions[d];
                    var (bx, by) = Directions[(d + 1) % Directions.Length];

                    var a = IsSamePlant(lines, x + ax, y + ay, plant);
                    var b = IsSamePlant(lines, x + bx, y + by, plant);
                    var diagonal = IsSamePlant(lines, x + ax + bx, y + ay + by, plant);

                    if (!a && !b) corners++;
                    else if (a && b && !diagonal) corners++;
                }
            }

            total += (long)region.Count * corners;
        }

        return total;
    }

    /// <summary>
    /// Splits the map into regions (touching plots, horizontally or vertically, with the same
    /// plant) and returns the sum of area * perimeter over all regions. A plot side counts
    /// towards the perimeter when the neighbour across it is outside the map or a different plant.
    /// </summary>
    public static long FencePrice1(List<string> lines)
    {
        long total = 0;
        foreach (var region in FindRegions(lines))
        {
            var perimeter = 0;
            foreach (var (x, y) in region)
            foreach (var (dx, dy) in Directions)
                if (!IsSamePlant(lines, x + dx, y + dy, lines[y][x]))
                    perimeter++;

            total += (long)region.Count * perimeter;
        }

        return total;
    }

    private static List<List<(int X, int Y)>> FindRegions(List<string> lines)
    {
        var rows = lines.Count;
        var cols = lines[0].Length;
        var seen = new bool[rows, cols];
        var regions = new List<List<(int X, int Y)>>();

        for (var y = 0; y < rows; y++)
        {
            for (var x = 0; x < cols; x++)
            {
                if (seen[y, x]) continue;

                var plant = lines[y][x];
                var region = new List<(int X, int Y)>();
                var stack = new Stack<(int X, int Y)>();
                stack.Push((x, y));
                seen[y, x] = true;

                while (stack.Count > 0)
                {
                    var (cx, cy) = stack.Pop();
                    region.Add((cx, cy));
                    foreach (var (dx, dy) in Directions)
                    {
                        var nx = cx + dx;
                        var ny = cy + dy;
                        if (!IsSamePlant(lines, nx, ny, plant) || seen[ny, nx]) continue;
                        seen[ny, nx] = true;
                        stack.Push((nx, ny));
                    }
                }

                regions.Add(region);
            }
        }

        return regions;
    }

    private static bool IsSamePlant(List<string> lines, int x, int y, char plant) =>
        y >= 0 && y < lines.Count && x >= 0 && x < lines[y].Length && lines[y][x] == plant;
}

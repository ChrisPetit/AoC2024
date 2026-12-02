namespace day23;

public static class Program
{
    public static void Main()
    {
        var lines = File.ReadAllLines("input.txt").Where(l => l.Trim().Length > 0).ToList();

        var part1 = TrianglesWithT1(lines);
        Console.WriteLine(part1);
    }

    /// <summary>Counts the sets of three fully connected computers where at least one name starts with t.</summary>
    public static int TrianglesWithT1(List<string> lines) =>
        Triangles(Parse(lines)).Count(t => t.Any(name => name.StartsWith('t')));

    /// <summary>
    /// Every set of three computers that are all connected to each other, each listed once with its
    /// names in alphabetical order.
    /// </summary>
    /// <remarks>
    /// For each connection a-b with a &lt; b, any computer c &gt; b connected to both completes a
    /// set. Requiring a &lt; b &lt; c means every set is found exactly once.
    /// </remarks>
    public static List<string[]> Triangles(Dictionary<string, HashSet<string>> network)
    {
        var triangles = new List<string[]>();
        foreach (var (a, neighboursOfA) in network)
        {
            foreach (var b in neighboursOfA.Where(b => string.CompareOrdinal(a, b) < 0))
            {
                foreach (var c in network[b].Where(c => string.CompareOrdinal(b, c) < 0 && neighboursOfA.Contains(c)))
                    triangles.Add([a, b, c]);
            }
        }

        return triangles;
    }

    /// <summary>Builds the network: each computer mapped to the computers it's connected to.</summary>
    public static Dictionary<string, HashSet<string>> Parse(List<string> lines)
    {
        var network = new Dictionary<string, HashSet<string>>();
        foreach (var line in lines)
        {
            var parts = line.Trim().Split('-');
            if (parts.Length != 2)
                throw new FormatException($"Expected 'aa-bb' but got '{line}'.");

            Connect(parts[0], parts[1]);
            Connect(parts[1], parts[0]);
        }

        return network;

        void Connect(string from, string to)
        {
            if (!network.TryGetValue(from, out var neighbours))
                network[from] = neighbours = [];
            neighbours.Add(to);
        }
    }
}

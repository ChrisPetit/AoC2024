namespace day23;

public static class Program
{
    public static void Main()
    {
        var lines = File.ReadAllLines("input.txt").Where(l => l.Trim().Length > 0).ToList();

        var part1 = TrianglesWithT1(lines);
        Console.WriteLine(part1);

        var part2 = LanPartyPassword2(lines);
        Console.WriteLine(part2);
    }

    /// <summary>
    /// The names in the largest set of computers that are all connected to each other,
    /// sorted alphabetically and joined with commas.
    /// </summary>
    public static string LanPartyPassword2(List<string> lines) =>
        string.Join(",", LargestClique(Parse(lines)).Order(StringComparer.Ordinal));

    /// <summary>
    /// Finds the largest set of computers that are all connected to each other.
    /// </summary>
    /// <remarks>
    /// Uses the Bron–Kerbosch algorithm with pivoting. It grows a set of mutually connected
    /// computers (current) one computer at a time, choosing only from the computers connected to
    /// everything already in it (candidates), and skips computers already tried (excluded) so
    /// each maximal set is reported once. The pivot skips candidates that are neighbours of a
    /// well-connected computer, since any set they'd form is also reached through that computer.
    /// </remarks>
    public static HashSet<string> LargestClique(Dictionary<string, HashSet<string>> network)
    {
        var best = new HashSet<string>();
        Search([], network.Keys.ToHashSet(), []);
        return best;

        void Search(HashSet<string> current, HashSet<string> candidates, HashSet<string> excluded)
        {
            if (candidates.Count == 0 && excluded.Count == 0)
            {
                if (current.Count > best.Count) best = [.. current];
                return;
            }

            // Can't beat the best even if every remaining candidate joined.
            if (current.Count + candidates.Count <= best.Count) return;

            var pivot = candidates.Concat(excluded).MaxBy(v => network[v].Count(candidates.Contains))!;

            foreach (var v in candidates.Where(v => !network[pivot].Contains(v)).ToList())
            {
                var neighbours = network[v];
                Search([.. current, v],
                    candidates.Where(neighbours.Contains).ToHashSet(),
                    excluded.Where(neighbours.Contains).ToHashSet());

                candidates.Remove(v);
                excluded.Add(v);
            }
        }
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

namespace day24;

public static class Program
{
    public readonly record struct Gate(string Left, string Operation, string Right, string Output);

    public static void Main()
    {
        var lines = File.ReadAllLines("input.txt").ToList();

        var part1 = OutputNumber1(lines);
        Console.WriteLine(part1);

        var part2 = SwappedWires2(lines);
        Console.WriteLine(part2);
    }

    /// <summary>
    /// The eight wires involved in the four output swaps, sorted and joined with commas.
    /// </summary>
    public static string SwappedWires2(List<string> lines)
    {
        var (initial, gates) = Parse(lines);
        var bits = initial.Keys.Count(w => w[0] == 'x');
        var swaps = FixAdder(gates, bits, pairCount: 4);
        return string.Join(",", swaps.SelectMany(s => new[] { s.A, s.B }).Order(StringComparer.Ordinal));
    }

    /// <summary>
    /// Finds which output swaps turn the gates back into a working adder of x and y.
    /// </summary>
    /// <remarks>
    /// Step 1 picks out the suspicious wires using the shape every gate has in a ripple-carry adder
    /// (see <see cref="SuspiciousWires"/>). Step 2 doesn't take that on trust: it tries every way of
    /// pairing those wires into swaps, applies each one and checks that the circuit really adds
    /// (<see cref="IsAdder"/>). Only a pairing that passes is returned.
    /// </remarks>
    public static List<(string A, string B)> FixAdder(List<Gate> gates, int bits, int pairCount)
    {
        var suspects = SuspiciousWires(gates);
        if (suspects.Count != pairCount * 2)
            throw new InvalidOperationException(
                $"Expected {pairCount * 2} suspicious wires but found {suspects.Count}: {string.Join(",", suspects)}.");

        foreach (var pairing in Pairings(suspects))
        {
            if (IsAdder(ApplySwaps(gates, pairing), bits))
                return pairing;
        }

        throw new InvalidOperationException("No pairing of the suspicious wires produces a working adder.");
    }

    /// <summary>
    /// Wires whose gate doesn't fit the pattern of a ripple-carry adder. For bit i (i &gt; 0):
    ///   x_i XOR y_i -> s_i,   s_i XOR carry_in -> z_i,
    ///   x_i AND y_i -> a_i,   s_i AND carry_in -> b_i,   a_i OR b_i -> carry_out,
    /// and the last carry is the highest z wire. Bit 0 is a half adder (x00 XOR y00 -> z00, x00 AND y00 -> carry).
    /// </summary>
    public static List<string> SuspiciousWires(List<Gate> gates)
    {
        var lastZ = gates.Select(g => g.Output).Where(w => w[0] == 'z').Max(StringComparer.Ordinal)!;

        bool IsInput(string wire) => wire[0] is 'x' or 'y';
        bool IsFirstBit(Gate g) => g.Left[1..] == "00" && IsInput(g.Left) && IsInput(g.Right);
        bool FeedsInto(string wire, string operation) =>
            gates.Any(g => g.Operation == operation && (g.Left == wire || g.Right == wire));

        var suspects = new HashSet<string>();
        foreach (var g in gates)
        {
            var fromInputs = IsInput(g.Left) && IsInput(g.Right);

            // Every sum bit comes from an XOR; only the final carry comes from an OR.
            if (g.Output[0] == 'z' && g.Operation != "XOR" && g.Output != lastZ)
                suspects.Add(g.Output);

            // An XOR that doesn't read x/y is the second half-adder: it must produce a z.
            if (g.Operation == "XOR" && !fromInputs && g.Output[0] != 'z')
                suspects.Add(g.Output);

            // x_i XOR y_i (i > 0) is a partial sum: it must feed the next XOR, not be a z itself.
            if (g.Operation == "XOR" && fromInputs && !IsFirstBit(g) && !FeedsInto(g.Output, "XOR"))
                suspects.Add(g.Output);

            // Every AND (except bit 0's, which is the first carry) must feed the carry OR.
            if (g.Operation == "AND" && !IsFirstBit(g) && !FeedsInto(g.Output, "OR"))
                suspects.Add(g.Output);
        }

        return suspects.Order(StringComparer.Ordinal).ToList();
    }

    /// <summary>Returns a copy of the gates with the output wires of each pair swapped.</summary>
    public static List<Gate> ApplySwaps(List<Gate> gates, IEnumerable<(string A, string B)> swaps)
    {
        var rename = new Dictionary<string, string>();
        foreach (var (a, b) in swaps)
        {
            rename[a] = b;
            rename[b] = a;
        }

        return gates.Select(g => rename.TryGetValue(g.Output, out var o) ? g with { Output = o } : g).ToList();
    }

    /// <summary>
    /// Checks that the gates compute z = x + y for <paramref name="bits"/>-bit x and y, using edge
    /// cases (each single bit, carries rippling through every position, all ones) and random
    /// numbers. A swap can create a loop; such circuits are rejected.
    /// </summary>
    public static bool IsAdder(List<Gate> gates, int bits, int randomTests = 200)
    {
        var max = (1L << bits) - 1;
        var cases = new List<(long X, long Y)> { (0, 0), (max, max), (max, 1), (1, max) };
        for (var i = 0; i < bits; i++)
        {
            cases.Add((1L << i, 0));
            cases.Add((0, 1L << i));
            cases.Add((1L << i, 1L << i));       // carry out of bit i
            cases.Add(((1L << i) - 1, 1));        // carry rippling up to bit i
        }

        var random = new Random(2024);
        for (var i = 0; i < randomTests; i++)
            cases.Add((random.NextInt64(max + 1), random.NextInt64(max + 1)));

        foreach (var (x, y) in cases)
        {
            var result = TryAdd(gates, bits, x, y);
            if (result != x + y) return false;
        }

        return true;
    }

    // Runs the circuit on x and y; returns null if the circuit has a loop or a wire can't be computed.
    private static long? TryAdd(List<Gate> gates, int bits, long x, long y)
    {
        var values = new Dictionary<string, int>();
        for (var i = 0; i < bits; i++)
        {
            values[$"x{i:D2}"] = (int)((x >> i) & 1);
            values[$"y{i:D2}"] = (int)((y >> i) & 1);
        }

        var producedBy = gates.ToDictionary(g => g.Output);
        var inProgress = new HashSet<string>();

        int? Value(string wire)
        {
            if (values.TryGetValue(wire, out var known)) return known;
            if (!producedBy.TryGetValue(wire, out var gate) || !inProgress.Add(wire)) return null; // missing or a loop

            var left = Value(gate.Left);
            var right = Value(gate.Right);
            inProgress.Remove(wire);
            if (left is null || right is null) return null;

            var result = gate.Operation switch
            {
                "AND" => left.Value & right.Value,
                "OR" => left.Value | right.Value,
                _ => left.Value ^ right.Value
            };
            values[wire] = result;
            return result;
        }

        long z = 0;
        foreach (var wire in producedBy.Keys.Where(w => w[0] == 'z'))
        {
            var bit = Value(wire);
            if (bit is null) return null;
            if (bit == 1) z |= 1L << int.Parse(wire[1..]);
        }

        return z;
    }

    // Every way to split the wires into pairs (for 8 wires: 7 * 5 * 3 = 105 pairings).
    private static IEnumerable<List<(string A, string B)>> Pairings(List<string> wires)
    {
        if (wires.Count == 0)
        {
            yield return [];
            yield break;
        }

        var first = wires[0];
        for (var i = 1; i < wires.Count; i++)
        {
            var rest = wires.Where((_, j) => j != 0 && j != i).ToList();
            foreach (var pairing in Pairings(rest))
                yield return [(first, wires[i]), .. pairing];
        }
    }

    /// <summary>Simulates the gates and returns the number formed by the z wires (z00 is the lowest bit).</summary>
    public static long OutputNumber1(List<string> lines)
    {
        var (initial, gates) = Parse(lines);
        var values = Simulate(initial, gates);
        return ReadNumber(values, 'z');
    }

    /// <summary>
    /// Works out the value of every wire. Each gate's output is computed on demand from its two
    /// inputs, recursing into the gates that produce those inputs; there are no loops, so this
    /// always finishes, and each wire is computed only once.
    /// </summary>
    public static Dictionary<string, int> Simulate(Dictionary<string, int> initial, List<Gate> gates)
    {
        var values = new Dictionary<string, int>(initial);
        var producedBy = gates.ToDictionary(g => g.Output);

        foreach (var gate in gates)
            Value(gate.Output);

        return values;

        int Value(string wire)
        {
            if (values.TryGetValue(wire, out var known)) return known;
            if (!producedBy.TryGetValue(wire, out var gate))
                throw new InvalidOperationException($"Wire {wire} has no starting value and no gate drives it.");

            var left = Value(gate.Left);
            var right = Value(gate.Right);
            var result = gate.Operation switch
            {
                "AND" => left & right,
                "OR" => left | right,
                "XOR" => left ^ right,
                _ => throw new InvalidOperationException($"Unknown gate type '{gate.Operation}'.")
            };

            values[wire] = result;
            return result;
        }
    }

    /// <summary>Reads the wires starting with <paramref name="prefix"/> as a binary number, xx00 being the lowest bit.</summary>
    public static long ReadNumber(Dictionary<string, int> values, char prefix)
    {
        long number = 0;
        foreach (var (wire, value) in values.Where(kv => kv.Key[0] == prefix))
            if (value == 1)
                number |= 1L << int.Parse(wire[1..]);

        return number;
    }

    public static (Dictionary<string, int> Initial, List<Gate> Gates) Parse(List<string> lines)
    {
        var initial = new Dictionary<string, int>();
        var gates = new List<Gate>();

        foreach (var raw in lines)
        {
            var line = raw.Trim();
            if (line.Length == 0) continue;

            if (line.Contains("->"))
            {
                // "x00 AND y00 -> z00"
                var parts = line.Split(' ', StringSplitOptions.RemoveEmptyEntries);
                if (parts.Length != 5 || parts[3] != "->")
                    throw new FormatException($"Expected 'a OP b -> c' but got '{line}'.");
                gates.Add(new Gate(parts[0], parts[1], parts[2], parts[4]));
            }
            else
            {
                // "x00: 1"
                var parts = line.Split(':', StringSplitOptions.TrimEntries);
                if (parts.Length != 2)
                    throw new FormatException($"Expected 'wire: value' but got '{line}'.");
                initial[parts[0]] = int.Parse(parts[1]);
            }
        }

        return (initial, gates);
    }
}

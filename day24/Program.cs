namespace day24;

public static class Program
{
    public readonly record struct Gate(string Left, string Operation, string Right, string Output);

    public static void Main()
    {
        var lines = File.ReadAllLines("input.txt").ToList();

        var part1 = OutputNumber1(lines);
        Console.WriteLine(part1);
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

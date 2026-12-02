namespace day24.tests;

public class ProgramTests
{
    private static readonly string[] SmallExample =
    [
        "x00: 1", "x01: 1", "x02: 1", "y00: 0", "y01: 1", "y02: 0",
        "",
        "x00 AND y00 -> z00",
        "x01 XOR y01 -> z01",
        "x02 OR y02 -> z02"
    ];

    private static readonly string[] LargerExample =
    [
        "x00: 1", "x01: 0", "x02: 1", "x03: 1", "x04: 0",
        "y00: 1", "y01: 1", "y02: 1", "y03: 1", "y04: 1",
        "",
        "ntg XOR fgs -> mjb",
        "y02 OR x01 -> tnw",
        "kwq OR kpj -> z05",
        "x00 OR x03 -> fst",
        "tgd XOR rvg -> z01",
        "vdt OR tnw -> bfw",
        "bfw AND frj -> z10",
        "ffh OR nrd -> bqk",
        "y00 AND y03 -> djm",
        "y03 OR y00 -> psh",
        "bqk OR frj -> z08",
        "tnw OR fst -> frj",
        "gnj AND tgd -> z11",
        "bfw XOR mjb -> z00",
        "x03 OR x00 -> vdt",
        "gnj AND wpb -> z02",
        "x04 AND y00 -> kjc",
        "djm OR pbm -> qhw",
        "nrd AND vdt -> hwm",
        "kjc AND fst -> rvg",
        "y04 OR y02 -> fgs",
        "y01 AND x02 -> pbm",
        "ntg OR kjc -> kwq",
        "psh XOR fgs -> tgd",
        "qhw XOR tgd -> z09",
        "pbm OR djm -> kpj",
        "x03 XOR y03 -> ffh",
        "x00 XOR y04 -> ntg",
        "bfw OR bqk -> z06",
        "nrd XOR fgs -> wpb",
        "frj XOR qhw -> z04",
        "bqk OR frj -> z07",
        "y03 OR x01 -> nrd",
        "hwm AND bqk -> z03",
        "tgd XOR rvg -> z12",
        "tnw OR pbm -> gnj"
    ];

    [Fact]
    public void TestExamplePart1()
    {
        var result = Program.OutputNumber1(LargerExample.ToList());
        Assert.Equal(2024, result);
    }

    [Fact]
    public void TestSmallExamplePart1()
    {
        var result = Program.OutputNumber1(SmallExample.ToList());
        Assert.Equal(4, result);
    }

    // Every wire's final value in the larger example, as listed in the puzzle.
    [Fact]
    public void TestAllWireValuesPart1()
    {
        var expected = new Dictionary<string, int>
        {
            ["bfw"] = 1, ["bqk"] = 1, ["djm"] = 1, ["ffh"] = 0, ["fgs"] = 1, ["frj"] = 1, ["fst"] = 1,
            ["gnj"] = 1, ["hwm"] = 1, ["kjc"] = 0, ["kpj"] = 1, ["kwq"] = 0, ["mjb"] = 1, ["nrd"] = 1,
            ["ntg"] = 0, ["pbm"] = 1, ["psh"] = 1, ["qhw"] = 1, ["rvg"] = 0, ["tgd"] = 0, ["tnw"] = 1,
            ["vdt"] = 1, ["wpb"] = 0, ["z00"] = 0, ["z01"] = 0, ["z02"] = 0, ["z03"] = 1, ["z04"] = 0,
            ["z05"] = 1, ["z06"] = 1, ["z07"] = 1, ["z08"] = 1, ["z09"] = 1, ["z10"] = 1, ["z11"] = 0,
            ["z12"] = 0
        };

        var (initial, gates) = Program.Parse(LargerExample.ToList());
        var values = Program.Simulate(initial, gates);

        foreach (var (wire, value) in expected)
            Assert.True(values[wire] == value, $"{wire}: expected {value}, got {values[wire]}");
    }

    // The part 2 example is an AND circuit, not an adder, so it checks the swap mechanics:
    // with z00<->z05 and z01<->z02 swapped back, the circuit computes x AND y for every input.
    [Fact]
    public void TestSwapsFixAndCircuitPart2()
    {
        string[] gatesText =
        [
            "x00 AND y00 -> z05", "x01 AND y01 -> z02", "x02 AND y02 -> z01",
            "x03 AND y03 -> z03", "x04 AND y04 -> z04", "x05 AND y05 -> z00"
        ];
        var (_, gates) = Program.Parse(gatesText.ToList());

        var fixedGates = Program.ApplySwaps(gates, [("z00", "z05"), ("z01", "z02")]);

        for (var x = 0; x < 64; x++)
        for (var y = 0; y < 64; y++)
        {
            var initial = new Dictionary<string, int>();
            for (var i = 0; i < 6; i++)
            {
                initial[$"x{i:D2}"] = (x >> i) & 1;
                initial[$"y{i:D2}"] = (y >> i) & 1;
            }

            var z = Program.ReadNumber(Program.Simulate(initial, fixedGates), 'z');
            Assert.Equal(x & y, z);
        }
    }

    // Part 2 has no adder example, so build one: a correct 45-bit ripple-carry adder (same size as
    // the real input), check that it adds, then swap four pairs of outputs and check the solver
    // finds exactly those eight wires.
    [Fact]
    public void TestBuiltAdderIsCorrectPart2()
    {
        var gates = BuildAdder(45);
        Assert.True(Program.IsAdder(gates, 45));
        Assert.Empty(Program.SuspiciousWires(gates));
    }

    [Fact]
    public void TestFindsFourSwapsInBrokenAdderPart2()
    {
        var gates = BuildAdder(45);
        // Swap a z output with a carry, two partial sums, an AND with a z, and two inner wires.
        (string, string)[] swaps = [("z07", "car07"), ("sum12", "and12"), ("z30", "and25"), ("mid33", "sum33")];
        var broken = Program.ApplySwaps(gates, swaps);
        Assert.False(Program.IsAdder(broken, 45));

        var found = Program.FixAdder(broken, 45, pairCount: 4);

        var expectedWires = swaps.SelectMany(s => new[] { s.Item1, s.Item2 }).Order(StringComparer.Ordinal);
        var foundWires = found.SelectMany(s => new[] { s.A, s.B }).Order(StringComparer.Ordinal);
        Assert.Equal(expectedWires, foundWires);
        Assert.True(Program.IsAdder(Program.ApplySwaps(broken, found), 45));
    }

    // A ripple-carry adder: bit 0 is a half adder, every other bit a full adder.
    // Wire names: sum_i = x XOR y, and_i = x AND y, mid_i = sum AND carry-in, car_i = carry-out.
    private static List<Program.Gate> BuildAdder(int bits)
    {
        var gates = new List<Program.Gate>
        {
            new("x00", "XOR", "y00", "z00"),
            new("x00", "AND", "y00", "car00")
        };

        for (var i = 1; i < bits; i++)
        {
            var carryIn = $"car{i - 1:D2}";
            var carryOut = i == bits - 1 ? $"z{bits:D2}" : $"car{i:D2}";
            gates.Add(new($"x{i:D2}", "XOR", $"y{i:D2}", $"sum{i:D2}"));
            gates.Add(new($"sum{i:D2}", "XOR", carryIn, $"z{i:D2}"));
            gates.Add(new($"x{i:D2}", "AND", $"y{i:D2}", $"and{i:D2}"));
            gates.Add(new($"sum{i:D2}", "AND", carryIn, $"mid{i:D2}"));
            gates.Add(new($"and{i:D2}", "OR", $"mid{i:D2}", carryOut));
        }

        return gates;
    }
}

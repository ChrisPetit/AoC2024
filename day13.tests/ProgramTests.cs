namespace day13.tests;

public class ProgramTests
{
    private static readonly string[] Example =
    [
        "Button A: X+94, Y+34",
        "Button B: X+22, Y+67",
        "Prize: X=8400, Y=5400",
        "",
        "Button A: X+26, Y+66",
        "Button B: X+67, Y+21",
        "Prize: X=12748, Y=12176",
        "",
        "Button A: X+17, Y+86",
        "Button B: X+84, Y+37",
        "Prize: X=7870, Y=6450",
        "",
        "Button A: X+69, Y+23",
        "Button B: X+27, Y+71",
        "Prize: X=18641, Y=10279"
    ];

    [Fact]
    public void TestExamplePart1()
    {
        var result = Program.ClawContraption1(Example.ToList());
        Assert.Equal(480, result);
    }

    [Fact]
    public void TestEachMachinePart1()
    {
        var costs = Program.ParseMachines(Example.ToList())
            .Select(m => Program.CheapestWin(m, maxPresses: 100))
            .ToList();

        Assert.Equal([280, null, 200, null], costs);
    }

    // Part 2 gives no total for the example, only which machines can be won:
    // the second and fourth, each needing far more than 100 presses.
    [Fact]
    public void TestExamplePart2()
    {
        var machines = Program.ParseMachines(Example.ToList())
            .Select(Program.WithCorrectedPrize)
            .ToList();

        var costs = machines.Select(m => Program.CheapestWin(m)).ToList();

        Assert.Null(costs[0]);
        Assert.NotNull(costs[1]);
        Assert.Null(costs[2]);
        Assert.NotNull(costs[3]);

        // More than 100 presses each means a cost well above what 100 presses could give (400).
        Assert.True(costs[1] > 400);
        Assert.True(costs[3] > 400);

        // With the 100-press limit, none of the corrected prizes can be won.
        Assert.All(machines, m => Assert.Null(Program.CheapestWin(m, maxPresses: 100)));

        Assert.Equal(costs[1]!.Value + costs[3]!.Value, Program.ClawContraption2(Example.ToList()));
    }

    [Fact]
    public void TestCorrectedPrizePart2()
    {
        var machine = Program.ParseMachines(Example.ToList())[0];

        var corrected = Program.WithCorrectedPrize(machine);

        Assert.Equal(10000000008400, corrected.PrizeX);
        Assert.Equal(10000000005400, corrected.PrizeY);
    }
}

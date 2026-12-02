namespace day17.tests;

public class ProgramTests
{
    [Fact]
    public void TestExamplePart1()
    {
        var lines = new[]
        {
            "Register A: 729",
            "Register B: 0",
            "Register C: 0",
            "",
            "Program: 0,1,5,4,3,0"
        };
        var result = Program.ChronospatialComputer1(lines.ToList());
        Assert.Equal("4,6,3,5,6,3,5,2,1,0", result);
    }

    private static readonly string[] Part2Example =
    [
        "Register A: 2024",
        "Register B: 0",
        "Register C: 0",
        "",
        "Program: 0,3,5,4,3,0"
    ];

    [Fact]
    public void TestExamplePart2()
    {
        var result = Program.LowestSelfReplicatingA2(Part2Example.ToList());
        Assert.Equal(117440, result);
    }

    [Fact]
    public void TestExampleOutputsItselfPart2()
    {
        int[] program = [0, 3, 5, 4, 3, 0];
        var output = new Computer(117440, 0, 0).Run(program);
        Assert.Equal(program, output);
    }

    // Brute force over every smaller positive A, to confirm 117440 really is the lowest.
    [Fact]
    public void TestNoSmallerAWorksPart2()
    {
        int[] program = [0, 3, 5, 4, 3, 0];
        for (long a = 1; a < 117440; a++)
            Assert.False(new Computer(a, 0, 0).Run(program).SequenceEqual(program), $"A = {a} also works");
    }

    [Fact]
    public void BstSetsBFromCombo()
    {
        var computer = new Computer(0, 0, 9);
        computer.Run([2, 6]);
        Assert.Equal(1, computer.B);
    }

    [Fact]
    public void OutPrintsLiteralsAndRegisterA()
    {
        var computer = new Computer(10, 0, 0);
        Assert.Equal([0, 1, 2], computer.Run([5, 0, 5, 1, 5, 4]));
    }

    [Fact]
    public void LoopOutputsAndLeavesAZero()
    {
        var computer = new Computer(2024, 0, 0);
        Assert.Equal([4, 2, 5, 6, 7, 7, 7, 7, 3, 1, 0], computer.Run([0, 1, 5, 4, 3, 0]));
        Assert.Equal(0, computer.A);
    }

    [Fact]
    public void BxlXorsBWithLiteral()
    {
        var computer = new Computer(0, 29, 0);
        computer.Run([1, 7]);
        Assert.Equal(26, computer.B);
    }

    [Fact]
    public void BxcXorsBWithC()
    {
        var computer = new Computer(0, 2024, 43690);
        computer.Run([4, 0]);
        Assert.Equal(44354, computer.B);
    }
}

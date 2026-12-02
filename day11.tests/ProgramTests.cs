namespace day11.tests;

public class ProgramTests
{
    [Fact]
    public void TestExamplePart1()
    {
        var result = Program.CountStones("125 17", 25);
        Assert.Equal(55312, result);
    }

    [Theory]
    [InlineData("0 1 10 99 999", 1, 7)]
    [InlineData("125 17", 1, 3)]
    [InlineData("125 17", 2, 4)]
    [InlineData("125 17", 3, 5)]
    [InlineData("125 17", 4, 9)]
    [InlineData("125 17", 5, 13)]
    [InlineData("125 17", 6, 22)]
    public void TestBlinkStepsPart1(string stones, int blinks, long expected)
    {
        var result = Program.CountStones(stones, blinks);
        Assert.Equal(expected, result);
    }

    // Part 2 has no example answer for 75 blinks. Instead, check that the grouped
    // counting in CountStones matches a direct simulation of the full line of stones
    // for every blink count that can still be simulated directly.
    [Theory]
    [InlineData("125 17")]
    [InlineData("0 1 10 99 999")]
    public void TestCountingMatchesSimulationPart2(string stones)
    {
        var line = stones.Split(' ').Select(long.Parse).ToList();

        for (var blinks = 0; blinks <= 25; blinks++)
        {
            Assert.Equal(line.Count, Program.CountStones(stones, blinks));
            line = line.SelectMany(Blink).ToList();
        }
    }

    [Fact]
    public void TestExamplePart2()
    {
        // 75 blinks must finish quickly and keep growing past the 25-blink count.
        var result = Program.CountStones("125 17", 75);
        Assert.True(result > 55312);
    }

    private static IEnumerable<long> Blink(long stone)
    {
        if (stone == 0) return [1];
        var digits = stone.ToString();
        if (digits.Length % 2 != 0) return [stone * 2024];
        var half = digits.Length / 2;
        return [long.Parse(digits[..half]), long.Parse(digits[half..])];
    }
}

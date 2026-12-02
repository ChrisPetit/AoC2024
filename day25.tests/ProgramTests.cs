namespace day25.tests;

public class ProgramTests
{
    private static readonly string[] Example =
    [
        "#####", ".####", ".####", ".####", ".#.#.", ".#...", ".....",
        "",
        "#####", "##.##", ".#.##", "...##", "...#.", "...#.", ".....",
        "",
        ".....", "#....", "#....", "#...#", "#.#.#", "#.###", "#####",
        "",
        ".....", ".....", "#.#..", "###..", "###.#", "###.#", "#####",
        "",
        ".....", ".....", ".....", "#....", "#.#..", "#.#.#", "#####"
    ];

    [Fact]
    public void TestExamplePart1()
    {
        var result = Program.FittingPairs1(Example.ToList());
        Assert.Equal(3, result);
    }

    [Fact]
    public void TestHeightsPart1()
    {
        var (locks, keys, space) = Program.Parse(Example.ToList());

        Assert.Equal(5, space);
        Assert.Equal([[0, 5, 3, 4, 3], [1, 2, 0, 5, 3]], locks);
        Assert.Equal([[5, 0, 2, 1, 3], [4, 3, 4, 0, 2], [3, 0, 2, 0, 1]], keys);
    }

    // Every lock/key combination from the puzzle's walkthrough.
    [Theory]
    [InlineData(new[] { 0, 5, 3, 4, 3 }, new[] { 5, 0, 2, 1, 3 }, false)] // overlap in the last column
    [InlineData(new[] { 0, 5, 3, 4, 3 }, new[] { 4, 3, 4, 0, 2 }, false)] // overlap in the second column
    [InlineData(new[] { 0, 5, 3, 4, 3 }, new[] { 3, 0, 2, 0, 1 }, true)]
    [InlineData(new[] { 1, 2, 0, 5, 3 }, new[] { 5, 0, 2, 1, 3 }, false)] // overlap in the first column
    [InlineData(new[] { 1, 2, 0, 5, 3 }, new[] { 4, 3, 4, 0, 2 }, true)]
    [InlineData(new[] { 1, 2, 0, 5, 3 }, new[] { 3, 0, 2, 0, 1 }, true)]
    public void TestEachPairPart1(int[] lockHeights, int[] keyHeights, bool fits)
    {
        Assert.Equal(fits, Program.Fits(lockHeights, keyHeights, 5));
    }
}

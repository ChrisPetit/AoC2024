namespace day23.tests;

public class ProgramTests
{
    private static readonly string[] Example =
    [
        "kh-tc", "qp-kh", "de-cg", "ka-co", "yn-aq", "qp-ub", "cg-tb", "vc-aq",
        "tb-ka", "wh-tc", "yn-cg", "kh-ub", "ta-co", "de-co", "tc-td", "tb-wq",
        "wh-td", "ta-ka", "td-qp", "aq-cg", "wq-ub", "ub-vc", "de-ta", "wq-aq",
        "wq-vc", "wh-yn", "ka-de", "kh-ta", "co-tc", "wh-qp", "tb-vc", "td-yn"
    ];

    [Fact]
    public void TestExamplePart1()
    {
        var result = Program.TrianglesWithT1(Example.ToList());
        Assert.Equal(7, result);
    }

    // All 12 sets of three in the example, as listed in the puzzle.
    [Fact]
    public void TestAllTrianglesPart1()
    {
        string[] expected =
        [
            "aq,cg,yn", "aq,vc,wq", "co,de,ka", "co,de,ta", "co,ka,ta", "de,ka,ta",
            "kh,qp,ub", "qp,td,wh", "tb,vc,wq", "tc,td,wh", "td,wh,yn", "ub,vc,wq"
        ];

        var triangles = Program.Triangles(Program.Parse(Example.ToList()))
            .Select(t => string.Join(",", t))
            .Order(StringComparer.Ordinal)
            .ToArray();

        Assert.Equal(expected, triangles);
    }

    [Fact]
    public void TestExamplePart2()
    {
        var result = Program.LanPartyPassword2(Example.ToList());
        Assert.Equal("co,de,ka,ta", result);
    }

    // Every pair in the largest set really is connected, as listed in the puzzle.
    [Fact]
    public void TestLargestCliqueIsFullyConnectedPart2()
    {
        var network = Program.Parse(Example.ToList());
        var clique = Program.LargestClique(network).ToList();

        Assert.Equal(4, clique.Count);
        foreach (var a in clique)
        foreach (var b in clique.Where(b => b != a))
            Assert.Contains(b, network[a]);
    }
}

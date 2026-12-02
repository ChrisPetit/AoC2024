namespace day22.tests;

public class ProgramTests
{
    [Fact]
    public void TestExamplePart1()
    {
        var result = Program.SumOfSecrets1(["1", "10", "100", "2024"]);
        Assert.Equal(37327623, result);
    }

    [Theory]
    [InlineData(1, 8685429)]
    [InlineData(10, 4700978)]
    [InlineData(100, 15273692)]
    [InlineData(2024, 8667524)]
    public void Test2000thSecretPart1(long initial, long expected)
    {
        Assert.Equal(expected, Program.Evolve(initial, Program.SecretsPerDay));
    }

    [Fact]
    public void TestFirstTenSecretsFrom123Part1()
    {
        long[] expected = [15887950, 16495136, 527345, 704524, 1553684, 12683156, 11100544, 12249484, 7753432, 5908254];

        var secret = 123L;
        var actual = new List<long>();
        for (var i = 0; i < 10; i++)
        {
            secret = Program.Next(secret);
            actual.Add(secret);
        }

        Assert.Equal(expected, actual);
    }

    [Fact]
    public void TestExamplePart2()
    {
        var (bananas, changes) = Program.BestSequence(["1", "2", "3", "2024"]);

        Assert.Equal(23, bananas);
        Assert.Equal([-2, 1, -1, 3], changes);
        Assert.Equal(23, Program.MostBananas2(["1", "2", "3", "2024"]));
    }

    [Theory]
    [InlineData(1, 7)]
    [InlineData(2, 7)]
    [InlineData(3, null)]
    [InlineData(2024, 9)]
    public void TestSellingPricePerBuyerPart2(long initial, int? expected)
    {
        Assert.Equal(expected, Program.SellingPrice(initial, [-2, 1, -1, 3], Program.SecretsPerDay));
    }

    [Fact]
    public void TestFirstTenPricesFrom123Part2()
    {
        Assert.Equal([3, 0, 6, 5, 4, 4, 6, 4, 4, 2], Program.Prices(123, 9));
    }

    // Within 123's first ten prices, the changes -1,-1,0,2 lead to the second 6.
    [Fact]
    public void TestSellingAtSixFrom123Part2()
    {
        Assert.Equal(6, Program.SellingPrice(123, [-1, -1, 0, 2], 9));
    }

    [Fact]
    public void TestMixAndPrunePart1()
    {
        Assert.Equal(37, Program.Mix(42, 15));
        Assert.Equal(16113920, Program.Prune(100000000));
    }
}

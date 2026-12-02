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
    public void TestMixAndPrunePart1()
    {
        Assert.Equal(37, Program.Mix(42, 15));
        Assert.Equal(16113920, Program.Prune(100000000));
    }
}

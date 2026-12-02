namespace day09.tests;

public class ProgramTests
{
    [Fact]
    public void TestExamplePart1()
    {
        const string diskMap = "2333133121414131402";

        var result = Program.DiskFragmenter1(diskMap);
        Assert.Equal(1928, result);
    }

    [Fact]
    public void TestExamplePart2()
    {
        const string diskMap = "2333133121414131402";

        var result = Program.DiskFragmenter2(diskMap);
        Assert.Equal(2858, result);
    }
}

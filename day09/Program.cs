namespace day09;

public static class Program
{
    public static void Main()
    {
        var diskMap = File.ReadAllText("input.txt").Trim();

        var part1 = DiskFragmenter1(diskMap);
        Console.WriteLine(part1);

        var part2 = DiskFragmenter2(diskMap);
        Console.WriteLine(part2);
    }

    /// <summary>
    /// Expands the dense disk map into individual blocks (file ID or -1 for free space),
    /// then repeatedly moves the last file block into the leftmost free block until
    /// there are no gaps left. Returns the checksum: the sum of position * file ID.
    /// </summary>
    public static long DiskFragmenter1(string diskMap)
    {
        var blocks = ExpandDiskMap(diskMap);

        var left = 0;
        var right = blocks.Count - 1;
        while (true)
        {
            while (left < right && blocks[left] != -1) left++;
            while (left < right && blocks[right] == -1) right--;
            if (left >= right) break;

            blocks[left] = blocks[right];
            blocks[right] = -1;
        }

        return Checksum(blocks);
    }

    /// <summary>
    /// Moves whole files instead of single blocks. Each file is tried once, in order of
    /// decreasing file ID, and goes to the leftmost free span to its left that is big
    /// enough; if there isn't one, it stays put. Returns the same position * ID checksum.
    /// </summary>
    /// <remarks>
    /// The space a moved file leaves behind never needs to be reused: every file still
    /// to be processed has a lower ID, so it sits to the left of that space and only
    /// ever moves further left.
    /// </remarks>
    public static long DiskFragmenter2(string diskMap)
    {
        var files = new List<(int Start, int Length)>(); // index = file ID
        var free = new List<(int Start, int Length)>();  // in disk order

        var position = 0;
        for (var i = 0; i < diskMap.Length; i++)
        {
            var length = diskMap[i] - '0';
            if (length is < 0 or > 9)
                throw new ArgumentException($"Invalid digit '{diskMap[i]}' at position {i}.");

            if (i % 2 == 0)
                files.Add((position, length));
            else if (length > 0)
                free.Add((position, length));

            position += length;
        }

        for (var id = files.Count - 1; id >= 0; id--)
        {
            var file = files[id];
            for (var s = 0; s < free.Count && free[s].Start < file.Start; s++)
            {
                var span = free[s];
                if (span.Length < file.Length) continue;

                files[id] = (span.Start, file.Length);
                free[s] = (span.Start + file.Length, span.Length - file.Length);
                break;
            }
        }

        long checksum = 0;
        for (var id = 0; id < files.Count; id++)
        {
            var (start, length) = files[id];
            for (var p = start; p < start + length; p++)
                checksum += (long)p * id;
        }

        return checksum;
    }

    private static List<int> ExpandDiskMap(string diskMap)
    {
        var blocks = new List<int>();
        for (var i = 0; i < diskMap.Length; i++)
        {
            var length = diskMap[i] - '0';
            if (length is < 0 or > 9)
                throw new ArgumentException($"Invalid digit '{diskMap[i]}' at position {i}.");

            var value = i % 2 == 0 ? i / 2 : -1; // even positions are files, odd are free space
            for (var j = 0; j < length; j++)
                blocks.Add(value);
        }

        return blocks;
    }

    private static long Checksum(List<int> blocks)
    {
        long checksum = 0;
        for (var position = 0; position < blocks.Count; position++)
        {
            if (blocks[position] == -1) continue;
            checksum += (long)position * blocks[position];
        }

        return checksum;
    }
}

namespace day07
{
    public static class Program
    {
        public static void Main()
        {
            var lines = File.ReadAllLines("input.txt");
            var part1 = CalculateCalibrationPart1(lines);
            var part2 = CalculateCalibrationPart2(lines);
            Console.WriteLine(part1);
            Console.WriteLine(part2);
        }

        public static long CalculateCalibrationPart1(string[] lines)
        {
            // Uses only + and *
            return lines
                .Select(line => line.Split(':'))
                .Select(parts =>
                {
                    var target = long.Parse(parts[0].Trim());
                    var numbers = parts[1].Split(' ', StringSplitOptions.RemoveEmptyEntries).Select(long.Parse).ToList();
                    return CanProduceTargetPart1(target, numbers) ? target : 0L;
                })
                .Sum();
        }

        public static long CalculateCalibrationPart2(string[] lines)
        {
            // Uses +, *, and || (concatenation)
            return lines
                .Select(line => line.Split(':'))
                .Select(parts =>
                {
                    var target = long.Parse(parts[0].Trim());
                    var numbers = parts[1].Split(' ', StringSplitOptions.RemoveEmptyEntries).Select(long.Parse).ToList();
                    return CanProduceTargetPart2(target, numbers) ? target : 0L;
                })
                .Sum();
        }

        private static bool CanProduceTargetPart1(long target, List<long> numbers)
        {
            // Each slot can be + or *
            var ops = numbers.Count - 1;
            var totalCombos = 1 << ops;

            for (var combo = 0; combo < totalCombos; combo++)
            {
                var value = numbers[0];
                for (var i = 0; i < ops; i++)
                {
                    var add = ((combo >> i) & 1) == 1;
                    if (add)
                        value += numbers[i + 1];
                    else
                        value *= numbers[i + 1];
                }
                if (value == target) return true;
            }
            return false;
        }

        private static bool CanProduceTargetPart2(long target, List<long> numbers)
        {
            // Each slot can be +, *, or ||
            var ops = numbers.Count - 1;
            var totalCombos = (long)Math.Pow(3, ops);

            for (long combo = 0; combo < totalCombos; combo++)
            {
                var value = numbers[0];
                var temp = combo;
                for (var i = 0; i < ops; i++)
                {
                    var op = (int)(temp % 3);
                    temp /= 3;
                    var next = numbers[i + 1];

                    switch (op)
                    {
                        case 0: // +
                            value += next;
                            break;
                        case 1: // *
                            value *= next;
                            break;
                        case 2: // concatenation
                            value = Concat(value, next);
                            break;
                    }
                }
                if (value == target) return true;
            }
            return false;
        }

        private static long Concat(long a, long b)
        {
            if (b == 0) return a * 10;
            var digits = (int)Math.Floor(Math.Log10(b)) + 1;
            return a * (long)Math.Pow(10, digits) + b;
        }
    }
}
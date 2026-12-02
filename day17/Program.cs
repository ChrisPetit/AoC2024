using System.Text.RegularExpressions;

namespace day17;

public static partial class Program
{
    public static void Main()
    {
        var lines = File.ReadAllLines("input.txt").ToList();

        var part1 = ChronospatialComputer1(lines);
        Console.WriteLine(part1);
    }

    /// <summary>Runs the program with the given registers and returns its output joined with commas.</summary>
    public static string ChronospatialComputer1(List<string> lines)
    {
        var (computer, program) = Parse(lines);
        return string.Join(",", computer.Run(program));
    }

    public static (Computer Computer, int[] Program) Parse(List<string> lines)
    {
        long Register(string name)
        {
            var line = lines.Single(l => l.StartsWith($"Register {name}:"));
            return long.Parse(line[(line.IndexOf(':') + 1)..].Trim());
        }

        var programLine = lines.Single(l => l.StartsWith("Program:"));
        var program = NumberRegex().Matches(programLine).Select(m => int.Parse(m.Value)).ToArray();

        return (new Computer(Register("A"), Register("B"), Register("C")), program);
    }

    [GeneratedRegex(@"\d+")]
    private static partial Regex NumberRegex();
}

/// <summary>The 3-bit computer: three registers and the eight instructions.</summary>
public class Computer(long a, long b, long c)
{
    public long A { get; private set; } = a;
    public long B { get; private set; } = b;
    public long C { get; private set; } = c;

    /// <summary>Runs <paramref name="program"/> until the instruction pointer runs off the end; returns the output.</summary>
    public List<int> Run(int[] program)
    {
        var output = new List<int>();
        var ip = 0;

        while (ip < program.Length - 1)
        {
            var opcode = program[ip];
            var operand = program[ip + 1];
            ip += 2;

            switch (opcode)
            {
                case 0: A = Divide(operand); break;                        // adv
                case 1: B ^= operand; break;                               // bxl
                case 2: B = Combo(operand) & 7; break;                     // bst
                case 3: if (A != 0) ip = operand; break;                   // jnz
                case 4: B ^= C; break;                                     // bxc (operand ignored)
                case 5: output.Add((int)(Combo(operand) & 7)); break;      // out
                case 6: B = Divide(operand); break;                        // bdv
                case 7: C = Divide(operand); break;                        // cdv
                default: throw new InvalidOperationException($"Unknown opcode {opcode}.");
            }
        }

        return output;
    }

    // A / 2^combo, truncated. A shift is the same for non-negative A; very large shifts give 0.
    private long Divide(int operand)
    {
        var power = Combo(operand);
        return power >= 63 ? 0 : A >> (int)power;
    }

    private long Combo(int operand) => operand switch
    {
        <= 3 => operand,
        4 => A,
        5 => B,
        6 => C,
        _ => throw new InvalidOperationException("Combo operand 7 is reserved and can't appear in valid programs.")
    };
}

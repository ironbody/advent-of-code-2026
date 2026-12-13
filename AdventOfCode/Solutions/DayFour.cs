using System;
using System.Text;

namespace AdventOfCode.Solutions;

public class DayFour
{
    public static int Solution1(string input)
    {
        var lines = input.Split(Environment.NewLine);
        var solves = lines.Select(i => (i, SolveLine(i)));
        // foreach (var (l, s) in solves)
        // {
        //     System.Console.WriteLine($"{l} -> {s}");
        // }

        var sum = solves.Sum(x => x.Item2);
        System.Console.WriteLine($"sum is: {sum}");

        return sum;
    }

    public static int Solution2(string input)
    {
        var fullText = input.Replace(Environment.NewLine, "");

        var sol = SolveLine(fullText);

        System.Console.WriteLine($"smallest substr is: {sol}");
        return 0;
    }

    public static int SolveLine(string input)
    {
        Span<char> memory = new char[input.Length];
        for (int size = 1; size < input.Length; size++)
        {
            if (DoesSubstringOfLenWork(input, size, memory[..size]))
            {
                return size;
            }
        }

        return input.Length;
    }

    public static bool DoesSubstringOfLenWork(string input, int subLen, Span<char> memory)
    {
        memory.Clear();

        for (int i = 0; i < input.Length; i++)
        {
            int col = i % subLen;

            // if current char is ? -> DGAF
            // if current char is any and memory is null -> add it
            // if current char is any and memory is different -> return false

            if (input[i] == '?')
                continue;

            if (memory[col] == '\0')
            {
                memory[col] = input[i];
                continue;
            }
            else if (memory[col] == input[i])
            {
                continue;
            }

            return false;
        }
        return true;
    }
}

using System;

namespace AdventOfCode.Solutions;

public class DayFive
{
    public static int Solution1(string input)
    {
        HashSet<Func<int, int>> funcs = MakeFuncs(input);
        int maxLength = 3;
        HashSet<int> nums = [];

        foreach (var s in Sequences(funcs, maxLength))
        {
            int value = 0;
            foreach (var f in s)
            {
                value = f(value);
            }

            nums.Add(value);
        }

        System.Console.WriteLine(nums.Sum());
        return nums.Sum();
    }
    public static int Solution2(string input)
    {
        HashSet<Func<int, int>> funcs = MakeFuncs(input);
        int maxDigits = 4;

        var s = Sequences2(funcs, maxDigits);
        var nums = s.ToHashSet();
        var sum = nums.Sum();

        System.Console.WriteLine(sum);
        return sum;
    }

    static IEnumerable<T[]> Sequences<T>(HashSet<T> items, int maxLength)
    {
        var current = new List<T>(maxLength);
        IEnumerable<T[]> Build()
        {
            foreach (var i in items)
            {
                current.Add(i);
                yield return current.ToArray();

                if (current.Count < maxLength)
                {
                    foreach (var j in Build())
                    {
                        yield return j;
                    }
                }

                current.RemoveAt(current.Count - 1);
            }
        }

        return Build();
    }

    static IEnumerable<int> Sequences2(HashSet<Func<int, int>> items, int maxDigits)
    {
        var start = 0;
        HashSet<int> visited = [];
        IEnumerable<int> Build(int value)
        {
            if (!visited.Add(value))
            {
                yield break;
            }

            foreach (var f in items)
            {
                var result = f(value);

                if (result.ToString().Length <= maxDigits)
                {
                    yield return result;

                    foreach (var j in Build(result))
                    {
                        yield return j;
                    }
                }

            }

        }

        return Build(start);
    }

    public static HashSet<Func<int, int>> MakeFuncs(string input)
    {
        var parts = input.Split(" ");

        var funcs = parts.Select(MakeFunc).ToHashSet();

        return funcs;
    }

    public static Func<int, int> MakeFunc(string part)
    {
        if (part[0] != '[' || part[^1] != ']')
        {
            throw new InvalidOperationException(
                $"part doesn't start and end with brackets: {part}"
            );
        }

        part = part[1..^1];

        // [*9]
        if (part.Contains('*'))
        {
            int multiplier = part[1] - '0';

            return (x) => Machine.Multiply(x, multiplier);
        }

        // [/2]
        if (part.Contains('/'))
        {
            int divider = part[1] - '0';

            return (x) => Machine.Divide(x, divider);
        }

        // [1->9]
        if (part.Contains("->"))
        {
            char first = part[0];
            char second = part[3];

            return (x) => Machine.Replace(x, first, second);
        }

        // [oct]
        if (part.Contains("oct"))
        {
            return Machine.Octal;
        }

        // [bksp]
        if (part.Contains("bksp"))
        {
            return Machine.Backspace;
        }

        // [9]
        if (part.Length == 1 && char.IsAsciiDigit(part[0]))
        {
            int num = part[0] - '0';
            return (x) => Machine.Append(x, num);
        }

        throw new ArgumentException($"couldn't handle part: {part}");
    }
}

public class Machine
{
    public static int Append(int current, int num)
    {
        return (current * 10) + num;
    }

    public static int Multiply(int current, int num)
    {
        return current * num;
    }

    public static int Divide(int current, int num)
    {
        return current / num;
    }

    public static int Replace(int current, char numA, char numB)
    {
        var curString = current.ToString();

        var replaced = curString.Replace(numA, numB);
        var newNum = Convert.ToInt32(replaced);
        return newNum;
    }

    public static int Octal(int current)
    {
        var o = Convert.ToString(current, 8);
        var newNum = Convert.ToInt32(o);
        return newNum;
    }

    public static int Backspace(int current)
    {
        return current / 10;
    }
}

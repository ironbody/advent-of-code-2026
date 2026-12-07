namespace AdventOfCode.Solutions;

class DayTwo(string inputText)
{
    static readonly char[] vals = ['r', 'o', 'y', 'g', 'b', 'v'];

    // Dictionary<char,int> idk =

    public void Solution1()
    {
        int current = 0; // v

        foreach (char next in inputText)
        {
            int currentVal = current % 6;
            int nextVal = Array.IndexOf(vals, next);
            current = CalculateStep(current, currentVal, nextVal);
        }

        System.Console.WriteLine($"The distance is: {current}");
    }

    private static int CalculateStep(int current, int currentVal, int nextVal)
    {
        if (nextVal > currentVal)
        {
            current += nextVal - currentVal;
        }
        else
        {
            current += 6 - (currentVal - nextVal);
        }

        return current;
    }

    public void Solution2()
    {
        Dictionary<char, int> counts = inputText
            .AggregateBy(v => v, 0, (count, v) => count + 1)
            .ToDictionary();

        int current = 0;

        foreach (char next in inputText)
        {
            int currentVal = current % 6;
            var (stepVal, newCurrent) = counts.Keys.Select(
                v =>
                {
                    var nextVal = Array.IndexOf(vals, v);
                    return (v, CalculateStep(current, currentVal, nextVal));
                }
            ).MaxBy((x) => x.Item2);

            var newCount = counts[stepVal]-1;
            if (newCount == 0)
            {
                counts.Remove(stepVal);
            } else
            {
                counts[stepVal] = newCount;
            }

            current = newCurrent;
        }

        System.Console.WriteLine($"The distance is: {current}");

    }
}

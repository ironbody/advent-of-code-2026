using System;
using System.Runtime.CompilerServices;
using System.Text;

namespace AdventOfCode.Solutions;

public class DayOne(string inputText)
{
    public void Solution1()
    {
        var nums = inputText.Trim().Split("\n").Select(x => Convert.ToInt32(x));

        var top3 = nums.AggregateBy((n) => n, n => 0, (acc, n) => acc + 1)
            .OrderByDescending(v => v.Value)
            .Take(3)
            .Select(x => x.Key);

        var keysProduct = top3.Aggregate(1, (a, b) => a * b);

        var sb = new StringBuilder();

        sb.AppendLine($"The top 3 IDs are: {string.Join(", ", top3)}");
        sb.AppendLine($"The product is: {keysProduct}");

        System.Console.WriteLine(sb.ToString());
    }

    public void Solution2()
    {
        var nums = inputText.Trim().Split("\n").Select(x => Convert.ToInt32(x));

        var top3 = nums.AggregateBy((n) => n, n => 0, (acc, n) => acc + 1)
            .OrderBy(v => v.Value)
            .Take(3)
            .Select(x => x.Key);

        var keysProduct = top3.Aggregate(1, (a, b) => a * b);

        var sb = new StringBuilder();

        sb.AppendLine($"The bottom 3 IDs are: {string.Join(", ", top3)}");
        sb.AppendLine($"The product is: {keysProduct}");

        System.Console.WriteLine(sb.ToString());
    }
}

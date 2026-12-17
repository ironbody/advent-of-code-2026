using System.Numerics;
using AdventOfCode.Solutions;

var file = "day6";

string text = await File.ReadAllTextAsync($"Inputs/{file}.txt");

// System.Console.WriteLine("------Solution 1");
// DaySix.Solution1(text);

System.Console.WriteLine("------Solution 2");
DaySix.Solution2(text);

// System.Console.WriteLine("------tests");
// DaySix.Tests(text);


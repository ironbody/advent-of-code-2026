using System.Text;
using AdventOfCode.Solutions;

var file = "day3";

string text = await File.ReadAllTextAsync($"Inputs/{file}.txt");

var solution = new DayThree(text);

// System.Console.WriteLine("------Solution 1");
// solution.Solution1();

// System.Console.WriteLine("------Solution 2");
// solution.Solution2();

// System.Console.WriteLine("------tests");
// Tests();

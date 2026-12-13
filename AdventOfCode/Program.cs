using System.Text;
using AdventOfCode.Solutions;

var file = "day5";

string text = await File.ReadAllTextAsync($"Inputs/{file}.txt");

// var solution = new DayThree(text);

// System.Console.WriteLine("------Solution 1");
// DayFive.Solution1(text);

System.Console.WriteLine("------Solution 2");
DayFive.Solution2(text);

// System.Console.WriteLine("------tests");
// Tests();

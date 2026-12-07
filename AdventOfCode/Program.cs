using AdventOfCode.Solutions;

var file = "day1";

string text = await File.ReadAllTextAsync($"Inputs/{file}.txt");

var solution = new DayOne(text);
System.Console.WriteLine("------Solution 1");
solution.Solution1();

System.Console.WriteLine("------Solution 2");
solution.Solution2();
using System;

namespace AdventOfCode.Solutions;

public class DayThree
{
    char[,] grid;
    int gridSize;

    public DayThree(string inputText)
    {
        grid = CreateGrid(inputText);
        gridSize = grid.GetLength(0);
    }

    public int Solution1()
    {
        int count = 0;
        // loop through sizes
        for (int size = 1; size < gridSize; size++)
        {
            count += CountSquares(size);
        }

        System.Console.WriteLine($"the number of squares is: {count}");
        return count;
    }

    public int Solution2()
    {
        int count = 0;

        for (int j = 0; j < gridSize; j++)
        {
            for (int i = 0; i < gridSize; i++)
            {
                if (IsTree(i, j))
                {
                    count += CountRotatedSquares(i, j);
                }
            }
        }

        System.Console.WriteLine($"the number of squares is: {count}");
        return count;
    }

    private int CountSquares(int size)
    {
        int count = 0;
        var maxIndex = gridSize - size;
        for (int j = 0; j < maxIndex; j++)
        {
            for (int i = 0; i < maxIndex; i++)
            {
                count += IsSquare(i, j, size) ? 1 : 0;
            }
        }

        return count;
    }

    private bool IsSquare(int x, int y, int width)
    {
        return IsTree(x, y)
            && IsTree(x + width, y)
            && IsTree(x, y + width)
            && IsTree(x + width, y + width);
    }

    private int CountRotatedSquares(int i, int j)
    {
        int count = 0;
        int maxDrop = i;
        int maxRun = gridSize - i;

        for (int drop = 0; drop <= maxDrop; drop++)
        {
            for (int run = 1; run < maxRun; run++)
            {
                if (i - drop < 0 || j + run + drop >= gridSize)
                {
                    continue;
                }
                count += IsRotatedSquare(i, j, drop, run) ? 1 : 0;
            }
        }

        return count;
    }

    private bool IsRotatedSquare(int i, int j, int drop, int run)
    {
        return IsTree(i, j)
            && IsTree(i + run, j + drop)
            && IsTree(i - drop, j + run)
            && IsTree(i - drop + run, j + run + drop);
    }

    private bool IsTree(int x, int y) => grid[x, y] == '#';

    private char[,] CreateGrid(string input)
    {
        var lines = input.Trim().Split("\n").Select(l => l.ToArray()).ToArray();
        var size = lines[0].Length;

        var grid = new char[size, size];

        for (int j = 0; j < size; j++)
        {
            for (int i = 0; i < size; i++)
            {
                grid[i, j] = lines[i][j];
            }
        }

        return grid;
    }
}

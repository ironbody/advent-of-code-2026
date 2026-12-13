using System;
using Adjacency = System.Collections.Generic.Dictionary<
    int,
    System.Collections.Generic.HashSet<int>
>;

namespace AdventOfCode.Solutions;

public class DaySix
{
    public static void Solution1(string input)
    {
        var lines = ParseInput(input);
        Adjacency adjacency = BuildAdjacency(lines);

        var corner = adjacency.First(kv => kv.Value.Count == 2);

        HashSet<int> visited = [];
        List<List<int>> rows =
        [
            [],
        ];
        int currentRow = 0;
        int gridSize = -1;

        int current = corner.Key;
        while (current != -1)
        {
            visited.Add(current);
            rows[currentRow].Add(current);

            var children = adjacency[current].Where(c => !visited.Contains(c));
            if (children.Count() == 1 && (adjacency.Count - visited.Count) >= gridSize) // end of the row and not the final row
            {
                gridSize = gridSize == -1 ? rows[0].Count : gridSize;
                rows.Add([]);
                currentRow++;
            }

            current = FindNextNode(adjacency, visited, rows, current);
        }


        int middleNode = rows[gridSize/2][gridSize/2];

        // rows.Dump("rows: ");
        // foreach (var r in rows)
        // {
        //     System.Console.WriteLine(r.Count);
        // }
        System.Console.WriteLine($"middle: {middleNode}");
    }

    public static int FindNextNode(
        Adjacency adjacency,
        HashSet<int> visited,
        List<List<int>> rows,
        int currentNode
    )
    {
        var children = adjacency[currentNode].Where(c => !visited.Contains(c)).ToList();

        if (children.Count == 0)
        {
            return -1;
        }

        if (rows[^1].Count == 1 && rows.Count >= 2) // just ended the line
        {
            int anchor = rows[^2][^2]; // get the second to last node in the previous row

            var anchorChildren = adjacency[anchor];

            // child in common
            var common = anchorChildren.Intersect(children).Single();
            return common;
        }

        var ec = children.Select(c =>
        {
            var edges = adjacency[c].Where(e => !visited.Contains(e));
            return (Node: c, Count: edges.Count());
        });

        var next = ec.MinBy(x => x.Count).Node;

        return next;
    }

    public static InputLine[] ParseInput(string input)
    {
        var lines = input.Split("\n");
        var x = lines
            .Select(l =>
            {
                var sep = l.IndexOf("-");
                var first = l[..sep];
                var second = l[(sep + 1)..];

                var node = int.Parse(first);
                var edges = second.Split(",").Select(e => Convert.ToInt32(e)).ToArray();

                return new InputLine(node, edges);
            })
            .ToArray();

        return x;
    }

    public static Adjacency BuildAdjacency(InputLine[] inputLines)
    {
        var graph = new Adjacency();
        foreach (var line in inputLines)
        {
            if (graph.TryGetValue(line.Node, out var edges))
            {
                edges.UnionWith(line.Edges);
            }
            else
            {
                graph.Add(line.Node, line.Edges.ToHashSet());
            }

            foreach (var e in line.Edges)
            {
                if (graph.TryGetValue(e, out var ees))
                {
                    ees.Add(line.Node);
                }
                else
                {
                    graph.Add(e, [line.Node]);
                }
            }
        }

        return graph;
    }

    // public static void Tests(string input)
    // {
    //     var adjacency = BuildAdjacency(ParseInput(input));

    //     (HashSet<int> Visited, int currentNode, int expected)[] cases =
    //     [
    //         ([7, 8], 8, 3),
    //         ([7, 8, 3], 3, 1),
    //         ([7, 8, 3, 1, 6, 5, 2, 9], 9, 4),
    //         ([7, 8, 3, 1, 6, 5, 2, 9, 4], 4, -1),
    //     ];

    //     foreach (var (visited, current, expected) in cases)
    //     {
    //         var result = FindNextNode(adjacency, visited, current);

    //         if (result != expected)
    //         {
    //             System.Console.WriteLine("--------------");
    //             System.Console.WriteLine(
    //                 $"got the wrong result: expected {expected}, got {result}"
    //             );
    //             visited.Dump();
    //             System.Console.WriteLine(current);
    //         }
    //     }
    // }
}

public record InputLine(int Node, int[] Edges)
{
    public override string ToString() =>
        $"InputLine {{ Node = {Node}, Edges = [{string.Join(", ", Edges)}] }}";
}

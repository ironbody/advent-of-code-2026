using System;
using System.Numerics;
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

        var rows = CreateGrid(adjacency);
        int gridSize = rows.Count;

        int middleNode = rows[gridSize / 2][gridSize / 2];

        // rows.Dump("rows: ");
        // foreach (var r in rows)
        // {
        //     System.Console.WriteLine(r.Count);
        // }
        System.Console.WriteLine($"middle: {middleNode}");
    }

    public static void Solution2(string input)
    {
        var lines = ParseInput(input);
        Adjacency adjacency = BuildAdjacency(lines);

        var rows = CreateGrid(adjacency);

        Vector2[] ids = new Vector2[4];
        for (int j = 0; j < rows.Count; j++)
        {
            for (int i = 0; i < rows.Count; i++)
            {
                var node = rows[j][i];
                switch (node)
                {
                    case 1:
                        ids[0] = new Vector2(i, j);
                        break;
                    case 2:
                        ids[1] = new Vector2(i, j);
                        break;
                    case 3:
                        ids[2] = new Vector2(i, j);
                        break;
                    case 2026:
                        ids[3] = new Vector2(i, j);
                        break;
                }
            }
        }

        Vector2[] targetCoords = [new Vector2(47, 30), new Vector2(29, 59), new Vector2(56, 35)];
        int gridSize = rows.Count;
        Vector2 center = new(gridSize / 2f, gridSize / 2f);

        // center the grid
        var centered = ids.Select(x => x - center).ToArray();
        ;
        ids.Dump("ids: ");
        centered.Dump("centered: ");

        Vector2? id2026 =
            FindTransformed(centered, targetCoords)
            ?? throw new Exception("Could not find id 2026");
        System.Console.WriteLine($"id 2026 is at: {id2026}");
    }

    public static Vector2? FindTransformed(Vector2[] centered, Vector2[] targetCoords)
    {
        for (int flip = 0; flip < 2; flip++)
        {
            for (int rotateTimes = 0; rotateTimes < 4; rotateTimes++)
            {
                // rotate
                var rotated = centered
                    .Select(v =>
                    {
                        Vector2 x = v;
                        for (int i = 0; i < rotateTimes; i++)
                        {
                            x = RotateClockwise(x);
                        }
                        x = flip == 1 ? MirrorHorizontally(x) : x;
                        return x;
                    })
                    .ToArray();

                rotated.Dump("rotated: ");

                // check if the distance to target is the same for all
                Vector2 translation = targetCoords[0] - rotated[0];
                bool allMatch = true;
                for (int i = 1; i < targetCoords.Length; i++)
                {
                    var dist = targetCoords[i] - rotated[i];
                    if (allMatch == true && translation != dist)
                    {
                        System.Console.WriteLine($"didn't match: first:{translation} {i}:{dist}");
                        allMatch = false;
                    }
                }

                if (!allMatch)
                {
                    continue;
                }

                System.Console.WriteLine($"match found r:{rotateTimes} f:{flip}");

                // translate to target
                var translated = rotated.Select(v => v + translation).ToArray();
                translated.Dump("translated");
                // check ids
                for (int i = 0; i < targetCoords.Length; i++)
                {
                    if (translated[i] != targetCoords[i])
                    {
                        throw new Exception(
                            $"targets didn't match. expected {targetCoords[i]} got {translated[i]}"
                        );
                    }
                }

                return translated[3];
            }
        }
        return null;
    }

    public static Vector2 RotateClockwise(Vector2 vector)
    {
        return new Vector2(-vector.Y, vector.X);
    }

    public static Vector2 MirrorHorizontally(Vector2 vector)
    {
        return new Vector2(-vector.X, vector.Y);
    }

    public static List<List<int>> CreateGrid(Adjacency adjacency)
    {
        var corner = adjacency.First(kv => kv.Value.Count == 2);
        HashSet<int> visited = [];
        List<List<int>> rows =
        [
            [],
        ];
        int gridSize = (int)Math.Sqrt(adjacency.Count);

        int current = corner.Key;
        while (current != -1)
        {
            visited.Add(current);
            rows[^1].Add(current);

            var children = adjacency[current].Where(c => !visited.Contains(c));
            if (rows[^1].Count == gridSize && visited.Count < adjacency.Count) // end of the row and not the final row
            {
                rows.Add([]);
            }

            current = FindNextNode(adjacency, visited, rows, current);
        }

        for (int i = 1; i < rows.Count; i += 2)
        {
            rows[i].Reverse();
        }
        return rows;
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

        // anchor next node based on previous row
        if (rows.Count >= 2) // just ended the line
        {
            int k = rows[^1].Count;

            int anchor = rows[^2][^(k + 1)]; // node directly above next node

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

    public static void Tests(string input)
    {
        var adjacency = BuildAdjacency(ParseInput(input));
        int gridSize = (int)Math.Sqrt(adjacency.Count);

        // grid for test.txt:
        //   7 8 3
        //   5 6 1
        //   2 9 4
        // Path is the walk so far (last element is the current node).
        (int[] Path, int Expected)[] cases =
        [
            ([7, 8], 3), // first row: edge-count heuristic
            ([7, 8, 3], 1), // end of row: drop down
            ([7, 8, 3, 1], 6), // anchored on the row above
            ([7, 8, 3, 1, 6], 5), // second-to-last row: edge counts tie
            ([7, 8, 3, 1, 6, 5], 2),
            ([7, 8, 3, 1, 6, 5, 2, 9], 4),
            ([7, 8, 3, 1, 6, 5, 2, 9, 4], -1), // done
        ];

        int failures = 0;
        foreach (var (path, expected) in cases)
        {
            // rebuild visited/rows the same way Solution1 does
            HashSet<int> visited = [.. path];
            var rows = path.Chunk(gridSize).Select(r => r.ToList()).ToList();
            if (rows[^1].Count == gridSize && visited.Count < adjacency.Count)
            {
                rows.Add([]);
            }

            int current = path[^1];
            var result = FindNextNode(adjacency, visited, rows, current);

            if (result != expected)
            {
                failures++;
                System.Console.WriteLine("--------------");
                System.Console.WriteLine(
                    $"got the wrong result: expected {expected}, got {result}"
                );
                rows.Dump("rows: ");
                System.Console.WriteLine($"current: {current}");
            }
        }

        System.Console.WriteLine($"{cases.Length - failures}/{cases.Length} tests passed");
    }
}

public record InputLine(int Node, int[] Edges)
{
    public override string ToString() =>
        $"InputLine {{ Node = {Node}, Edges = [{string.Join(", ", Edges)}] }}";
}

using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Linq;

namespace AoC._2026;

public class Day03 : IRun<long, long>
{
    public (long, long) Run()
    {
        string file_name = Path.Combine(Helper.GetInputFilesDir(), "aoc3.txt");
        
        string[] grid = File.ReadAllLines(file_name);
        int n = grid.Length, m = grid[0].Length;
        char FORREST_TILE = '#';

        var set = new HashSet<(int r, int c)>();
        for (int i = 0; i < n; i++)
        {
            for (int j = 0; j < m; j++)
            {
                if (grid[i][j].Equals(FORREST_TILE))
                    set.Add((i, j));
            }
        }

        var points = set.ToList();

        var res_1 = new HashSet<(
            (int r, int c),
            (int r, int c),
            (int r, int c),
            (int r, int c)
        )>();

        var res_2 = new HashSet<(
            (int r, int c),
            (int r, int c),
            (int r, int c),
            (int r, int c)
        )>();

        for (int i = 0; i < points.Count; i++)
        {
            var p1 = points[i];

            for (int j = i + 1; j < points.Count; j++)
            {
                var p2 = points[j];

                int delta_r = p2.r - p1.r;
                int delta_c = p2.c - p1.c;

                foreach (int direction in new[] { -1, 1 })
                {
                    var p3 = (p1.r - direction * delta_c, p1.c + direction * delta_r);
                    var p4 = (p2.r - direction * delta_c, p2.c + direction * delta_r);

                    if (!set.Contains(p3) || !set.Contains(p4))
                        continue;

                    var vertices = new List<(int r, int c)> { p1, p2, p3, p4 }
                        .OrderBy(x => x.r)
                        .ThenBy(x => x.c)
                        .ToArray();

                    if (
                        vertices[0].r == vertices[1].r &&
                        vertices[2].r == vertices[3].r &&
                        vertices[0].c == vertices[2].c &&
                        vertices[1].c == vertices[3].c
                    ) res_1.Add((
                        vertices[0],
                        vertices[1],
                        vertices[2],
                        vertices[3]
                    ));

                    res_2.Add((
                        vertices[0],
                        vertices[1],
                        vertices[2],
                        vertices[3]
                    ));
                }
            }
        }

        return (res_1.Count, res_2.Count);
    }
}
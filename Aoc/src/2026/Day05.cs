
namespace AoC._2026;

public class Day05 : IRun<long, long>
{
    private const int LIMIT = 9999;
    public (long, long) Run()
    {
        string fileName = Path.Combine(
            Helper.GetInputFilesDir(), "aoc5.txt");

        var instructions = File.ReadAllText(fileName)
            .Trim()
            .Split(' ', StringSplitOptions.RemoveEmptyEntries)
            .Select(x => x.Trim('[', ']'))
            .ToList();

        long res_1 = solve(instructions, 3);
        long res_2 = solve(instructions, int.MaxValue);

        return (res_1, res_2);
    }

    private long solve(List<string> instructions, int max_depth)
    {
        HashSet<int> visited = [0];
        Queue<(int value, int depth)> queue = new();

        queue.Enqueue((0, 0));

        while (queue.Count > 0)
        {
            var (value, depth) = queue.Dequeue();

            if (depth == max_depth)
                continue;

            foreach (string instruction in instructions)
            {
                int next = apply(value, instruction);

                if (visited.Add(next))
                {
                    queue.Enqueue((next, depth + 1));
                }
            }
        }

        return visited.Sum(x => (long)x);
    }

    private int apply(int value, string command)
    {
        long result = value;

        if (command == "bksp")
        {
            result = value / 10;
        }
        else if (command == "oct")
        {
            result = int.Parse(Convert.ToString(value, 8));
        }
        else if (command.StartsWith('*'))
        {
            int multiplier = int.Parse(command[1..]);
            result = (long)value * multiplier;
        }
        else if (command.StartsWith('/'))
        {
            int divisor = int.Parse(command[1..]);
            result = value / divisor;
        }
        else if (command.Contains("->"))
        {
            var parts = command.Split("->");

            char from = parts[0][0];
            char to = parts[1][0];

            string transformed = value.ToString()
                .Replace(from, to);

            result = int.Parse(transformed);
        }
        else
        {
            result *= 10;
            result += int.Parse(command);
        }

        if (result > LIMIT || result < 0)
            return value;

        return (int)result;
    }
}

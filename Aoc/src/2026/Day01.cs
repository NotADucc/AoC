using System.Linq;

namespace AoC._2026;

public class Day01 : IRun<long, long>
{
    public (long, long) Run()
    {
        string file_name = Path.Combine(Helper.GetInputFilesDir(), "aoc1.txt");
        long res_1 = 0, res_2 = 0;
        int TAKE = 3;

        var freq = new Dictionary<string, int>();

        foreach (var entry in File.ReadAllLines(file_name))
        {
            if (!freq.TryAdd(entry, 1))
                freq[entry]++;
        }

        freq = freq
            .OrderBy(x => x.Value)
            .ToDictionary();

        res_1 = product(freq.Skip(freq.Count - TAKE).Take(TAKE));
        res_2 = product(freq.Take(TAKE));

        return (res_1, res_2);
    }

    private long product(IEnumerable<KeyValuePair<string, int>> kvps) 
    { 
        return kvps
            .Select(x => x.Key)
            .Aggregate(1L, (current, next) => current * long.Parse(next));
    }
}
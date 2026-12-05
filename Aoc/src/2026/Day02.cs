using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Linq;

namespace AoC._2026;

public class Day02 : IRun<long, long>
{
    public (long, long) Run()
    {
        string file_name = Path.Combine(Helper.GetInputFilesDir(), "aoc2.txt");
        long res_1 = 0, res_2 = 0;
        
        string instructions = File.ReadAllText(file_name).Trim();

        var rainbow = new Rainbow();
        char current = 'r';

        for (int i = 0; i < instructions.Length; i++)
        {
            char instruction = instructions[i];
            int travel = rainbow.get_delta(current, instruction);
            res_1 += travel;
            current = instruction;
            rainbow.increase(instruction);
        }

        current = 'r';
        while (rainbow.Count > 0)
        {
            var next = rainbow.get_best_delta(current);
            res_2 += next.distance;
            current = next.next;
        }

        return (res_1, res_2);
    }
    private class Rainbow 
    {
        public int Count => rainbow_table.Sum(x => x.Value.Count);
        private const string COLORS = "roygbv";
        private static int translate_to_int(char ch) => COLORS.IndexOf(ch);
        private static char translate_to_char(int idx) => COLORS[idx];
        private Dictionary<char, Tuple> rainbow_table = COLORS
            .ToDictionary(x => x, x => new Tuple(translate_to_int(x), 0));


        public void increase(char ch) => rainbow_table[ch].Count++;
        public int get_delta(char ch1, char ch2)
        { 
            int delta = rainbow_table[ch2].Index - rainbow_table[ch1].Index;
            if (delta <= 0) delta += rainbow_table.Count;
            return delta;
        }
        public (int distance, char next) get_best_delta(char ch)
        { 
            if (this.Count <= 0)
                return (0, '\0');

            int current_idx = translate_to_int(ch);
            for (;;current_idx--)
            {
                if (current_idx < 0)
                    current_idx += rainbow_table.Count;

                char potential = translate_to_char(current_idx);
                if (rainbow_table[potential].Count <= 0) 
                    continue;

                rainbow_table[potential].Count--;

                return (get_delta(ch, potential), potential);
            }
        }
        private class Tuple(int Index, int Count)
        {
            public int Index { get; set; } = Index;
            public int Count { get; set; } = Count;

            public override string? ToString()
            {
                return $"{Index}: {Count}";
            }
        }
    }
}
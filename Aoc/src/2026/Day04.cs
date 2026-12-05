using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Text;

namespace AoC._2026;

public class Day04 : IRun<long, long>
{
    public (long, long) Run()
    {
        string file_name = Path.Combine(Helper.GetInputFilesDir(), "aoc4.txt");
        long res_1 = 0, res_2 = 0;
       
        var sb = new StringBuilder();

        foreach (var line in File.ReadAllLines(file_name))
        {
            res_1 += shortest_instruction(line);
            sb.Append(line.Trim());
        }

        res_2 = shortest_instruction(sb.ToString());

        return (res_1, res_2);
    }
    private bool matches(string barcode, string pattern)
    {
        for (int j = 0; j < pattern.Length; j++)
        {
            char pattern_ch = pattern[j];
            char expected = '\0';

            for (int i = j; i < barcode.Length; i += pattern.Length)
            {
                char barcode_ch = barcode[i];

                if (barcode_ch == '?')
                    continue;

                if (pattern_ch == '?')
                {
                    if (expected == '\0')
                        expected = barcode_ch;
                    else if (barcode_ch != expected)
                        return false;
                }
                else if (barcode_ch != pattern_ch)
                {
                    return false;
                }
            }
        }

        return true;
    }

    private int shortest_instruction(string barcode)
    {
        for (int i = 1; i < barcode.Length; i++)
        {
            string pattern = barcode[..i];
            if (matches(barcode, pattern))
                return pattern.Length;
        }
        return barcode.Length;
    }
}
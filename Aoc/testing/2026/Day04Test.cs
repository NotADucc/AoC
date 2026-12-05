using AoC;

namespace AoCTesting._2026;

public class Day04Test
{
    private (object? res_1, object? res_2) res = Helper.RunAocDayBasedOnCallerPath();

    [Fact]
    public void Part1()
    {
        Assert.Equal(8048L, res.res_1);
    }

    [Fact]
    public void Part2()
    {
        Assert.Equal(1846L, res.res_2);
    }
}
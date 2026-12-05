using AoC;

namespace AoCTesting._2026;

public class Day02Test
{
    private (object? res_1, object? res_2) res = Helper.RunAocDayBasedOnCallerPath();

    [Fact]
    public void Part1()
    {
        Assert.Equal(3505L, res.res_1);
    }

    [Fact]
    public void Part2()
    {
        Assert.Equal(5869L, res.res_2);
    }
}
namespace Challenge2026.Day01;

internal class Problem1 : DayBase
{
    public override void RunSolution()
    {
        var inputs = GetInputs(folder: "day01", useTest: false);
        ParseInputs(inputs);

        var g = inputs.Select(x => Convert.ToInt32(x))
                              .GroupBy(x => x)
                              .OrderByDescending(x => x.Count())
                              .Select(x => x.Key)
                              .Take(3)
                              .Aggregate(1, (acc, n) => acc * n);

        Console.WriteLine($"Answer: {g}");
    }
}
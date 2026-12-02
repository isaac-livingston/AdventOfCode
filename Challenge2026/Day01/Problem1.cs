namespace Challenge2026.Day01;

internal class Problem1 : DayBase
{
    public override void RunSolution()
    {
        var inputs = GetInputs(folder: "day01", useTest: false);
        ParseInputs(inputs);

        var g = inputs.Select(int.Parse)
                      .GroupBy(x => x)
                      .OrderByDescending(x => x.Count())
                      .Take(3)
                      .Select(x => x.Key)
                      .Aggregate(1L, (acc, n) => acc * n);

        Console.WriteLine($"Answer: {g}");
    }
}
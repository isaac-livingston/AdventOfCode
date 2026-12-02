namespace Challenge2026.Day01;

internal class Problem2 : DayBase
{
    public override void RunSolution()
    {
        var inputs = GetInputs(folder: "day01", useTest: false);
        ParseInputs(inputs);

        var g = inputs.Select(int.Parse)
                      .GroupBy(x => x)
                      .OrderBy(x => x.Count())
                      .Select(x => x.Key)
                      .Take(3)
                      .Aggregate(1L, (acc, n) => acc * n);

        Console.WriteLine($"Answer: {g}");
    }
}
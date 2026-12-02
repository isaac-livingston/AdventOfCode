namespace Challenge2026.Day01;

internal class Problem1 : DayBase
{
    public override void RunSolution()
    {
        var inputs = GetInputs(folder: "day01", useTest: false);
        ParseInputs(inputs);

        var numInputs = inputs.Select(x=> Convert.ToInt32(x))
                              .GroupBy(x => x)
                              .OrderByDescending(x=>x.Count())
                              .Select(x=>x.Key)
                              .Take(3);

        var g = numInputs.Aggregate(1,(acc,n) => acc * n);

        Console.WriteLine($"Answer: {g}");
    }
}
namespace Challenge2026.Day02;

internal class Problem2 : DayBase
{
    public override void RunSolution()
    {
        var inputs = GetInputs(folder: "day02", useTest: false);

        var answer = inputs[0].OrderBy(c => "rvbgyo".IndexOf(c))
                              .Sum(ColorStepDistance);

        Console.WriteLine($"Answer: {answer}");
    }
}
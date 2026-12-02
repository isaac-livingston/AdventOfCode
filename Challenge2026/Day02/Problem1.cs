namespace Challenge2026.Day02;

internal class Problem1 : DayBase
{
    public override void RunSolution()
    {
        var inputs = GetInputs(folder: "day02", useTest: false);

        var answer = inputs[0].Sum(ColorStepDistance);

        Console.WriteLine($"Answer: {answer}");
    }
}
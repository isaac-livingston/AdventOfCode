namespace Challenge2026.Day02;

internal abstract class DayBase : ProblemBase
{
    protected const string colorMap = "roygbv";
    int lastPosition = 0;

    protected long ColorStepDistance(char c)
    {
        var target = colorMap.IndexOf(c);
        var distance = (target - lastPosition - 1 + colorMap.Length) % colorMap.Length + 1;
        lastPosition = target;
        return distance;
    }
}
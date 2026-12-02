// Usage: dotnet run --project Challenge2026 -- [day [problem]]   (no args = all problems of the latest day; one arg = all problems of that day)
// Days/problems are discovered by reflection over types named Challenge2026.DayNN.ProblemN.
Directory.SetCurrentDirectory(AppContext.BaseDirectory);

var assembly = Assembly.GetExecutingAssembly();
var rootNamespace = assembly.GetName().Name;

var problems = assembly.GetTypes()
    .Where(t => t is { IsAbstract: false } && typeof(ProblemBase).IsAssignableFrom(t))
    .Select(t => (Type: t, Match: System.Text.RegularExpressions.Regex.Match(t.FullName ?? "", $@"^{rootNamespace}\.Day(\d+)\.Problem(\d+)$")))
    .Where(x => x.Match.Success)
    .Select(x => (x.Type, Day: int.Parse(x.Match.Groups[1].Value), Problem: int.Parse(x.Match.Groups[2].Value)))
    .OrderBy(x => x.Day).ThenBy(x => x.Problem)
    .ToList();

if (problems.Count == 0)
{
    ConsoleTools.PrintExceptionMessage("No Day##.Problem# types found. Scaffold one with Challenge2026\\new-day.ps1 <day>.");
    return 1;
}

List<(Type Type, int Day, int Problem)> selected;
if (args.Length == 0)
{
    var latestDay = problems[^1].Day;
    selected = problems.Where(p => p.Day == latestDay).ToList();
}
else if (args.Length is 1 or 2)
{
    if (!int.TryParse(args[0], out var day) || (args.Length == 2 && !int.TryParse(args[1], out _)))
    {
        ConsoleTools.PrintExceptionMessage($"params must be integers for day and problem, the given input was [{string.Join(" ", args)}]");
        return 1;
    }
    var problemNo = args.Length == 2 ? int.Parse(args[1]) : (int?)null;
    selected = problems.Where(p => p.Day == day && (problemNo == null || p.Problem == problemNo)).ToList();
    if (selected.Count == 0)
    {
        ConsoleTools.PrintExceptionMessage($"No solution found for day [{day}]{(problemNo == null ? "" : $" problem [{problemNo}]")}. Available: " +
            string.Join(", ", problems.Select(p => $"{p.Day}/{p.Problem}")));
        return 1;
    }
}
else
{
    ConsoleTools.PrintExceptionMessage("Expected no arguments, <day>, or <day> <problem>.");
    return 1;
}

foreach (var (type, day, problem) in selected)
{
    Console.WriteLine($"Day {day:00} · Part {problem}");
    var problemInstance = (ProblemBase)Activator.CreateInstance(type)!;

    try
    {
        problemInstance.stopwatch.Start();
        problemInstance.RunSolution();
        problemInstance.stopwatch.Stop();
    }
    catch (Exception ex) when (ex is FileNotFoundException or DirectoryNotFoundException)
    {
        var path = (ex as FileNotFoundException)?.FileName ?? ex.Message;
        ConsoleTools.PrintExceptionMessage($"Input file not found: [{Path.GetFullPath(path)}]. Paste your puzzle input into Challenge2026\\Day{day:00}\\input.txt (or test-input.txt) and rebuild.");
        return 2;
    }

    Console.ResetColor();
    Console.WriteLine();
    Console.WriteLine();

    Console.WriteLine($"fin. {problemInstance.stopwatch.ElapsedMilliseconds:n2}ms");
    Console.WriteLine();
}

return 0;

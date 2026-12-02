<#
.SYNOPSIS  Scaffolds Challenge2026\DayNN (DayBase, Problem1, Problem2, input.txt, test-input.txt).
.EXAMPLE   .\Challenge2026\new-day.ps1 2
#>
param([Parameter(Mandatory)][ValidateRange(1, 99)][int]$Day)

$nn = $Day.ToString('00')
$dir = Join-Path $PSScriptRoot "Day$nn"
if (Test-Path $dir) { throw "Day$nn already exists at $dir" }
New-Item -ItemType Directory -Path $dir | Out-Null

$utf8 = New-Object System.Text.UTF8Encoding($false)
function Write-Text($name, $text) { [IO.File]::WriteAllText((Join-Path $dir $name), $text, $utf8) }

Write-Text 'DayBase.cs' @"
namespace Challenge2026.Day$nn;

internal abstract class DayBase : ProblemBase
{
    protected void ParseInputs(string[] inputs)
    {
        // TODO: parse inputs shared by both problems
    }
}
"@

foreach ($p in 1, 2) {
    Write-Text "Problem$p.cs" @"
namespace Challenge2026.Day$nn;

internal class Problem$p : DayBase
{
    public override void RunSolution()
    {
        var inputs = GetInputs(folder: "day$nn", useTest: false);
        ParseInputs(inputs);

        Console.WriteLine(`$"Answer: {0}");
    }
}
"@
}
# input.txt is gitignored (*.txt); empty placeholders for the owner to fill
Write-Text 'input.txt' ''
Write-Text 'test-input.txt' ''
Write-Host "Created $dir (Problems default to useTest: false; flip to false for the real input)."

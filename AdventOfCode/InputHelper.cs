namespace AdventOfCode;

public static class InputHelper
{
    public static string Read(int day, bool sample = false)
    {
        var suffix = sample ? "-sample" : "";
        var path = Path.Combine("Inputs", $"day{day:D2}{suffix}.txt");
        return File.ReadAllText(path);
    }
}
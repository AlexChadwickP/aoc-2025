namespace AdventOfCode;

public static class DayOne
{
    private static int _password = 0;
    private const int StartingVal = 50;
    private static int _currentVal = StartingVal;

    public record Rotation(char Direction, int Steps);

    public static List<Rotation> DeserializeInput(string input)
    {
        var lines = input.Split("\n", StringSplitOptions.RemoveEmptyEntries);
        var rotations = new List<Rotation>();

        foreach (var line in lines)
        {
            var direction = line[0];
            var steps = int.Parse(line[1..]);
            rotations.Add(new Rotation(direction, steps));
        }

        return rotations;
    }

    public static int CalculateNewValue(int currentValue, int diff)
    {
        var result = currentValue + diff;
        return ((result % 100) + 100) % 100;
    }

    public static int CountCrossings(int fromValue, int steps, char direction)
    {
        if (fromValue == 0)
            return steps / 100;
        if (direction == 'L')
        {
            var endValue = fromValue - steps;
            if (endValue <= 0)
                return 1 + (-endValue) / 100;
        }
        else
        {
            var endValue = fromValue + steps;
            if (endValue >= 100)
                return endValue / 100;
        }
        return 0;
    }
    
    public static void Rotate(Rotation rotation)
    {
        var (direction, steps) = rotation;
        var oldVal = _currentVal;

        _currentVal = CalculateNewValue(_currentVal, direction == 'L' ? -steps : steps);

        int crossings = CountCrossings(oldVal, steps, direction);
        _password += crossings;
    }
    
    public static void Run()
    {
        var input = InputHelper.Read(1);
        var rotations = DeserializeInput(input);

        foreach (var rotation in rotations)
        {
            Rotate(rotation);
        }

        Console.WriteLine(_password);
    }
}
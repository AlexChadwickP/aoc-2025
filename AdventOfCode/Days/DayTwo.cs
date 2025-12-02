using System.Text.RegularExpressions;

namespace AdventOfCode;

public static class DayTwo
{
    public record IdRange(long Start, long End);
    
    public static void Run()
    {
        var input = InputHelper.Read(2);
        var parsedInput = ParseInput(input);
        
        var invalidIds = GetInvalidIds(parsedInput);
        
        Console.WriteLine(invalidIds.Sum());
    }

    static List<IdRange> ParseInput(string input)
    {
        var ranges = input.Split(',');

        var result = new List<IdRange>();

        foreach (var range in ranges)
        {
            var start = long.Parse(range.Split('-')[0]);
            var end = long.Parse(range.Split('-')[1]);

            var idRange = new IdRange(start, end);
            result.Add(idRange);
        }

        return result;
    }

    static int[] BuildLps(string s)
    {
        int n = s.Length;
        int[] lps = new int[n];
        int len = 0;
        int i = 1;

        while (i < n)
        {
            if (s[i] == s[len])
            {
                len++;
                lps[i] = len;
                i++;
            }
            else
            {
                if (len != 0)
                {
                    len = lps[len - 1];
                }
                else
                {
                    lps[i] = 0;
                    i++;
                }
            }
        }

        return lps;
    }
    
    static bool IsMadeOfRepeatedPattern(string s)
    {
        int n = s.Length;
        int[] lps = BuildLps(s);

        int longestPrefixSuffix = lps[n - 1];
        int patternLength = n - longestPrefixSuffix;

        // If prefix-suffix == 0, it cannot be repetition.
        if (longestPrefixSuffix == 0) 
            return false;

        // Check if n is a multiple of the smallest pattern length
        return n % patternLength == 0;
    }
    
    static List<long> GetInvalidIds(List<IdRange> ranges)
    {
        var invalidIds = new List<long>();

        foreach (var range in ranges)
        {
            for (long i = range.Start; i <= range.End; i++)
            {
                var stringRepresentation = i.ToString();

                var isMadeOfRepeatedPattern = IsMadeOfRepeatedPattern(stringRepresentation);
                
                if (isMadeOfRepeatedPattern) invalidIds.Add(i);
            }
        }

        return invalidIds;
    }
}
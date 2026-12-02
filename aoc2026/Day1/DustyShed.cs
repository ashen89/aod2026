using System.Diagnostics;

namespace aoc2026.Day1;

public static class DustyShed
{
    public static void Run()
    {
        var stopWatch = new Stopwatch();

        string filePath = Path.Combine(AppContext.BaseDirectory, "Day1", "input.txt");

        var inputs = File.ReadLines(filePath);

        Dictionary<int, int> frequency = [];

        foreach (var item in inputs)
        {
            var label = int.Parse(item);
            if (frequency.ContainsKey(label))
            {
                frequency[label]++;
            }
            else
            {
                frequency[label] = 1;
            }
        }

        var orderedValues = frequency.OrderByDescending(s => s.Value).Select(s => s.Key).ToList();

        var mostFreqMulti = orderedValues.Take(3).Aggregate((acc, x) => acc * x);
        var leastFreqMulti = orderedValues.TakeLast(3).Aggregate((acc, x) => acc * x);

        // Part 1
        Console.WriteLine("First Challange Result: {0}", mostFreqMulti);
        // Part 2
        Console.WriteLine("First Challange Result: {0}", leastFreqMulti);
        Console.WriteLine(stopWatch.ElapsedMilliseconds);
    }
}

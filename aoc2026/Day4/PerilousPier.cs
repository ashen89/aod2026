namespace aoc2026.Day4;

public static class PerilousPier
{
    public static void Run()
    {
        string filePath = Path.Combine(AppContext.BaseDirectory, "Day4", "input.txt");

        var instructions = File.ReadLines(filePath).ToList();

        int totalCount = 0;

        foreach (var ins in instructions)
        {
            if (ins.Length == 0)
                continue;

            var startingPoint = 1;
            while (startingPoint <= ins.Length)
            {
                char[] names = Enumerable.Repeat('?', startingPoint).ToArray();
                bool conflict = false;
                for (int i = 0; i < ins.Length; i++)
                {
                    if (ins[i] == '?')
                        continue;

                    int slot = i % startingPoint;

                    if (names[slot] == '?')
                    {
                        names[slot] = ins[i];
                    }
                    else if (names[slot] != ins[i])
                    {
                        conflict = true;
                        break;
                    }
                }

                if (!conflict)
                    break;

                startingPoint++;
            }

            totalCount += startingPoint;
        }

        Console.WriteLine(totalCount);
    }
}

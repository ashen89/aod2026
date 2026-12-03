namespace aoc2026.Day3;

public static class FoggyForest
{
    public static void Run()
    {

        string filePath = Path.Combine(AppContext.BaseDirectory, "Day3_Part1", "input.txt");

        var forest = File.ReadLines(filePath).ToList();

        var list = new Dictionary<int, Dictionary<int, List<int>>>();
        for (int i = 0; i < forest.Count; i++)
        {
            string line = forest[i];
            Dictionary<int, List<int>> keyValues = [];
            for (int j = 0; j < line.Length; j++)
            {
                if (line[j] == '#')
                {
                    foreach (var item in keyValues)
                    {
                        item.Value.Add(j);
                    }

                    keyValues.Add(j, []);
                }
            }

            list.Add(i, keyValues);
        }
        var count = 0;
        foreach (var item in list)
        {
            foreach (var l in item.Value)
            {
                foreach (var c in l.Value)
                {
                    var t = (c - l.Key + item.Key);
                    if (list.TryGetValue(t, out var items))
                    {
                        if (items.Keys.Contains(c) && items.Keys.Contains(l.Key))
                            count++;
                    }
                }
            }
        }

        Console.WriteLine(count);
    }
}

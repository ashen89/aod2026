namespace aoc2026.Day3_Part1;

public static class FoggyForest
{
    public static void Run()
    {
        string filePath = Path.Combine(AppContext.BaseDirectory, "Day3", "input.txt");

        var forest = File.ReadLines(filePath).ToList();

        //---------------------------First Part---------------------------------------------------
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

        //---------------------------Second Part-------------------------------------------------

        var notAlignMap = new Dictionary<int, List<List<int>>>();

        for (int i = 0; i < forest.Count; i++)
        {
            var row = forest[i];

            for (int j = 0; j < row.Length; j++)
            {
                if (row[j] == '#')
                {
                    for (int k = i + 1; k < forest.Count; k++)
                    {
                        var rowT = forest[k];

                        for (int n = j - 1; n >= 0; n--)
                        {
                            if (rowT[n] == '#')
                            {
                                if (notAlignMap.TryGetValue(k - i + j - n, out var keyValues))
                                    keyValues.Add([i, j, k, n]);
                                else
                                    notAlignMap.Add(k - i + j - n, [[i, j, k, n]]);
                            }
                        }
                    }
                }
            }
        }

        var countg = 0;
        foreach (var row in notAlignMap)
        {
            var values = row.Value;
            for (int i = 0; i < values.Count; i++)
            {
                var l = values[i];
                var r = l[2] - l[0];
                var c = l[3] - l[1];
                for (int j = i + 1; j < values.Count; j++)
                {
                    var m = values[j];
                    var b = values[j][3] - values[i][1];
                    var k = values[i][2] - values[j][0];

                    var dr = m[2] - m[0];
                    var dc = m[3] - m[1];

                    if (r != dr || c != dc)
                        continue;

                    if (-(values[j][3] - values[i][1]) == values[j][0] - values[i][2]
                            && values[j][2] - values[i][0] == -(values[i][3] - values[j][1]))
                        countg++;
                }
            }
        }

        Console.WriteLine(countg + count);
    }
}
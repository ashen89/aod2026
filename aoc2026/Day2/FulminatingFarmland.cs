namespace aoc2026.Day2;

public static class FulminatingFarmland
{
    private static readonly Dictionary<char, int> waypoints = new() { { 'r', 0 }, { 'o', 1 }, { 'y', 2 }, { 'g', 3 }, { 'b', 4 }, { 'v', 5 } };


    public static void Run()
    {
        string filePath = Path.Combine(AppContext.BaseDirectory, "Day2", "input.txt");

        var travelPath = File.ReadAllText(filePath);

        var waypoints = new Dictionary<char, int> { { 'r', 0 }, { 'o', 1 }, { 'y', 2 }, { 'g', 3 }, { 'b', 4 }, { 'v', 5 } };

        var longestTravelPath = new string([.. travelPath.OrderByDescending(a => waypoints[a] == 0 ? 6 : waypoints[a])]);

        //Part 1
        Console.WriteLine(calculateDistance(travelPath));
        //Part 2
        Console.WriteLine(calculateDistance(longestTravelPath));
    }

    public static int calculateDistance(string travelPath)
    {
        int distance = 0;
        char startingIndex = 'r';
        for (int i = 0; i < travelPath.Length; i++)
        {
            var points = waypoints[travelPath[i]];

            if (waypoints[travelPath[i]] > waypoints[startingIndex])
            {
                distance += waypoints[travelPath[i]] - waypoints[startingIndex];
            }
            else
            {
                distance += 6 - waypoints[startingIndex] + waypoints[travelPath[i]];
            }

            startingIndex = travelPath[i];
        }

        return distance;
    }
}

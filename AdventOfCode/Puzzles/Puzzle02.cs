namespace AdventOfCode.Puzzles;

public class Puzzle02 : Puzzle<string, long>
{
    private const int PuzzleId = 02;

    public Puzzle02() : base(PuzzleId) { }

    public Puzzle02(params IEnumerable<string> inputEntries) : base(PuzzleId, inputEntries) { }

    public override long SolvePart1()
    {
        const string waypoints = "roygbv"; // repeating pattern...
        var distances = CreateDistances(waypoints);

        var totalSteps = 0;
        var currentColor = waypoints[0];

        var map = InputEntries[0];
        foreach (var waypoint in map)
        {
            var stepCountToWaypoint = distances[currentColor][waypoint];
            totalSteps += stepCountToWaypoint;
            currentColor = waypoint;
        }

        return totalSteps; // 3124 is too low
    }

    public override long SolvePart2()
    {
        const string waypoints = "roygbv"; // repeating pattern...
        var distances = CreateDistances(waypoints);

        var totalSteps = 0;
        var currentColor = waypoints[0];
        
        var map = InputEntries[0];
        var mapCount = map.Length;
        var colorCount = map.GroupBy(c => c).ToDictionary(g => g.Key, g => g.Count());

        var usedColors = new HashSet<char>
        {
            currentColor
        };
        var currentColorStepCount = colorCount[currentColor] * 6;
        totalSteps += currentColorStepCount;

        for (int i = 0; i < colorCount.Count - 1; i++)
        {
            var nextColor = distances[currentColor]
                .Where(c => !usedColors.Contains(c.Key))
                .Where(c => colorCount.ContainsKey(c.Key))
                .MaxBy(c => c.Value).Key;
            var distanceToNext = distances[currentColor][nextColor];
            totalSteps += distanceToNext;
            colorCount[nextColor] = colorCount[nextColor] - 1; // ... since we've already counted the number of steps to get there
            currentColor = nextColor;
            
            usedColors.Add(currentColor);
            // for the remainder of the occurrences of the current color, we'll go 6 steps for each
            currentColorStepCount = colorCount[currentColor] * 6;
            totalSteps += currentColorStepCount;
        }

        return totalSteps;
    }

    /// <summary>
    /// Create a dictionary with the distances betweeen each and every waypoint
    /// </summary>
    private static Dictionary<char, Dictionary<char, int>> CreateDistances(string waypoints)
    {
        var sequence = waypoints.Length;
        var distances = new Dictionary<char, Dictionary<char, int>>();
        for (int startPosition = 0; startPosition < waypoints.Length; startPosition++)
        {
            char startColor = waypoints[startPosition];
            distances[startColor] = [];

            for (int stepCount = 1; stepCount <= waypoints.Length; stepCount++)
            {
                var nextColor = waypoints[(stepCount + startPosition) % sequence];
                distances[startColor][nextColor] = stepCount;
            }

        }

        return distances;
    }

    protected internal override string ParseInput(string inputItem)
    {
        return inputItem;
    }
}

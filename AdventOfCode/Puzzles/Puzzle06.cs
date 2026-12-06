namespace AdventOfCode.Puzzles;

public class Puzzle06 : Puzzle<(int Light, int[] Connections), string>
{
    private const int PuzzleId = 06;

    public Puzzle06() : base(PuzzleId) { }

    public Puzzle06(params IEnumerable<(int Light, int[] Connections)> inputEntries) : base(PuzzleId, inputEntries) { }

    public override string SolvePart1()
    {
        var connections = MapConnections(InputEntries);

        // Remove all the corder lights in each iteration, so we'll end up with the center light
        while (connections.Count > 1)
        {
            // The border lights will have three (or two, for corners) connections
            var borderLights = connections
                .Where(c => c.Value.Count < 4)
                .Select(c => (Light: c.Key, Connections: c.Value.ToList()))
                .ToList();

            TrimConnections(connections, borderLights.Select(bl => bl.Light));
        }

        return connections.Single().Key.ToString();
    }

    public override string SolvePart2()
    {
        var connections = MapConnections(InputEntries);

        // - The light with ID 1 goes at coordinates 47,30.
        // - The light with ID 2 goes at coordinates 29,59.
        // - The light with ID 3 goes at coordinates 56,35.
        throw new NotImplementedException();
    }

    /// <summary>
    /// Remove all connections (both directions) to border lights
    /// </summary>
    private static void TrimConnections(Dictionary<int, HashSet<int>> connections, IEnumerable<int> borderLights)
    {
        foreach (var borderLight in borderLights)
        {
            var connection = connections[borderLight];

            // Before we remove the border light itself from the list of connections,
            // we remove all the "reverse" connections (since connections are bi-directional)
            foreach (var reverseConnection in connection)
            {
                connections[reverseConnection].Remove(borderLight);
            }

            connections.Remove(borderLight);
        }
    }

    /// <summary>
    /// Create a complete map of all the connections based on the puzzle input
    /// </summary>
    private static Dictionary<int, HashSet<int>> MapConnections(List<(int Light, int[] Connections)> inputEntries)
    {
        var allConnections = new Dictionary<int, HashSet<int>>();

        foreach (var (light, connections) in inputEntries)
        {
            HashSet<int> lightConnections;
            if (allConnections.TryGetValue(light, out var value))
            {
                lightConnections = value;
            }
            else
            {
                lightConnections = [];
                allConnections.Add(light, lightConnections);
            }

            foreach (var connection in connections)
            {
                // Add a connection from item.Light to each connection in item.Connections
                lightConnections.Add(connection);

                // ... as well as the opposite, since connections are bi-directional
                HashSet<int> opposite;
                if (allConnections.TryGetValue(connection, out var o))
                {
                    opposite = o;
                }
                else
                {
                    opposite = [];
                    allConnections.Add(connection, opposite);
                }

                opposite.Add(light);

            }
        }

        return allConnections;
    }

    protected internal override (int Light, int[] Connections) ParseInput(string inputItem)
    {
        var parts = inputItem.Split('-').ToArray();
        var light = int.Parse(parts[0]);
        var connections = parts[1].Split(',').Select(int.Parse).ToArray();
        return (light, connections);
    }
}

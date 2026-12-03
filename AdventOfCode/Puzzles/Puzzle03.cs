namespace AdventOfCode.Puzzles;

public class Puzzle03 : Puzzle<string, long>
{
    private const int PuzzleId = 03;

    public Puzzle03() : base(PuzzleId) { }

    public Puzzle03(params IEnumerable<string> inputEntries) : base(PuzzleId, inputEntries) { }

    public override long SolvePart1()
    {
        var squareCount = 0;

        for (int x = Boundary.MinX!.Value; x <= Boundary!.MaxX; x++)
        {
            for (int y = Boundary.MinY!.Value; y < Boundary.MaxY!.Value; y++)
            {
                // The upper-left corner in a possible square
                var corner1st = new Point(x, y);

                if (InputMap[corner1st] == '.')
                {
                    // No tree at this point, so we just continue to the next point in the map
                    continue;
                }

                // The candidate for a lower-right corner in a possible square
                var corner3rd = corner1st.Get(Direction.SE);

                // If TryGetValue fails, we're outside the map
                while (InputMap.TryGetValue(corner3rd, out var value))
                {
                    if (value == '#')
                    {
                        // corner1st and corner3rd both have trees, so we now only need to check the 2nd and 4th corner
                        var corner2nd = corner1st with { X = corner3rd.X };
                        var corner4th = corner1st with { Y = corner3rd.Y };
                        if (InputMap[corner2nd] == '#' && InputMap[corner4th] == '#')
                        {
                            squareCount++;
                        }
                    }

                    // In any case, we continue to the next diagonal corner
                    corner3rd = corner3rd.Get(Direction.SE);
                }
            }
        }
        return squareCount;
    }

    public override long SolvePart2()
    {
        throw new NotImplementedException();
    }

    protected internal override string ParseInput(string inputItem)
    {
        return inputItem;
    }
}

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
        var squareCount = 0;
        var squares = new HashSet<(Point, Point, Point, Point)>();

        for (var x1 = 0; x1 <= Boundary!.MaxX; x1++)
        {
            for (var y1 = 0; y1 <= Boundary.MaxY!.Value; y1++)
            {
                // The upper-left corner in a possible square
                var corner1st = new Point(x1, y1);

                if (InputMap[corner1st] == '.')
                {
                    // No tree at this point, so we just continue to the next point in the map
                    continue;
                }

                // With rotated squares, every other point below (regardless of left or right) might be a 3rd corner
                for (var x3 = 0; x3 <= Boundary.MaxX!.Value; x3++)
                {
                    for (var y3 = y1 + 1; y3 <= Boundary.MaxY!.Value; y3++)
                    {
                        var corner3rd = new Point(x3, y3);

                        if (InputMap[corner3rd] == '.')
                        {
                            // No tree at this point, move to the next candidate for a 3rd corner
                            continue;
                        }

                        var distanceX = corner3rd.X - corner1st.X;
                        var distanceY = corner3rd.Y - corner1st.Y;
                        var diagonalDistance = corner1st.ManhattanDistanceTo(corner3rd);
                        var distanceTo2nd = diagonalDistance - Math.Abs(distanceX);
                        for (var dx2nd = 1; dx2nd <= distanceTo2nd; dx2nd++)
                        {
                            var dy2nd = distanceTo2nd - dx2nd;
                            var corner2nd = new Point(corner1st.X + dx2nd, corner1st.Y + dy2nd);
                            var corner4th = new Point(corner1st.X - dy2nd, corner1st.Y + dx2nd);

                            var otherDiagonalDistance = corner2nd.ManhattanDistanceTo(corner4th);
                            var distTo2nd = corner1st.ManhattanDistanceTo(corner2nd);
                            var distTo3rd = corner2nd.ManhattanDistanceTo(corner3rd);
                            var distTo4th = corner3rd.ManhattanDistanceTo(corner4th);
                            var distTo1st = corner4th.ManhattanDistanceTo(corner1st);
                            if (// With equal diagonal distances, we have our square
                                diagonalDistance == otherDiagonalDistance &&
                                // The second corner is a tree
                                InputMap.TryGetValue(corner2nd, out var value2nd) && value2nd == '#' &&
                                // And the fourth corner is also a tree
                                InputMap.TryGetValue(corner4th, out var value4th) && value4th == '#' &&
                                distTo2nd == distTo3rd &&
                                distTo2nd == distTo4th &&
                                distTo2nd == distTo1st)
                            {
                                squareCount++;
                                break;
                            }
                        }
                    }
                }
            }
        }

        // 680 is too low
        // 1371 is too high
        return squareCount;
    }

    protected internal override string ParseInput(string inputItem)
    {
        return inputItem;
    }
}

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
                        Point corner2nd;
                        Point corner4th;
                        if (distanceX == 0)
                        {
                            // 1st and 3rd corner are dirctly above eachother, 2nd and 4th are in the middle
                            var halfY = distanceY / 2;

                            corner2nd = new Point(corner1st.X + halfY, corner1st.Y + halfY);
                            if (InputMap[corner2nd] == '.')
                            {
                                // No tree in 2nd corner, skip this
                            }

                            corner4th = corner2nd with { X = corner1st.X - halfY };
                            if (InputMap[corner4th] == '#')
                            {
                                squareCount++;
                                // TODO: Do we also need to keep track of all squares, so we don't get any duplicates?
                                continue;
                            }
                        }
                        else
                        {
                            var diagnoalDistance = corner1st.ManhattanDistanceTo(corner3rd);
                            for (var xDelta = 1; xDelta < diagnoalDistance; xDelta++)
                            {
                                var yDelta = diagnoalDistance - xDelta;
                            }
                        }
                        // corner2nd = corner1st with { X = corner3rd.X };
                        // corner4th = corner1st with { Y = corner3rd.Y };
                    }
                }

                // // If TryGetValue fails, we're outside the map
                // while (InputMap.TryGetValue(corner3rd, out var value))
                // {
                //     if (value == '#')
                //     {
                //         // corner1st and corner3rd both have trees, so we now only need to check the 2nd and 4th corner
                //         var corner2nd = corner1st with { X = corner3rd.X };
                //         var corner4th = corner1st with { Y = corner3rd.Y };
                //         if (InputMap[corner2nd] == '#' && InputMap[corner4th] == '#')
                //         {
                //             squareCount++;
                //         }
                //     }

                //     // In any case, we continue to the next diagonal corner
                //     corner3rd = corner3rd.Get(Direction.SE);
                // }
            }
        }
        
        return squareCount;
    }

    protected internal override string ParseInput(string inputItem)
    {
        return inputItem;
    }
}

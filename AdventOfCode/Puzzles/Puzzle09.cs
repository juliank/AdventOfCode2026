namespace AdventOfCode.Puzzles;

public class Puzzle09 : Puzzle<string, long>
{
    private const int PuzzleId = 09;

    public Puzzle09() : base(PuzzleId) { }

    public Puzzle09(params IEnumerable<string> inputEntries) : base(PuzzleId, inputEntries) { }

    public override long SolvePart1()
    {
        UpdateMapWithBorder();
        
        var tracesUpdated = true;
        while (tracesUpdated)
        {
            // As long as we have fixed (at least) one trace, it is a possibility
            // that we'll be able to fix another one on the next run
            tracesUpdated = FixTraces();
        }

        PrintInputMap();
        var result = CalculatePrintTime();

        // 3345639854 is too low
        return result;
    }

    public void PrintInputMap()
    {
        Helper.PrintMap(Boundary, InputMap.Select(im => (im.Key, im.Value)));
    }

    internal long CalculatePrintTime()
    {
        var totalPrintTime = 0L;

        foreach (var item in InputMap.Where(im => im.Value is not (Trace.Obstruction or Trace.Damaged)))
        {
            var position = item.Key;
            var trace = item.Value;
            
            long basePrintTime = trace switch
            {
                Trace.Horizontal => 2,
                Trace.Vertical => 3,
                Trace.BelowRight => 5,
                Trace.BelowLeft => 7,
                Trace.AboveRight => 11,
                Trace.AboveLeft => 13,
                _ => throw new ArgumentException($"Unknown trace {trace}")
            };
            long positionFactor = 1 + position.X + position.Y * 1_000;

            var printTime = basePrintTime * positionFactor;
            totalPrintTime += printTime;
        }

        return totalPrintTime;
    }

    /// <summary>
    /// Add an additional "border" with obstructed traces around the map,
    /// just to make comparison later on easier
    /// </summary>
    private void UpdateMapWithBorder()
    {
        for (var x = 0; x < Boundary.MaxX; x++)
        {
            InputMap[new Point(x, Boundary.MinY!.Value - 1)] = Trace.Obstruction;
            InputMap[new Point(x, Boundary.MaxY!.Value + 1)] = Trace.Obstruction;
        }
        for (var y = 0; y < Boundary.MaxY; y++)
        {
            InputMap[new Point(Boundary.MinX!.Value - 1, y)] = Trace.Obstruction;
            InputMap[new Point(Boundary.MaxX!.Value + 1, y)] = Trace.Obstruction;
        }
    }

    private bool FixTraces()
    {
        var tracesUpdated = false;

        for (var x = 0; x < Boundary.MaxX; x++)
        {
            for (var y = 0; y < Boundary.MaxY; y++)
            {
                var p = new Point(x, y);
                if (InputMap[p] == Trace.Damaged)
                {
                    // We might be able to find out what this one should be...
                    var n = p.GetN();
                    var e = p.GetE();
                    var s = p.GetS();
                    var w = p.GetW();

                    // Checking "corners"
                    if (InputMap[n] == Trace.Obstruction && InputMap[e] == Trace.Obstruction)
                    {
                        InputMap[p] = Trace.BelowLeft;
                        tracesUpdated = true;
                        continue;
                    }
                    if (InputMap[e] == Trace.Obstruction && InputMap[s] == Trace.Obstruction)
                    {
                        InputMap[p] = Trace.AboveLeft;
                        tracesUpdated = true;
                        continue;
                    }
                    if (InputMap[s] == Trace.Obstruction && InputMap[w] == Trace.Obstruction)
                    {
                        InputMap[p] = Trace.AboveRight;
                        tracesUpdated = true;
                        continue;
                    }
                    if (InputMap[e] == Trace.Obstruction && InputMap[n] == Trace.Obstruction)
                    {
                        InputMap[p] = Trace.BelowLeft;
                        tracesUpdated = true;
                        continue;
                    }

                    // Incoming from above ...
                    if (InputMap[n] is Trace.Vertical or Trace.BelowLeft or Trace.BelowRight)
                    {
                        // ... and goes out below
                        if (InputMap[s] is Trace.Vertical or Trace.AboveLeft or Trace.AboveRight)
                        {
                            InputMap[p] = Trace.Vertical;
                            tracesUpdated = true;
                            continue;
                        }
                        // ... and goes out to the right
                        if (InputMap[e] is Trace.Horizontal or Trace.AboveLeft or Trace.AboveLeft)
                        {
                            InputMap[p] = Trace.AboveRight;
                            tracesUpdated = true;
                            continue;
                        }
                        // ... and goes out to the left
                        if (InputMap[w] is Trace.Horizontal or Trace.AboveRight or Trace.BelowRight)
                        {
                            InputMap[p] = Trace.AboveLeft;
                            tracesUpdated = true;
                            continue;
                        }
                    }

                    // Incoming from below ...
                    if (InputMap[s] is Trace.Vertical or Trace.AboveLeft or Trace.AboveRight)
                    {
                        // ... and goes out to the right
                        if (InputMap[e] is Trace.Horizontal or Trace.AboveLeft or Trace.AboveLeft)
                        {
                            InputMap[p] = Trace.BelowRight;
                            tracesUpdated = true;
                            continue;
                        }
                        // ... and goes out to the left
                        if (InputMap[w] is Trace.Horizontal or Trace.AboveRight or Trace.BelowRight)
                        {
                            InputMap[p] = Trace.BelowLeft;
                            tracesUpdated = true;
                            continue;
                        }
                    }

                    // Incoming from the left and goes out to the right
                    if (InputMap[w] is Trace.Horizontal or Trace.AboveRight or Trace.BelowRight &&
                        InputMap[e] is Trace.Horizontal or Trace.AboveLeft or Trace.BelowLeft)
                    {
                        InputMap[p] = Trace.Horizontal;
                        tracesUpdated = true;
                        continue;
                    }
                }
            }
        }
        return tracesUpdated;
    }

    public override long SolvePart2()
    {
        throw new NotImplementedException();
    }

    protected internal override string ParseInput(string inputItem)
    {
        return inputItem;
    }

    public static class Trace
    {
        public static readonly char[] All = [Vertical, Horizontal, BelowLeft, BelowRight, AboveLeft, AboveRight];

        /// <summary>
        /// # is an obstruction; no traces can pass through this tile.
        /// </summary>
        public const char Obstruction = '#';

        /// <summary>
        /// . is a damaged trace. A trace clearly was supposed to be here, but you can't tell what shape it needs to be.
        /// </summary>
        public const char Damaged = '.';

        /// <summary>
        /// | is a vertical trace. It connects to the tiles above and below it.
        /// </summary>
        public const char Vertical = '|';

        /// <summary>
        /// - is a horizontal trace. It connects to its left and right.
        /// </summary>
        public const char Horizontal = '-';

        /// <summary>
        /// F connects to the tile below it and the tile to the right.
        /// </summary>
        public const char BelowRight = 'F';

        /// <summary>
        /// 7 connects to the tile below it and the tile to the left.
        /// </summary>
        public const char BelowLeft = '7';

        /// <summary>
        /// L connects to the tile above it and the tile to the right.
        /// </summary>
        public const char AboveRight = 'L';

        /// <summary>
        /// J connects to the tile above it and the tile to the left.
        /// </summary>
        public const char AboveLeft = 'J';
    }
}

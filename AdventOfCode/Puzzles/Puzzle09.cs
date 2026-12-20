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
            tracesUpdated = FixTraces2();
        }

        var result = CalculatePrintTime();

        return result;
    }

    internal long CalculatePrintTime()
    {
        var totalPrintTime = 0L;

        foreach (var item in InputMap.Where(im => im.Value is not (Trace.Obstruction or Trace.Damaged)))
        {
            var printTime = CalculatePrintTime(item.Key, item.Value);
            totalPrintTime += printTime;
        }

        return totalPrintTime;
    }

    internal static long CalculatePrintTime(Point position, char trace)
    {
        long basePrintTime = trace switch
        {
            Trace.Vertical => 2,
            Trace.Horizontal => 3,
            Trace.BelowRight => 5,
            Trace.BelowLeft => 7,
            Trace.AboveRight => 11,
            Trace.AboveLeft => 13,
            _ => throw new ArgumentException($"Unknown trace {trace}")
        };
        long positionFactor = 1 + position.Y + position.X * 1_000;

        var printTime = basePrintTime * positionFactor;
        return printTime;
    }

    /// <summary>
    /// Add an additional "border" with obstructed traces around the map,
    /// just to make comparison later on easier
    /// </summary>
    private void UpdateMapWithBorder()
    {
        for (var x = 0; x <= Boundary.MaxX; x++)
        {
            InputMap[new Point(x, Boundary.MinY!.Value - 1)] = Trace.Obstruction;
            InputMap[new Point(x, Boundary.MaxY!.Value + 1)] = Trace.Obstruction;
        }
        for (var y = 0; y <= Boundary.MaxY; y++)
        {
            InputMap[new Point(Boundary.MinX!.Value - 1, y)] = Trace.Obstruction;
            InputMap[new Point(Boundary.MaxX!.Value + 1, y)] = Trace.Obstruction;
        }
    }

    private bool FixTraces2()
    {
        var tracesUpdated = false;

        for (var x = 0; x <= Boundary.MaxX; x++)
        {
            for (var y = 0; y <= Boundary.MaxY; y++)
            {
                var p = new Point(x, y);
                if (InputMap[p] == Trace.Damaged)
                {
                    // We might be able to find out what this one should be...
                    var n = p.GetN();
                    var e = p.GetE();
                    var s = p.GetS();
                    var w = p.GetW();

                    // Checking "connecting corners"
                    if (InputMap[n] is Trace.Vertical or Trace.BelowLeft or Trace.BelowRight &&
                        InputMap[e] is Trace.Horizontal or Trace.AboveLeft or Trace.BelowLeft)
                    {
                        InputMap[p] = Trace.AboveRight;
                        tracesUpdated = true;
                        continue;
                    }
                    if (InputMap[e] is Trace.Horizontal or Trace.AboveLeft or Trace.BelowLeft &&
                        InputMap[s] is Trace.Vertical or Trace.AboveLeft or Trace.AboveRight)
                    {
                        InputMap[p] = Trace.BelowRight;
                        tracesUpdated = true;
                        continue;
                    }
                    if (InputMap[s] is Trace.Vertical or Trace.AboveLeft or Trace.AboveRight &&
                        InputMap[w] is Trace.Horizontal or Trace.AboveRight or Trace.BelowRight)
                    {
                        InputMap[p] = Trace.BelowLeft;
                        tracesUpdated = true;
                        continue;
                    }
                    if (InputMap[w] is Trace.Horizontal or Trace.AboveRight or Trace.BelowRight &&
                        InputMap[n] is Trace.Vertical or Trace.BelowLeft or Trace.BelowRight)
                    {
                        InputMap[p] = Trace.AboveLeft;
                        tracesUpdated = true;
                        continue;
                    }

                    // Checking "rejecting corners"
                    if (InputMap[n] is Trace.Obstruction or Trace.Horizontal or Trace.AboveLeft or Trace.AboveRight &&
                        InputMap[e] is Trace.Obstruction or Trace.Vertical or Trace.AboveRight or Trace.BelowRight)
                    {
                        InputMap[p] = Trace.BelowLeft;
                        tracesUpdated = true;
                        continue;
                    }
                    if (InputMap[e] is Trace.Obstruction or Trace.Vertical or Trace.AboveRight or Trace.BelowRight &&
                        InputMap[s] is Trace.Obstruction or Trace.Horizontal or Trace.BelowLeft or Trace.BelowRight)
                    {
                        InputMap[p] = Trace.AboveLeft;
                        tracesUpdated = true;
                        continue;
                    }
                    if (InputMap[s] is Trace.Obstruction or Trace.Horizontal or Trace.BelowLeft or Trace.BelowRight &&
                        InputMap[w] is Trace.Obstruction or Trace.Vertical or Trace.AboveLeft or Trace.BelowLeft)
                    {
                        InputMap[p] = Trace.AboveRight;
                        tracesUpdated = true;
                        continue;
                    }
                    if (InputMap[w] is Trace.Obstruction or Trace.Vertical or Trace.AboveLeft or Trace.BelowLeft &&
                        InputMap[n] is Trace.Obstruction or Trace.Horizontal or Trace.AboveLeft or Trace.AboveRight)
                    {
                        InputMap[p] = Trace.BelowRight;
                        tracesUpdated = true;
                        continue;
                    }

                    // Checking horizontal passage (by rejection)
                    if (InputMap[n] is Trace.Obstruction or Trace.Horizontal or Trace.AboveLeft or Trace.AboveRight &&
                        InputMap[s] is Trace.Obstruction or Trace.Horizontal or Trace.BelowLeft or Trace.BelowRight)
                    {
                        InputMap[p] = Trace.Horizontal;
                        tracesUpdated = true;
                        continue;
                    }

                    // Checking horizontal passage
                    if (InputMap[e] is Trace.Horizontal or Trace.AboveLeft or Trace.BelowLeft &&
                        InputMap[w] is Trace.Horizontal or Trace.AboveRight or Trace.BelowRight)
                    {
                        InputMap[p] = Trace.Horizontal;
                        tracesUpdated = true;
                        continue;
                    }

                    // Checking vertical passage (by rejection)
                    if (InputMap[e] is Trace.Obstruction or Trace.Vertical or Trace.AboveRight or Trace.BelowRight &&
                        InputMap[w] is Trace.Obstruction or Trace.Vertical or Trace.AboveLeft or Trace.BelowLeft)
                    {
                        InputMap[p] = Trace.Vertical;
                        tracesUpdated = true;
                        continue;
                    }

                    // Checking vertical passage
                    if (InputMap[n] is Trace.Vertical or Trace.BelowLeft or Trace.BelowRight &&
                        InputMap[s] is Trace.Vertical or Trace.AboveLeft or Trace.AboveRight)
                    {
                        InputMap[p] = Trace.Vertical;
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

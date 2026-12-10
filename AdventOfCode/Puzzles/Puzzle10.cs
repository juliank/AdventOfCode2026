namespace AdventOfCode.Puzzles;

public class Puzzle10 : Puzzle<string, long>
{
    private const int PuzzleId = 10;

    public Puzzle10() : base(PuzzleId) { }

    public Puzzle10(params IEnumerable<string> inputEntries) : base(PuzzleId, inputEntries) { }

    public override long SolvePart1()
    {
        // First example from Part 1:
        //
        // ###################
        // #@#...#@....#@....#
        // #.#.#.#.###.#.#####
        // #...#.#.#.#.#.#...#
        // #.#####.#.#.#.#.#.#
        // #....S#...#S#...#S#
        // ###################
        //
        // Assumption: None of the paths of the robots overlap

        FillMap();

        // The first region starts at (0,0)
        var currentRegion = new Point(0, 0);
        var robotRegions = new Dictionary<Point, List<Point>> { { currentRegion, [] } };
        // ... and then each next region stars after an empty row (i.e. (0, y) is a space)
        for (var y = 0; y < Boundary.MaxY; y++)
        {
            for (var x = 0; x < Boundary.MaxX; x++)
            {
                // For the first row, we must check if we're crossing into a new region
                if (x == 0 && InputEntries[y][0] == ' ')
                {
                    currentRegion = new Point(0, y + 1);
                    robotRegions[currentRegion] = [];
                    // ... and if so, the rest of the row will also be empty
                    break;
                }

                if (InputEntries[y][x] == 'S')
                {
                    // We've found the position of a robot
                    robotRegions[currentRegion].Add(new Point(x, y));
                }
            }
        }

        var regionInstructions = new Dictionary<Point, long>();
        foreach (var robotRegion in robotRegions)
        {
            var instructionCount = GetInstructionCount(robotRegions[robotRegion.Key]);
            regionInstructions[robotRegion.Key] = instructionCount;
        }

        var product = regionInstructions.Values.Aggregate((a, b) => a * b);

        return product;
    }

    private long GetInstructionCount(List<Point> robots)
    {
        var robotInstructions = new List<int>();
        foreach (var robot in robots)
        {
            robotInstructions.Add(GetInstructionCount(robot));
        }
        var sum = robotInstructions.Sum();
        return sum;
    }

    private int GetInstructionCount(Point robot)
    {
        foreach (var d in Directions.D2)
        {
            var count = GetInstructionCount(d, robot);
            if (count > 0)
            {
                return count;
            }
        }
        return 0;
    }

    private int GetInstructionCount(Direction nextDirection, Point robot)
    {
        //Start by (trying to) move the robot in the given direction
        robot = robot.Get(nextDirection);
        if (InputMap[robot] == '@')
        {
            // The next step, 1 away, is a shelter
            return 1;
        }
        if (InputMap[robot] == '#')
        {
            // The next step is crystal, we're going the wrong way
            return 0;
        }

        // The next step is still on the path, we must check all possibilities from there
        foreach (var d in Directions.D2)
        {
            if (d == nextDirection.Rotate(180))
            {
                // We'll be going back to where we came from, so skip this one
                continue;
            }
            
            var count = GetInstructionCount(d, robot);
            if (count > 0)
            {
                // We're one step in the right direction - increment the counter
                count++;
                return count;
            }
        }
        return 0;
    }

    // When using the InputMap property from the base class, this assumes that
    // all entries are of equal length. So we have to do this simple padding
    // before we access InputMap the first time (it is initialized on first access)
    private void FillMap()
    {
        var maxLength = InputEntries.MaxBy(ie => ie.Length)!.Length;
        for (int i = 0; i < InputEntries.Count; i++)
        {
            InputEntries[i] = InputEntries[i].PadRight(maxLength);
        }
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

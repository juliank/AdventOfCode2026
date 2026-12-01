namespace AdventOfCode.Puzzles;

public class Puzzle01 : Puzzle<int, int>
{
    private const int PuzzleId = 01;

    public Puzzle01() : base(PuzzleId) { }

    public Puzzle01(params IEnumerable<int> inputEntries) : base(PuzzleId, inputEntries) { }

    public override int SolvePart1()
    {
        var product = InputEntries
            .GroupBy(i => i).OrderByDescending(g => g.Count())
            .Take(3).Select(g => g.Key)
            .Aggregate((a, b) => a * b);
        return product;
    }
    
    public override int SolvePart2()
    {
        var product = InputEntries
            .GroupBy(i => i).OrderBy(g => g.Count())
            .Take(3).Select(g => g.Key)
            .Aggregate((a, b) => a * b);
        return product;
    }

    protected internal override int ParseInput(string inputItem)
    {
        return int.Parse(inputItem);
    }
}

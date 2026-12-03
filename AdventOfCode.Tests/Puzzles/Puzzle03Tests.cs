namespace AdventOfCode.Tests.Puzzles;

public class Puzzle03Tests
{
    private readonly Puzzle03 _puzzle;

    public Puzzle03Tests()
    {
        _puzzle = new Puzzle03();
    }

    [Fact]
    public void SolvePart1()
    {
        var result = _puzzle.SolvePart1();
        result.Should().Be(267);
    }

    // [Fact(Skip = "Not yet implemented")]
    public void SolvePart2()
    {
        var result = _puzzle.SolvePart2();
        result.Should().Be(0);
    }
}

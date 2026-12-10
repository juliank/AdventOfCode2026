namespace AdventOfCode.Tests.Puzzles;

public class Puzzle09Tests
{
    private readonly Puzzle09 _puzzle;

    public Puzzle09Tests()
    {
        _puzzle = new Puzzle09();
    }

    // [Fact(Skip = "Not yet implemented")]
    public void SolvePart1()
    {
        var result = _puzzle.SolvePart1();
        result.Should().Be(0);
    }

    // [Fact(Skip = "Not yet implemented")]
    public void SolvePart2()
    {
        var result = _puzzle.SolvePart2();
        result.Should().Be(0);
    }

    [Fact]
    public void TestPart1Example1()
    {
        _puzzle.SetTestInput("""
            F-7
            |#|
            L-J
            """);
        var result = _puzzle.SolvePart1();
        result.Should().Be(50104);
    }
}

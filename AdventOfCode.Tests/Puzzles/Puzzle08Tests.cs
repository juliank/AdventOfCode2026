namespace AdventOfCode.Tests.Puzzles;

public class Puzzle08Tests
{
    private readonly Puzzle08 _puzzle;

    public Puzzle08Tests()
    {
        _puzzle = new Puzzle08();
    }

    [Fact]
    public void SolvePart1()
    {
        var result = _puzzle.SolvePart1();
        result.Should().Be("gfdnbpnvpfdnvrgf");
    }

    // [Fact(Skip = "Not yet implemented")]
    public void SolvePart2()
    {
        var result = _puzzle.SolvePart2();
        result.Should().Be("");
    }

    [Fact]
    public void TestExamplePart1()
    {
        _puzzle.SetTestInput("""
            Seed: abcde
            Password start: 60
            Password length: 8
            """);

        var result = _puzzle.SolvePart1();

        result.Should().Be("dceacbed");
    }
}

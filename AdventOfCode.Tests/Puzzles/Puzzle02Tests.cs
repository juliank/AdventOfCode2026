namespace AdventOfCode.Tests.Puzzles;

public class Puzzle02Tests
{
    private readonly Puzzle02 _puzzle;

    public Puzzle02Tests()
    {
        _puzzle = new Puzzle02();
    }

    [Fact]
    public void SolvePart1()
    {
        var result = _puzzle.SolvePart1();
        result.Should().Be(3362);
    }

    [Fact]
    public void SolvePart2()
    {
        var result = _puzzle.SolvePart2();
        result.Should().Be(5509);
    }

    [Theory]
    [InlineData("obbvb", 16)]
    public void TestPart1(string input, int expected)
    {
        _puzzle.SetTestInput(input);
        var result = _puzzle.SolvePart1();
        result.Should().Be(expected);
    }

    [Theory]
    [InlineData("rybryb", 32)]
    public void TestPart2(string input, int expected)
    {
        _puzzle.SetTestInput(input);
        var result = _puzzle.SolvePart2();
        result.Should().Be(expected);
    }
}

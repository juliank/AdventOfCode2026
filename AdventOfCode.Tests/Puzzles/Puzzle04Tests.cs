namespace AdventOfCode.Tests.Puzzles;

public class Puzzle04Tests
{
    private readonly Puzzle04 _puzzle;

    public Puzzle04Tests()
    {
        _puzzle = new Puzzle04();
    }

    [Fact]
    public void SolvePart1()
    {
        var result = _puzzle.SolvePart1();
        result.Should().Be(8046);
    }

    [Fact(Skip = "Too slow")]
    public void SolvePart2()
    {
        _puzzle.IsRunningFromTest = true;
        var result = _puzzle.SolvePart2();
        result.Should().Be(1855);
    }

    [Theory]
    [InlineData("rgbrgbrgbr", 3)]
    [InlineData("?rv", 2)]
    [InlineData("o??v???y", 5)]
    [InlineData("??bg?v??", 4)]
    [InlineData("??b?????", 1)]
    [InlineData("???", 1)]
    public void GetMinimumInstructionCountShouldReturnExpected(string barcode, int expected)
    {
        var minimumInstructionCount = Puzzle04.GetMinimumInstructionCount(barcode);
        minimumInstructionCount.Should().Be(expected);
    }
}

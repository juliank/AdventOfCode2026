namespace AdventOfCode.Tests.Puzzles;

public class Puzzle05Tests
{
    private readonly Puzzle05 _puzzle;

    public Puzzle05Tests()
    {
        _puzzle = new Puzzle05();
    }

    [Fact]
    public void SolvePart1()
    {
        var result = _puzzle.SolvePart1();
        result.Should().Be(24972);
    }

    [Fact(Skip = "Too slow")]
    public void SolvePart2()
    {
        var result = _puzzle.SolvePart2();
        result.Should().Be(38828852);
    }

    [Theory]
    [InlineData("[9] [oct] [bksp]", 1)]
    [InlineData("[9] [/2] [/2]", 2)]
    [InlineData("[9] [/2]", 4)]
    [InlineData("[9] [oct] [/2]", 5)]
    [InlineData("[9] [*9] [bksp]", 8)]
    [InlineData("[9]", 9)]
    [InlineData("[9] [oct]", 11)]
    [InlineData("[9] [oct] [oct]", 13)]
    [InlineData("[9] [/2] [*9]", 36)]
    [InlineData("[9] [*9] [/2]", 40)]
    [InlineData("[9] [9] [/2]", 49)]
    [InlineData("[9] [*9]", 81)]
    [InlineData("[9] [*9] [1->9]", 89)]
    [InlineData("[9] [9]", 99)]
    [InlineData("[9] [oct] [9]", 119)]
    [InlineData("[9] [*9] [oct]", 121)]
    [InlineData("[9] [9] [oct]", 143)]
    [InlineData("[9] [*9] [*9]", 729)]
    [InlineData("[9] [*9] [9]", 819)]
    [InlineData("[9] [9] [*9]", 891)]
    [InlineData("[9] [9] [9]", 999)]
    public void PressButtons_SholdReturn_ExpectedSum(string buttonInput, long expected)
    {
        var buttons = buttonInput.Split(' ').Select(Puzzle05.FancyButton.Create).ToArray();
        var microwave = new Puzzle05.FancyMicrowave();

        foreach (var button in buttons)
        {
            microwave.Push(button);
        }

        microwave.Value.Should().Be(expected);
    }
}

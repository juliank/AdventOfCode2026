namespace AdventOfCode.Tests.Puzzles;

public class Puzzle09Tests
{
    private readonly Puzzle09 _puzzle;

    public Puzzle09Tests()
    {
        _puzzle = new Puzzle09();
    }

    [Fact]
    public void SolvePart1()
    {
        var result = _puzzle.SolvePart1();
        result.Should().Be(7963537566);
    }

    // [Fact(Skip = "Not yet implemented")]
    public void SolvePart2()
    {
        var result = _puzzle.SolvePart2();
        result.Should().Be(0);
    }

    [Theory]
    [InlineData(0, 0, '|', 2)]
    [InlineData(0, 0, '-', 3)]
    [InlineData(0, 0, 'F', 5)]
    [InlineData(0, 0, '7', 7)]
    [InlineData(0, 0, 'L', 11)]
    [InlineData(0, 0, 'J', 13)]
    [InlineData(2, 25, 'J', 26338)]
    public void TestCalculatePrintTime(int x, int y, char trace, long expected)
    {
        var position = new Point(x, y);
        var printTime = Puzzle09.CalculatePrintTime(position, trace);
        printTime.Should().Be(expected);
    }

    [Fact]
    public void TestPart1Example1()
    {
        _puzzle.SetTestInput("""
            ...#..
            ......
            F...F.
            L..7..
            ......
            ...#..
            """);
        var result = _puzzle.SolvePart1();
        result.Should().Be(290521);
    }

    [Fact]
    public void TestPart1Example2()
    {
        _puzzle.SetTestInput("""
            F-7
            |#|
            L-J
            """);
        var result = _puzzle.SolvePart1();
        result.Should().Be(50104);
    }

    [Fact]
    public void TestPart1Example3()
    {
        _puzzle.SetTestInput("""
            F7F-.....7
            |||F..|L..
            ..||FJL-..
            ...LJF-..J
            L..7#L..-7
            F..JF-.F7|
            |F7#L..|||
            |||F...JLJ
            ||||..---7
            LJLJL----J
            """);
        var result = _puzzle.SolvePart1();
        result.Should().Be(1853455);
    }
}

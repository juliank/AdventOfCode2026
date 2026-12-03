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

    [Fact]
    public void SolvePart2()
    {
        var result = _puzzle.SolvePart2();
        result.Should().Be(893);
    }

    [Theory]
    // Theories with 1 square
    [InlineData(
        """
        #...#
        .....
        .....
        .....
        #...#
        """, 1)]
    [InlineData(
        """
        .#...
        ....#
        .....
        #....
        ...#.
        """, 1)]
    [InlineData(
        """
        ..#..
        .....
        #...#
        .....
        ..#..
        """, 1)]
    [InlineData(
        """
        ....#..
        .......
        #......
        .......
        ......#
        .......
        ..#....
        """, 1)]
    // Theories with 2 squares
    [InlineData(
        """
        #..#
        .##.
        .##.
        #..#
        """, 2)]
    [InlineData(
        """
        #...#
        .....
        ..#.#
        .....
        #.#.#
        """, 2)]
    public void Part2Example1(string input, int expectedResult)
    {
        _puzzle.SetTestInput(input);
        var result = _puzzle.SolvePart2();
        result.Should().Be(expectedResult);
    }
}

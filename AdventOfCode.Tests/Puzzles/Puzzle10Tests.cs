namespace AdventOfCode.Tests.Puzzles;

public class Puzzle10Tests
{
    private readonly Puzzle10 _puzzle;

    public Puzzle10Tests()
    {
        _puzzle = new Puzzle10();
    }

    [Fact]
    public void SolvePart1()
    {
        var result = _puzzle.SolvePart1();
        result.Should().Be(39055785984);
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
            ###################
            #@#...#@....#@....#
            #.#.#.#.###.#.#####
            #...#.#.#.#.#.#...#
            #.#####.#.#.#.#.#.#
            #....S#...#S#...#S#
            ###################
            """);
        var result = _puzzle.SolvePart1();
        result.Should().Be(28);
    }

    [Fact]
    public void TestPart1Example2()
    {
        _puzzle.SetTestInput("""
            #########################
            #@..#.#@....#@..#.#@....#
            #.###.#.#####.#.#.#####.#
            #.....#.#...#.#.#.#.#...#
            #####.#.#.###.###.#.#.###
            #....S#....S#....S#....S#
            #########################
            """);
        var result = _puzzle.SolvePart1();
        result.Should().Be(36);
    }

    [Fact]
    public void TestPart1Example3()
    {
        _puzzle.SetTestInput("""
            #########################
            #@..#...#@....#.#@......#
            #.#.#.#.#.#####.#.#.#####
            #.#...#.#.#.....#.#.....#
            #.#######.#.###.#.#####.#
            #...#...#.#...#.#.#...#.#
            #.#.#.###.###.#.#.###.#.#
            #.#....S#.....#S#...#..S#
            #########################
            """);
        var result = _puzzle.SolvePart1();
        result.Should().Be(48);
    }

    [Fact]
    public void TestPart1ExampleFull()
    {
        _puzzle.SetTestInput("""
            ###################
            #@#...#@....#@....#
            #.#.#.#.###.#.#####
            #...#.#.#.#.#.#...#
            #.#####.#.#.#.#.#.#
            #....S#...#S#...#S#
            ###################

            #########################
            #@..#.#@....#@..#.#@....#
            #.###.#.#####.#.#.#####.#
            #.....#.#...#.#.#.#.#...#
            #####.#.#.###.###.#.#.###
            #....S#....S#....S#....S#
            #########################

            #########################
            #@..#...#@....#.#@......#
            #.#.#.#.#.#####.#.#.#####
            #.#...#.#.#.....#.#.....#
            #.#######.#.###.#.#####.#
            #...#...#.#...#.#.#...#.#
            #.#.#.###.###.#.#.###.#.#
            #.#....S#.....#S#...#..S#
            #########################
            """);
        var result = _puzzle.SolvePart1();
        result.Should().Be(48384);
    }
}

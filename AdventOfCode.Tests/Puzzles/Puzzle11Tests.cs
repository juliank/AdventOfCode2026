namespace AdventOfCode.Tests.Puzzles;

public class Puzzle11Tests
{
    private readonly Puzzle11 _puzzle;

    public Puzzle11Tests()
    {
        _puzzle = new Puzzle11();
    }

    // [Fact(Skip = "Not yet implemented")]
    public void SolvePart1()
    {
        var result = _puzzle.SolvePart1();
        result.Should().Be(27248337);
    }

    // [Fact(Skip = "Not yet implemented")]
    public void SolvePart2()
    {
        var result = _puzzle.SolvePart2();
        result.Should().Be(0);
    }

    [Fact]
    public void TestExamplePart1()
    {
        _puzzle.SetTestInput("""
            acc = acc + 48 if acc < 460
            acc = 1538 - acc
            acc = 2109 - acc if acc > 1055
            acc = acc + 513
            acc = acc + -8 if acc > 1554
            acc = 3937 - acc
            acc = 4773 - acc if acc > 2385
            acc = acc + 1 if acc > 2380
            acc = 4765 - acc if acc < 2382
            acc = acc + -1 if acc < 2384
            acc = 4769 - acc if acc < 2385
            acc = acc + -359
            """);
        var result = _puzzle.SolvePart1();
        result.Should().Be(3545);
    }

    [Fact]
    public void TestExamplePart2()
    {
        _puzzle.IsRunningFromTest = true;

        _puzzle.SetTestInput("""
            acc = acc + 48 if acc < 460
            acc = 1538 - acc
            acc = 2109 - acc if acc > 1055
            acc = acc + 513
            acc = acc + -8 if acc > 1554
            acc = 3937 - acc
            acc = 4773 - acc if acc > 2385
            acc = acc + 1 if acc > 2380
            acc = 4765 - acc if acc < 2382
            acc = acc + -1 if acc < 2384
            acc = 4769 - acc if acc < 2385
            acc = acc + -359
            """);
        var result = _puzzle.SolvePart2();
        result.Should().Be(40);
    }
}

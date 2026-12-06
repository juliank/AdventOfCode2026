namespace AdventOfCode.Tests.Puzzles;

public class Puzzle06Tests
{
    private readonly Puzzle06 _puzzle;

    public Puzzle06Tests()
    {
        _puzzle = new Puzzle06();
    }

    [Fact]
    public void SolvePart1()
    {
        var result = _puzzle.SolvePart1();
        result.Should().Be("1330");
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
            7-8
            6-9,8
            1-4,6
            5-7,6,2
            9-2,4
            3-1
            8-3
            """);
        // The above input results in the following map:
        // 4--9--2
        // |  |  |
        // 1--6--5
        // |  |  |
        // 3--8--7

        var middleLight = _puzzle.SolvePart1();

        middleLight.Should().Be("6");
    }

    [Fact(Skip = "Not yet implemented")]
    public void TestExamplePart2()
    {
        _puzzle.SetTestInput("""
            7-8
            6-9,8
            1-4,6
            5-7,6,2
            9-2,4
            3-1
            8-3
            """);
        // The above input results in the following map:
        // 4--9--2
        // |  |  |
        // 1--6--5
        // |  |  |
        // 3--8--7

        // - ID 1 at 11,20
        // - ID 2 at 10,22
        // - ID 3 at 12,20
        // => ID 7 would end up at coordinates 12,22.

        // -- 10 - 11 - 12 -
        // 20  4   (1)  (3)
        // 21  9    6    8
        // 22 (2)   5   [7]

        var middleLight = _puzzle.SolvePart2();

        middleLight.Should().Be("12,22");
    }
}

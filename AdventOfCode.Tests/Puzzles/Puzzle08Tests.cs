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

    [Fact]
    public void SolvePart2()
    {
        var result = _puzzle.SolvePart2();
        result.Should().Be("fpvnbprgndfpvbpr");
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

    [Theory]
    [InlineData( 5, 5, 1,  5)]
    [InlineData( 6, 5, 2,  6)]
    [InlineData( 8, 5, 3,  8)]
    [InlineData(11, 5, 4, 11)]
    [InlineData(15, 5, 5, 15)]
    [InlineData(16, 5, 5, 15)]
    [InlineData(17, 5, 5, 15)]
    [InlineData(18, 5, 5, 15)]
    [InlineData(19, 5, 5, 15)]
    [InlineData(20, 5, 6, 20)]
    public void TestGetIndexFor(long v, int b, long expectedN, long expectedS)
    {
        //                      step n: 1  2  3   4   5   6   7  (...) n
        //              step increment:   +1 +2  +3  +4  +5  +6  (...) +(n-1)
        // Start indices for each step: 5, 6, 8, 11, 15, 20, 26  (...) 5 + (n^2 - n)/2
        var result = Puzzle08.GetSequenceForIndex(v, b);
        result.sequenceN.Should().Be(expectedN);
        result.sequenceStart.Should().Be(expectedS);
    }

    [Theory]
    [InlineData( 5, 0)]
    [InlineData( 6, 2)]
    [InlineData( 7, 1)]
    [InlineData( 8, 4)]
    [InlineData( 9, 3)]
    [InlineData(10, 2)]
    [InlineData(11, 6)]
    [InlineData(12, 5)]
    [InlineData(13, 4)]
    [InlineData(14, 3)]
    public void TestGetIndexForIndex(long index, long expectedIndex)
    {
        var idx = Puzzle08.GetIndexForIndex(index, 5);
        idx.Should().Be(expectedIndex);
    }

    [Theory]
    [InlineData(5, 'a')]
    public void TestGetCharacterForIndex(long i, char expectedChar)
    {
        // The seed is taken from the example for puzzle 8
        var seed = "abcde";
        var c = Puzzle08.GetCharacterForIndex(i, seed);
        c.Should().Be(expectedChar);
    }
}

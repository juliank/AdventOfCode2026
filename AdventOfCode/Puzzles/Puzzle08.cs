using System.Buffers;

namespace AdventOfCode.Puzzles;

public class Puzzle08 : Puzzle<string, string>
{
    private const int PuzzleId = 08;

    public Puzzle08() : base(PuzzleId) { }

    public Puzzle08(params IEnumerable<string> inputEntries) : base(PuzzleId, inputEntries) { }

    public override string SolvePart1()
    {
        var seed = InputEntries[0].Split(':').Last().Trim();
        var passwordStart = int.Parse(InputEntries[1].Split(':').Last().Trim());
        var passwordLength = int.Parse(InputEntries[2].Split(':').Last().Trim());
        var minimumLength = passwordStart + passwordLength;

        var buffer = new ArrayBufferWriter<char>();
        buffer.Write(seed.AsSpan());

        var iteration = 0;
        while (buffer.WrittenCount < minimumLength)
        {
            var range = iteration..(iteration + iteration + 1);
            var toAppend = buffer.WrittenSpan[range];
            var reversed = toAppend.ToArray().Reverse();
            buffer.Write(reversed.ToArray());
            iteration++;
        }

        var password = buffer.WrittenSpan[(passwordStart - 1)..(passwordStart - 1 + passwordLength)];

        return password.ToString();
    }

    public override string SolvePart2()
    {
        throw new NotImplementedException();
    }

    protected internal override string ParseInput(string inputItem)
    {
        return inputItem;
    }
}

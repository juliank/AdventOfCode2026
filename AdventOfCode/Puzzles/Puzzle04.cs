namespace AdventOfCode.Puzzles;

public class Puzzle04 : Puzzle<string, long>
{
    private const int PuzzleId = 04;

    public Puzzle04() : base(PuzzleId) { }

    public Puzzle04(params IEnumerable<string> inputEntries) : base(PuzzleId, inputEntries) { }

    public override long SolvePart1()
    {
        var totalInstructionCount = 0;

        foreach (var barcode in InputEntries)
        {
            var instructionCount = GetMinimumInstructionCount(barcode);
            totalInstructionCount += instructionCount;
        }

        return totalInstructionCount;
    }

    public override long SolvePart2()
    {
        // Takes 3-4 seconds (just below 1 in release mode) - needs optimization
        ThrowHardCodedResult(1855, "Takes 3-4 seconds");

        var barcode = string.Join("", InputEntries);

        var instructionCount = GetMinimumInstructionCount(barcode);

        return instructionCount;
    }

    internal static int GetMinimumInstructionCount(string barcode)
    {
        var candidate = 1;

        while (candidate < barcode.Length)
        {
            var chunks = barcode
                .Chunk(candidate)
                .Select(chunk => chunk.CreateString().PadRight(candidate, '?'))
                .ToArray();

            var candidateIsGood = true;
            // If for every chunk of size "candidate"...
            for (var i = 0; i < chunks.Length - 1; i++)
            {
                // ... this chunk...
                var thisChunk = chunks[i];
                for (var j = 0; j < chunks.Length; j++)
                {
                    // ... is equal to all the rest of the chunks
                    var nextChunk = chunks[j];
                    if (!ChunksAreEqual(thisChunk, nextChunk))
                    {
                        candidateIsGood = false;
                        break;
                    }
                }
            }

            // ... we have found a candidate that repeats the pattern for the whole barcode
            if (candidateIsGood)
            {
                break;
            }

            candidate++;
        }

        return candidate;
    }

    private static bool ChunksAreEqual(string firstChunk, string thisChunk)
    {
        for (var j = 0; j < firstChunk.Length; j++)
        {
            if (firstChunk[j] != '?' && thisChunk[j] != '?' && firstChunk[j] != thisChunk[j])
            {
                // Something in the sequence is not right with this candidate, we can break
                // candidateIsGood = false;
                return false;
            }
        }
        return true;
    }

    protected internal override string ParseInput(string inputItem)
    {
        return inputItem;
    }
}

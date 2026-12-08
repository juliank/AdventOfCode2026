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
        //   Seed: abcde
        // Step 1: abcdeA
        // Step 2: abcdeaCB
        // Step 3: abcdeacbEDC
        // Step 4: abcdeacbedcCAED
        // Step 5: abcdeacbedccaedEBCAE
        // Step 6: abcdeacbedccaedebcaeCDEBCA
        // Step 7: abcdeacbedccaedebcaecdebcaACCDEBC
        //         |||||||||||||||||||||||||||||||||
        //                   1         2         3  
        // Indexes:     567890123456789012345678901 
        // 1st is from: 0  
        // 2nd is from:  21
        // 3rd is from:    432
        // 4th is from:       6543
        // 5th is from:           87654
        //                             1
        // 6th is from:                098765
        //                                   111
        // 7th is from:                      2109876
        //
        //                      step n: 1  2  3   4   5   6   7  (...) n
        //              step increment:   +1 +2  +3  +4  +5  +6  (...) +(n-1)
        // Start indices for each step: 5, 6, 8, 11, 15, 20, 26  (...) 5 + (n^2 - n)/2
        //
        // => Quadratic sequence
        //
        // To find the step (n) for any given value (v): n = (1 + sqrt(1 + 8(v - 5)))/2
        // Use Math.Floor to get the "first number" in the step
        
        var seed = InputEntries[0].Split(':').Last().Trim();
        var passwordStart = 100_000_000_000_000 + int.Parse(InputEntries[1].Split(':').Last().Trim());
        passwordStart -= 1; // The below methods use the character *position*, not the index (i.e. "1-based", not 0-based)
        var passwordLength = int.Parse(InputEntries[2].Split(':').Last().Trim());

        var sb = new StringBuilder();
        for (var l = passwordStart; l < passwordStart + passwordLength; l++)
        {
            var c = GetCharacterForIndex(l, seed);
            sb.Append(c);
        }

        var password = sb.ToString();

        // pvnbprgndfpvbprg is not the right string
        return password;
    }

    internal static char GetCharacterForIndex(long l, string seed)
    {
        var b = seed.Length;

        while (l > b - 1)
        {
            // Keep getting the "index for the index", until we have an index within the actual seed data
            l = GetIndexForIndex(l, b);
        }

        var i = (int)l;
        return seed[i];
    }

    /// <summary>
    /// Get the index in the password for where to look up the c
    /// </summary>
    internal static long GetIndexForIndex(long index, int b)
    {
        (var sequenceN, var sequenceStartIndex) = GetSequenceForIndex(index, b);
        var indexForSequenceStartIndex = GetIndexForStep(sequenceN);
        var indexDelta = index - sequenceStartIndex;
        var indexIndex = indexForSequenceStartIndex - indexDelta;
        return indexIndex;
    }

    internal static long GetIndexForStep(long s)
    {
        var index = s * 2 - 2;
        return index;
    }

    /// <summary>
    /// Get the sequence number, and the first index in that sequence
    /// </summary>
    /// <param name="i">The value</param>
    /// <param name="b">The base length of the sequence</param>
    /// <returns>The index of value v in the sequence with base b</returns>
    internal static (long sequenceN, long sequenceStart) GetSequenceForIndex(long i, int b)
    {
        var nDouble = (1 + Math.Sqrt(1 + 8 * (i - b))) / 2;
        var n = (long)nDouble; // We can cast directly to long, since nDouble will always be positive
        var sequenceStart = b + n*(n - 1)/2;
        return (n, sequenceStart);
    }

    protected internal override string ParseInput(string inputItem)
    {
        return inputItem;
    }
}

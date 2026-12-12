using System.Runtime.InteropServices;

namespace AdventOfCode.Puzzles;

public class Puzzle11 : Puzzle<AccumulatorInstruction, long>
{
    private const int PuzzleId = 11;

    public Puzzle11() : base(PuzzleId) { }

    public Puzzle11(params IEnumerable<AccumulatorInstruction> inputEntries) : base(PuzzleId, inputEntries) { }

    public override long SolvePart1()
    {
        var acc = 2026L;
        foreach (var instruction in InputEntries)
        {
            acc = instruction.Execute(acc);
        }
        return acc;
    }

    public override long SolvePart2()
    {
        if (!IsRunningFromTest)
        {
            // Running with +/- 1M as the lower and upper limits yields
            // 0 as the result. Have tried increasing to 10M, but that
            // just results in memory exhaustion after a while...
            // Probably need a smarter approach here
            throw new NotImplementedException("Doesn't work with real input");
        }
        var idCount = 0L;

        // Just to make testing easier, since we know the values
        // for the example input for part two are limited in range
        long lowerLimit = IsRunningFromTest ? -1_000 : -1_000_000; // int.MinValue;
        long upperLimit = IsRunningFromTest ? 1_000 : 1_000_000; // int.MaxValue;

        var inputEntries = CollectionsMarshal.AsSpan(InputEntries);
        for (long id = lowerLimit; id <= upperLimit; id++)
        {
            // Using an ordinary IEnumerable<T>
            // var head = InputEntries.First();
            // var tail = InputEntries.Skip(1);

            // Using a ReadOnlySpan<T> to avoid allocating new iterators
            // ... but that still consumes about as much memory, so this is
            //     not the way to go either, it seems.
            var head = inputEntries[0];
            var tail = inputEntries[1..];

            var acc = head.ExecuteRecurse(id, tail);
            if (acc == 2026)
            {
                idCount++;
            }
        }

        return idCount;
    }

    protected internal override AccumulatorInstruction ParseInput(string inputItem)
    {
        return AccumulatorInstruction.Create(inputItem); ;
    }
}

public class AccumulatorInstruction(char instruction, long value, Func<long, bool>? condition)
{
    // A set of all input values processed by this accumulator
    public readonly Dictionary<long, long> Memory = [];

    public override string ToString()
    {
        var cond = condition == null ? "" : " if...";
        return $"{value} {instruction} acc{cond} (mem: {Memory.Count})";
    }

    /// <summary>
    /// Process the instruction of this single accumulator
    /// </summary>
    public long Execute(long currentValue)
    {
        return Calculate(currentValue);
    }

    /// <summary>
    /// Process the instructions of this and all the rest of the accumulators,
    /// returning what would be the final result of running all the instructions.
    /// </summary>
    public long ExecuteRecurse(long currentValue, IEnumerable<AccumulatorInstruction> instructions)
    {
        if (Memory.TryGetValue(currentValue, out var result))
        {
            return result;
        }

        var newValue = Calculate(currentValue);
        var next = instructions.FirstOrDefault();
        if (next == null)
        {
            Memory[currentValue] = newValue;
            return newValue;
        }

        result = next.ExecuteRecurse(newValue, instructions.Skip(1));
        Memory[currentValue] = result;
        return result;
    }

    /// <summary>
    /// Process the instructions of this and all the rest of the accumulators,
    /// returning what would be the final result of running all the instructions.
    /// </summary>
    public long ExecuteRecurse(long currentValue, ReadOnlySpan<AccumulatorInstruction> instructions)
    {
        if (Memory.TryGetValue(currentValue, out var result))
        {
            return result;
        }

        var newValue = Calculate(currentValue);
        if (instructions.Length == 0)
        {
            Memory[currentValue] = newValue;
            return newValue;
        }

        var next = instructions[0];
        result = next.ExecuteRecurse(newValue, instructions[1..]);
        Memory[currentValue] = result;
        return result;
    }

    private long Calculate(long currentValue)
    {
        if (condition != null && !condition(currentValue))
        {
            return currentValue;
        }

        var newValue = instruction == '+'
            ? value + currentValue
            : value - currentValue;
        return newValue;
    }

    public static AccumulatorInstruction Create(string input)
    {
        // acc = acc + 48 if acc < 460
        // acc = 1538 - acc
        // acc = 2109 - acc if acc > 1055
        // acc = acc + 513

        // Get rid of the initial "acc = "
        input = input.Split('=')[1].Trim();

        string? inputCondition = null;
        if (input.Contains("if"))
        {
            var parts = input.Split(" if acc ");
            input = parts[0];
            inputCondition = parts[1];
        }


        char instruction;
        long value;
        if (input.StartsWith("acc"))
        {
            instruction = '+';
            value = long.Parse(input.Split(" + ")[1]);
        }
        else
        {
            instruction = '-';
            value = long.Parse(input.Split(" - ")[0]);
        }

        Func<long, bool>? condition = null;
        if (inputCondition != null)
        {
            var conditionParts = inputCondition.Split(' ');
            var conditionComparator = long.Parse(conditionParts[1]);
            condition = conditionParts[0] == "<"
                ? (i => i < conditionComparator)
                : (i => i > conditionComparator);
        }

        var acc = new AccumulatorInstruction(instruction, value, condition);
        return acc;
    }
}

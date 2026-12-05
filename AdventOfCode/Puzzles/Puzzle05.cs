namespace AdventOfCode.Puzzles;

public class Puzzle05 : Puzzle<string, long>
{
    private const int PuzzleId = 05;

    public Puzzle05() : base(PuzzleId) { }

    public Puzzle05(params IEnumerable<string> inputEntries) : base(PuzzleId, inputEntries) { }

    public override long SolvePart1()
    {
        var possibleValues = new HashSet<long>();
        var microwave = new FancyMicrowave();
        var buttons = FancyButton.Parse(InputEntries[0]).ToArray();

        foreach (var bt1 in buttons)
        {
            microwave.PushSequence(bt1);
            possibleValues.Add(microwave.Value);

            foreach (var bt2 in buttons)
            {
                microwave.PushSequence(bt1, bt2);
                possibleValues.Add(microwave.Value);

                foreach (var bt3 in buttons)
                {
                    microwave.PushSequence(bt1, bt2, bt3);
                    possibleValues.Add(microwave.Value);
                }
            }
        }

        var sum = possibleValues.Sum();
        return sum;
    }

    readonly HashSet<long> _possibleValues = [0];
    readonly FancyMicrowave _microwave = new();
    FancyButton[] _buttons = [];

    public override long SolvePart2()
    {
        ThrowHardCodedResult(38828852, "45 second run time (in release mode!)");

        _buttons = FancyButton.Parse(InputEntries[0]).ToArray();

        var pushedButtons = _buttons.Select(b => new ButtonPush(b)).ToArray();
        foreach (var buttonPush in pushedButtons)
        {
            var value = _microwave.PushSequence(buttonPush.Button);
            _possibleValues.Add(value);
        }

        foreach (var buttonPush in pushedButtons)
        {
            PushNextButton(buttonPush);
        }

        var sum = _possibleValues.Sum();
        return sum;
    }

    private void PushNextButton(ButtonPush parentButtonPush)
    {
        var newValueAdded = false;

        var nextButtonPushes = _buttons.Select(b => new ButtonPush(b, parentButtonPush)).ToArray();
        foreach (var buttonPush in nextButtonPushes)
        {
            var sequence = buttonPush.GetSequence().ToArray();
            var value = _microwave.PushSequence(sequence);

            if (_possibleValues.Contains(value))
            {
                continue;
            }

            _possibleValues.Add(value);
            newValueAdded = true;
        }

        if (newValueAdded)
        {
            foreach (var buttonPush in nextButtonPushes)
            {
                PushNextButton(buttonPush);
            }
        }
    }

    protected internal override string ParseInput(string inputItem)
    {
        return inputItem;
    }

    public record ButtonPush(FancyButton Button, ButtonPush? Parent = null)
    {
        public override string ToString()
        {
            return $"{Button} (parent: {Parent})";
        }

        /// <summary>
        /// Get the sequence of button pushes leading up to (and including) this one
        /// </summary>
        public IEnumerable<FancyButton> GetSequence()
        {
            return GetReverseSequence().Reverse();
        }

        private IEnumerable<FancyButton> GetReverseSequence()
        {
            var buttonPush = this;
            do
            {
                yield return buttonPush.Button;
                buttonPush = buttonPush.Parent;
            } while (buttonPush != null);
        }
    }

    public class FancyMicrowave()
    {
        public long Value
        {
            get;
            set
            {
                // Safety feature: only allow up to four digits
                if (value < 10_000)
                {
                    field = value;
                }
            }
        }

        /// <summary>
        /// Reset the microwave, push a sequence of buttons, and return the final value
        /// </summary>
        public long PushSequence(params IEnumerable<FancyButton> buttons)
        {
            Reset();
            foreach (var button in buttons)
            {
                Push(button);
            }
            return Value;
        }

        public void Push(FancyButton button)
        {
            switch (button.Op)
            {
                case FancyOperation.Append:
                    Append(button.A!.Value);
                    break;
                case FancyOperation.Multiply:
                    Multiply(button.A!.Value);
                    break;
                case FancyOperation.Divide:
                    Divide(button.A!.Value);
                    break;
                case FancyOperation.Replace:
                    Replace(button.A!.Value, button.B!.Value);
                    break;
                case FancyOperation.Octal:
                    Octal();
                    break;
                case FancyOperation.Backspace:
                    Backspace();
                    break;
                default:
                    throw new Exception($"Unknown operation {button.Op}");
            }
        }

        public void Reset()
        {
            Value = 0;
        }

        private void Append(int a)
        {
            Value = Value == 0 ? a : long.Parse($"{Value}{a}");
        }

        private void Multiply(int a)
        {
            Value *= a;
        }

        private void Divide(int a)
        {
            Value /= a;
        }

        private void Replace(int a, int b)
        {
            var stringValue = Value.ToString();
            var replaced = stringValue
                .Select(c => long.Parse($"{c}") == a ? b.ToString()[0] : c);
            Value = replaced.ParseLong();
        }

        private void Octal()
        {
            var octal = Convert.ToString(Value, 8);
            Value = long.Parse(octal);
        }

        private void Backspace()
        {
            // Integer division by 10 will remove the last digit, and also leave
            // just zero in case of a single-digit value.
            Value /= 10;
        }
    }

    public record FancyButton(FancyOperation Op, int? A = null, int? B = null)
    {
        public override string ToString()
        {
            return $"{Op} {A} {B}".Trim();
        }

        /// <summary>
        /// Parse the input into a list of buttons
        /// </summary>
        public static IEnumerable<FancyButton> Parse(string input)
        {
            return input.Split(' ').Select(Create);
        }

        /// <summary>
        /// Create a single button from text input
        /// </summary>
        public static FancyButton Create(string input)
        {
            input = input.Trim();
            input = input.TrimStart('[');
            input = input.TrimEnd(']');

            if (input.Length == 1)
            {
                return new(FancyOperation.Append, int.Parse(input));
            }
            if (input.StartsWith('*'))
            {
                return new FancyButton(FancyOperation.Multiply, int.Parse(input[1..]));
            }
            if (input.StartsWith('/'))
            {
                return new FancyButton(FancyOperation.Divide, int.Parse(input[1..]));
            }
            if (input == "oct")
            {
                return new FancyButton(FancyOperation.Octal);
            }
            if (input == "bksp")
            {
                return new FancyButton(FancyOperation.Backspace);
            }
            return new FancyButton(FancyOperation.Replace, int.Parse(input[0..1]), int.Parse(input[3..]));
        }
    }

    public enum FancyOperation
    {
        /// <summary>
        /// [A]: Appends A to the displayed value (or replace, if the displayed value is 0)
        /// </summary>
        Append,
        /// <summary>
        /// [*A]: Multiplies the displayed value by A
        /// </summary>
        Multiply,
        /// <summary>
        /// [/A]: Divides the displayed value by A, rounded down
        /// </summary>
        Divide,
        /// <summary>
        /// [A->B]: Replaces all instances of A in the displayed value with B
        /// </summary>
        Replace,
        /// <summary>
        /// [oct]: Replaces the displayed value with the digits of its octal representation
        /// </summary>
        Octal,
        /// <summary>
        /// [bksp]: Removes the rightmost digit of the displayed value (or set to 0 if only one digit)
        /// </summary>
        Backspace
    }
}

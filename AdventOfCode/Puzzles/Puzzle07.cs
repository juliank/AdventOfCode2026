namespace AdventOfCode.Puzzles;

public class Puzzle07 : Puzzle<Puzzle07.Location, string>
{
    private const int PuzzleId = 07;

    public Puzzle07() : base(PuzzleId) { }

    public Puzzle07(params IEnumerable<Location> inputEntries) : base(PuzzleId, inputEntries) { }

    public override string SolvePart1()
    {
        foreach (var location in InputEntries)
        {
            Locations[location.Name] = location;
        }

        var shovel = Locations["SHOVEL"];
        var shovelLocation = shovel.GetLocation();
        return $"{shovelLocation.X},{shovelLocation.Y}";
    }

    public override string SolvePart2()
    {
        // throw new NotImplementedException();
        foreach (var location in InputEntries)
        {
            Locations[location.Name] = location;
        }

        // Also add all relative locations as the opposite
        foreach (var relativeLocation in InputEntries.Where(ie => ie.Type == LocationType.Relative))
        {
            if (Locations.ContainsKey(relativeLocation.A!))
            {
                // We already have this location in our dictionary, no need to add it again
                continue;
            }

            var xA = relativeLocation!.RelativeToA!.Value.X * -1;
            var yA = relativeLocation!.RelativeToA!.Value.Y * -1;
            var location = Location.CreateRelative(relativeLocation.A!, relativeLocation.Name, new Point(xA, yA));
            Locations[relativeLocation.A!] = location;
            // var a = Locations[A!];
            // var aLocation = a.GetLocation();
            // if (Type == LocationType.Relative)
            // {
            //     var x = aLocation.X + _relativeToA!.Value.X;
            //     var y = aLocation.Y + _relativeToA!.Value.Y;
                
            //     _location = new Point(x, y);
            //     return _location.Value;
            // }
        }

        var shovel = Locations["SHOVEL"];
        _ = shovel.GetLocation();
        // X is between VHMPWK and JKFRJW
        // NGSRPC is between JKFRJW and VHMPWK
        // NGSRPC is +94,+163 from WDMHW
        // var x = Locations["X"];
        var x = Locations["NGSRPC"];
        var xLocation = x.GetLocation();
        return $"{xLocation.X},{xLocation.Y}";
    }

    protected internal override Location ParseInput(string inputItem)
    {
        return Location.Create(inputItem);
    }

    private static readonly Dictionary<string, Location> Locations = [];

    public record Location(string Name, LocationType Type)
    {
        // The location of this point, when known
        private Point? _location;

        // Names of the first reference point (if any) for this point
        public string? A { get; private set; }
        
        // Names of the second reference point (if any) for this point
        public string? B { get; private set; }
        
        // If _a is given, this is the relative distance to _a
        public Point? RelativeToA { get; private set; }

        public Point GetLocation()
        {
            if (_location.HasValue)
            {
                return _location.Value;
            }

            var a = Locations[A!];
            var aLocation = a.GetLocation();
            if (Type == LocationType.Relative)
            {
                var x = aLocation.X + RelativeToA!.Value.X;
                var y = aLocation.Y + RelativeToA!.Value.Y;
                
                _location = new Point(x, y);
                return _location.Value;
            }
            else // LocationType.Between
            {
                var b = Locations[B!];
                var bLocation = b.GetLocation();

                var midX = (bLocation.X - aLocation.X) / 2;
                var midY = (bLocation.Y - aLocation.Y) / 2;
                var x = aLocation.X + midX;
                var y = aLocation.Y + midY;

                _location = new Point(x, y);
                return _location.Value;
            }
        }

        public static Location Create(string input)
        {
            // 2D locations, named by a unique sequence of capital letters,
            // described like so:
            // - X is at 123,456 => X is at coordinates 123,456.
            // - Y is -2,+8 from X => Y's is -2,+8 from location X
            // - Z is between X and Y =>  Z is exactly halfway between locations X and Y
            var inputParts = input.Split(' ');
            
            var name = inputParts[0];
            var type = inputParts[2] switch
            {
                "at" => LocationType.At,
                "between" => LocationType.Between,
                _ => LocationType.Relative
            };

            var location = new Location(name, type);
            if (type == LocationType.At)
            {
                // For AT location types, the exact coordinates is the last item of the input string
                var p = inputParts[^1].Split(',');
                location._location = new Point(int.Parse(p[0]), int.Parse(p[1]));
            }
            else if(type == LocationType.Relative)
            {
                // For RELATIVE location types, the name of the relative point is the last item of the input string
                location.A = inputParts[^1];
                // ... and the relative postion is the second item
                var p = inputParts[2].Split(',');
                location.RelativeToA = new Point(int.Parse(p[0]), int.Parse(p[1]));
            }
            else // LocationType.Between
            {
                // For BETWEEN location types, the two relative points are the last and third last items of the input string
                location.A = inputParts[^1];
                location.B = inputParts[^3];
            }

            return location;
        }

        public static Location CreateRelative(string name, string relativeTo, Point relation)
        {
            var location = new Location(name, LocationType.Relative)
            {
                A = relativeTo,
                RelativeToA = relation
            };
            return location;
        }
    }

    public enum LocationType
    {
        // A location given AT a specific point
        At,
        // A location RELATIVE TO another point
        Relative,
        // A location BETWEEN two points
        Between
    }
}

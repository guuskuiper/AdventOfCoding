namespace AdventOfCode.Year2026.Day09;

[DayInfo(2026, 09)]
public class Solution09 : SolutionAsync
{
    private const char Damaged = '.';
    private const char Obstructed = '#';
    private const char Vertical = '|';
    private const char Horizontal = '-';
    private const char CornerF = 'F';
    private const char Corner7 = '7';
    private const char CornerL = 'L';
    private const char CornerJ = 'J';

    public async Task<string> RunAsync()
    {
        string[] input = await this.ReadLinesAsync();
        string example = """
...#..
......
F...F.
L..7..
......
...#..
""";
        input = example.Split(Environment.NewLine);
        char[,] grid = input.ToGrid();
        Mainboard mainboard = new(grid);
        mainboard.Draw<Point>(s: mainboard);

        long totalTime = 0;
        int iter = 1;
        while(true)
        {
            Console.WriteLine($"Iteration {iter++}");
            SolveStep(mainboard);
            //mainboard.Draw<Point>(s: mainboard);
            long printTime = Time(mainboard);
            if(printTime == totalTime)
            {
                break;
            }
            totalTime = printTime;
            Console.WriteLine($"Time {totalTime}");
        }

        mainboard.Draw<Point>(s: mainboard);

        return totalTime + "\n";
    }

    private static long Time(Mainboard mainboard)
    {
        long timeSum = 0;
        for(int x = 0; x < mainboard.Width; x++)
        {
            for(int y = 0; y < mainboard.Height; y++)
            {
                Point pos = new(x, y);
                char c = mainboard[pos];

                int costs = c switch
                {
                    Vertical => 2,
                    Horizontal => 3,
                    CornerF => 5,
                    Corner7 => 7,
                    CornerL => 11,
                    CornerJ => 13,
                    _ => 0
                };
                if (costs == 0) 
                {
                    continue;
                }

                long time = (1 + y + 1000 * x) * costs;
                timeSum += time;
            }
        }

        return timeSum;
    }

    private static void SolveStep(Mainboard mainboard)
    {
        // Find all damages traces '.' that have exactly 2 possible neighbors
        for(int x = 0; x < mainboard.Width; x++)
        {
            for(int y = 0; y < mainboard.Height; y++)
            {
                Point pos = new(x, y);
                char c = mainboard[pos];
                if(c != Damaged)
                {
                    continue;
                }

                // bool twoN = mainboard.Neighbors(pos).Count() == 2;
                // if(twoN)
                // {
                //     mainboard[pos] = '2';
                // }
                (bool left, bool right, bool top, bool bottom) incoming = mainboard.NotObstructed(pos);
                char solve = incoming switch
                {
                    (true, true, false, false) => Horizontal,
                    (false, false, true, true) => Vertical,
                    (false, true, false, true) => CornerF,
                    (true, false, false, true) => Corner7,
                    (false, true, true, false) => CornerL,
                    (true, false, true, false) => CornerJ,
                    _ => Damaged
                };
                if(solve != Damaged)
                {
                    mainboard[pos] = solve;
                }
            }
        }

        // Next: find nodes with exactly >2 neighbors, where 2 are corners, where the corner point to the node, so we must connect those.
        for(int x = 0; x < mainboard.Width; x++)
        {
            for(int y = 0; y < mainboard.Height; y++)
            {
                Point pos = new(x, y);
                char c = mainboard[pos];
                if(c != Damaged)
                {
                    continue;
                }

                (bool left, bool right, bool top, bool bottom) incoming = mainboard.Incoming(pos);
                char solve = incoming switch
                {
                    (true, true, false, false) => Horizontal,
                    (false, false, true, true) => Vertical,
                    (false, true, false, true) => CornerF,
                    (true, false, false, true) => Corner7,
                    (false, true, true, false) => CornerL,
                    (true, false, true, false) => CornerJ,
                    _ => Damaged
                };
                if(solve != Damaged)
                {
                    mainboard[pos] = solve;
                }
            }
        }
    }

    private class Mainboard : IRectGrid<Point>, IValueGrid<char>, IStyle<Point>
    {
        private readonly char[,] _grid;

        public Mainboard(char[,] grid)
        {
            _grid = grid;
            Width = grid.Width();
            Height = grid.Heigth();
        }
        
        public int Width { get; }
        public int Height { get; }

        public char this[Point p]
        {
            get => _grid[p.X, p.Y];
            set => _grid[p.X, p.Y] = value;
        }

        public IEnumerable<Point> Neighbors(Point node)
        {
            foreach (var neighbor in SquareGrid.SquareNeightbors)
            {
                Point result = node + neighbor;

                if (InRange(result))
                {
                    if(IsObstruction(result)) continue;
                    yield return result;
                }
            }
        }

        public (bool left, bool right, bool top, bool bottom) NotObstructed(Point node)
        {
            bool left = CanContinue(node, Sizes.Left, x => x is CornerF or CornerL or Horizontal or Damaged);
            bool right = CanContinue(node, Sizes.Right, x => x is Corner7 or CornerJ or Horizontal or Damaged);
            bool top = CanContinue(node, Sizes.Up, x => x is Corner7 or CornerF or Vertical or Damaged);
            bool bottom = CanContinue(node, Sizes.Down, x => x is CornerL or CornerJ or Vertical or  Damaged);

            return (left, right, top, bottom);
        }

        private bool CanContinue(Point node, Size direction, Predicate<char> canContinue)
        {
            Point target = node + direction;

            if(!InRange(target))
            {
                return false;
            }

            char c = this[target];

            if(c == Obstructed)
            {
                return false;
            }

            return canContinue(c);
        }

        public (bool left, bool right, bool top, bool bottom) Incoming(Point node)
        {
            bool leftIncoming = IncomingFrom(node, Sizes.Left, x => x is CornerF or CornerL or Horizontal);
            bool rightIncoming = IncomingFrom(node, Sizes.Right, x => x is Corner7 or CornerJ or Horizontal);
            bool upIncoming = IncomingFrom(node, Sizes.Up, x => x is Corner7 or CornerF or Vertical);
            bool downIncoming = IncomingFrom(node, Sizes.Down, x => x is CornerL or CornerJ or Vertical);

            return (leftIncoming, rightIncoming, upIncoming, downIncoming);
        }

        private bool IncomingFrom(Point node, Size direction, Predicate<char> valid)
        {
            Point target = node + direction;

            if(!InRange(target) || IsObstruction(target))
            {
                return false;
            }

            char val = this[target];
            return valid(val);
        }

        private bool IsObstruction(Point p) => this[p] == Obstructed;

        private bool InRange(Point p) => p.X >= 0 && p.X < Width &&
                                         p.Y >= 0 && p.Y < Height;

        public string Format(Point p)
        {
            char c = this[p];
            return c switch
            {
                Vertical => "║",
                Horizontal => "═",
                CornerL => "╚",
                CornerJ => "╝",                        
                Corner7 => "╗",                        
                CornerF => "╔",
                Damaged => "·",
                Obstructed => "■",
                _ => throw new ArgumentOutOfRangeException()
            };
        }
    }
}    
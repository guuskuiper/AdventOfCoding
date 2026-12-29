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
        //input = example.Split(Environment.NewLine);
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


        bool progress = SolveTriple(mainboard);

        int iter2 = iter;
        while(progress)
        {
            Console.WriteLine($"Iteration2 {iter++}");
            bool loopProgress = false;
            loopProgress |= SolveStep(mainboard);
            loopProgress |= SolveTriple(mainboard);
            progress = loopProgress;
        }
        mainboard.Draw<Point>(s: mainboard);

        long printTimeB = Time(mainboard);

        return totalTime + "\n" + printTimeB;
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

    private static bool SolveTriple(Mainboard mainboard)
    {
        bool progress = false;

        // Idea find damaged nodes with 3 possible neighbors, so there are 2 options to solve.
        // Find out if 1 of those 2 options will result in a small loop (not the single main loop), based on thereshol loop size (width and/or height?).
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

                (bool left, bool right, bool top, bool bottom) incoming = mainboard.NotObstructed(pos);
                bool triple = incoming switch
                {
                    (false, true, true, true) => true,
                    (true, false, true, true) => true,
                    (true, true, false, true) => true,
                    (true, true, true, false) => true,
                    _ => false
                };

                if(!triple)
                {
                    continue;
                }

                // Not sure if we actually need this check.
                int damagedCount = mainboard.Neighbors(pos).Count(x => mainboard[x] == Damaged);
                if(damagedCount != 2)
                {
                    continue;
                }
                
                // Find 1 of 3 that is not damaged.
                (Point p, Size s)? start = null;
                if(incoming.left && mainboard[pos + Sizes.Left] != Damaged)
                {
                    start = (pos + Sizes.Left, Sizes.Left);
                }
                if(incoming.right && mainboard[pos + Sizes.Right] != Damaged)
                {
                    start = (pos + Sizes.Right, Sizes.Right);
                }
                if(incoming.top && mainboard[pos + Sizes.Up] != Damaged)
                {
                    start = (pos + Sizes.Up, Sizes.Up);
                }
                if(incoming.bottom && mainboard[pos + Sizes.Down] != Damaged)
                {
                    start = (pos + Sizes.Down, Sizes.Down);
                }

                if(start is null)
                {
                    continue;
                }

                // Use that to create a loop.
                Point end = mainboard.FollowLoop(pos, start.Value.s, out int loopLength, 140*10);
                // Check if that is also a neighbor of the current node.
                bool isNeighbor = mainboard.Neighbors(pos).Contains(end);
                if(!isNeighbor)
                {
                    continue;
                }
                //Console.WriteLine($"Found loop triple at {pos} ({loopLength}x)");

                // FOUND!! We should not only have 1 options left.
                // Update incoming, so we can generate the options based on that.
                bool notLeft = pos + Sizes.Left == end;
                bool notRight = pos + Sizes.Right == end;
                bool notUp = pos + Sizes.Up == end;
                bool notDown = pos + Sizes.Down == end;

                var solved = (incoming.left && !notLeft, 
                                incoming.right && !notRight, 
                                incoming.top && !notUp, 
                                incoming.bottom && !notDown);
                char solve = solved switch
                {
                    (true, true, false, false) => Horizontal,
                    (false, false, true, true) => Vertical,
                    (false, true, false, true) => CornerF,
                    (true, false, false, true) => Corner7,
                    (false, true, true, false) => CornerL,
                    (true, false, true, false) => CornerJ,
                    _ => throw new InvalidOperationException()
                };
                mainboard[pos] = solve;
                progress = true;
            }
        }

        return progress;
    }

    private static bool SolveStep(Mainboard mainboard)
    {
        bool progress = false;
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
                    progress = true;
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
                    progress = true;
                }
            }
        }

        return progress;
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

        public Point FollowLoop(Point start, Size direction, out int size, int maxSize = -1)
        {
            Point current = start + direction;
            Size currentDir = direction;

            int length = 0;
            if(maxSize == -1)
            {
                maxSize = Width;
            }

            while(length < maxSize)
            {
                (current, currentDir) = Next(current, currentDir);

                if(currentDir.IsEmpty)
                {
                    break;
                }
                length++;
            }

            size = length;

            return current;
        }

        private (Point, Size) Next(Point p, Size direction)
        {
            char c = this[p];

            Size n = c switch
            {
                Horizontal => direction == Sizes.Left ? Sizes.Left : Sizes.Right,
                Vertical => direction == Sizes.Up ? Sizes.Up : Sizes.Down,
                CornerF => direction == Sizes.Up ? Sizes.Right : Sizes.Down,
                Corner7 => direction == Sizes.Up ? Sizes.Left : Sizes.Down,
                CornerL => direction == Sizes.Down ? Sizes.Right : Sizes.Up,
                CornerJ => direction == Sizes.Down ? Sizes.Left : Sizes.Up,
                _ => Size.Empty,
            };
            Point next = p + n;

            return (next, n);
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
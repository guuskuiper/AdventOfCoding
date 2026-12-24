namespace AdventOfCode.Year2026.Day03;

[DayInfo(2026, 03)]
public class Solution03 : SolutionAsync
{
    public async Task<string> RunAsync()
    {
        string[] input = await this.ReadLinesAsync();

        string test = """
..#....
....#..
.#....#
...#...
#....#.
..#....
....#..
""";
        //input = test.Split(Environment.NewLine);

        char[,] grid = input.ToGrid();
        ForestGrid forestGrid = new(grid);

        int squares = 0;
        for(int x = 0; x < forestGrid.Width; x++)
        {
            for(int y = 0; y < forestGrid.Height; y++)
            {
                Point start = new(x, y);
                int maxSize = Math.Min(forestGrid.Width - x + 1, forestGrid.Height - y + 1);
                for(int s = 1; s <= maxSize; s++)
                {
                    if(forestGrid.IsSquare(start, s))
                    {
                        squares++;
                    }                    
                }
            }
        }

        int rotatedSquares = 0;
        for(int x = 0; x < forestGrid.Width; x++)
        {
            for(int y = 0; y < forestGrid.Height; y++)
            {
                Point start = new(x, y);
                int maxX = forestGrid.Width - x + 1;
                int maxY = forestGrid.Height - y + 1;
                
                for(int dx = 1; dx <= maxX; dx++)
                {
                    // skip y = 0, just add non-rotated square results.
                    for(int dy = 1; dy <= maxY; dy++)
                    {
                        // Do some out of grid checks.
                        if(y + dx + dy > forestGrid.Height)
                        {
                            break;
                        }

                        if(dy > x)
                        {
                            break;
                        }

                        if(forestGrid.IsRotatedSquare(start, dx, dy))
                        {
                            rotatedSquares++;
                        }                    
                    }
                }
            }
        }
        int rotatedTotal = squares + rotatedSquares;

        return squares + "\n" + rotatedTotal;
    }

    private class ForestGrid : IValueGrid<bool>
    {
        private readonly char[,] _grid;

        public ForestGrid(char[,] grid)
        {
            _grid = grid;
            Width = grid.Width();
            Height = grid.Heigth();
        }

        /// <summary>
        /// True when there is a tree
        /// </summary>
        /// <param name="p"></param>
        /// <returns></returns>
        public bool this[Point p] => InRange(p) && _grid[p.X, p.Y] == '#';

        public int Width { get; }
        public int Height { get; }

        public bool IsSquare(Point start, int size)
        {
            Span<Point> points =
            [
                start,
                new Point(start.X + size, start.Y),
                new Point(start.X, start.Y + size),
                new Point(start.X + size, start.Y + size),
            ];

            bool square = true;
            foreach(var pt in points)
            {
                if(!this[pt])
                {
                    square = false;
                    break;
                }
            }

            return square;
        }

        public bool IsRotatedSquare(Point start, int dx, int dy)
        {
            Span<Point> points =
            [
                start, // top
                new Point(start.X + dx, start.Y + dy), // right
                new Point(start.X + dx - dy, start.Y + dy + dx), // bottom
                new Point(start.X - dy, start.Y + dx), // left
            ];


            bool square = true;
            foreach(var pt in points)
            {
                if(!this[pt])
                {
                    square = false;
                    break;
                }
            }

            return square;
        }

        private bool InRange(Point p) => p.X >= 0 && p.X < Width &&
                                         p.Y >= 0 && p.Y < Height;
    }
}    
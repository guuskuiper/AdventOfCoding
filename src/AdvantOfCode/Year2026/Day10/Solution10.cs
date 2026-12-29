namespace AdventOfCode.Year2026.Day10;

[DayInfo(2026, 10)]
public class Solution10 : SolutionAsync
{
    public async Task<string> RunAsync()
    {
        string[] input = await this.ReadLinesAsync(StringSplitOptions.None);
        string example = """
###################
#@#...#@....#@....#
#.#.#.#.###.#.#####
#...#.#.#.#.#.#...#
#.#####.#.#.#.#.#.#
#....S#...#S#...#S#
###################

#########################
#@..#.#@....#@..#.#@....#
#.###.#.#####.#.#.#####.#
#.....#.#...#.#.#.#.#...#
#####.#.#.###.###.#.#.###
#....S#....S#....S#....S#
#########################

#########################
#@..#...#@....#.#@......#
#.#.#.#.#.#####.#.#.#####
#.#...#.#.#.....#.#.....#
#.#######.#.###.#.#####.#
#...#...#.#...#.#.#...#.#
#.#.#.###.###.#.#.###.#.#
#.#....S#.....#S#...#..S#
#########################

""";
        //input = example.Split(Environment.NewLine, StringSplitOptions.None);
        char[][,] grids = Parse(input);

        List<int> gridSteps = [];
        for (int i = 0; i < grids.Length; i++)
        {
            char[,] grid = grids[i];
            // draw.
            Console.WriteLine($"Grid {i}");
            //RectValueGrid<char> rectValueGrid = new(grid, SquareGrid.SquareNeightbors);
            CaveGrid caveGrid = new(grid);
            caveGrid.Draw<Point>(s: caveGrid);

            Point[] robots = [.. grid.Find('@')];

            int totalStep = 0;
            foreach(Point robot in robots)
            {
                Dictionary<Point, Point> distances = BFS.SearchToGoalFunc(caveGrid, robot, x => caveGrid[x] == 'S');
                Point endPoint = distances.Keys.First(x => caveGrid[x] == 'S');
                Point current = endPoint;

                int steps = 0;
                while (current != robot)
                {
                    current = distances[current];
                    steps++;
                }
                totalStep += steps;
                Console.WriteLine($"Grid {i}, Robot {robot} -> {steps} steps");
            }
            gridSteps.Add(totalStep);
        }

        long mult = gridSteps.Aggregate((long)1, (x, y) => x * y);

        return mult + "\n";
    }

    private class CaveGrid : IRectGrid<Point>, IStyle<Point>
    {
        private readonly char[,] _grid;

        public CaveGrid(char[,] grid)
        {
            _grid = grid;
            Width = _grid.Width();
            Height = _grid.Heigth();
        }

        public int Width { get; }
        public int Height { get; }
        
        public IEnumerable<Point> Neighbors(Point node)
        {
            foreach (var neighbor in SquareGrid.SquareNeightbors)
            {
                Point result = node + neighbor;

                if (InRange(result) && IsPassable(result))
                {
                    yield return result;
                }
            }
        }

        public char this[Point p]
        {
            get => _grid[p.X, p.Y];
            set => _grid[p.X, p.Y] = value;
        }

        private bool IsPassable(Point p) => this[p] is not '#';

        protected bool InRange(Point p) => p.X >= 0 && p.X < Width &&
                                           p.Y >= 0 && p.Y < Height;

        public string Format(Point p) => this[p].ToString();
    }

    private char[][,] Parse(string[] lines)
    {
        List<char[,]> grids = [];

        int start = 0;
        int lineIndex = 0;
        for(; lineIndex < lines.Length; lineIndex++)
        {
            string line = lines[lineIndex];
            if(string.IsNullOrEmpty(line))
            {
                char[,] grid = lines.AsSpan(start, lineIndex - start).ToArray().ToGrid();
                grids.Add(grid);
                start = lineIndex + 1;
            }
        }

        return [.. grids];
    }
}    
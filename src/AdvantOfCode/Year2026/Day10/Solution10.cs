using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;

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

        bool useAstar = true;
        char[][,] grids = Parse(input);

        List<int> gridSteps = [];
        for (int i = 0; i < grids.Length; i++)
        {
            char[,] grid = grids[i];
            //Console.WriteLine($"Grid {i}");
            CaveGrid caveGrid = new(grid);
            //caveGrid.Draw<Point>(s: caveGrid);

            Point[] robots = [.. grid.Find('@').OrderBy(p => p.X)];
            Point[] goals = [.. grid.Find('S').OrderBy(p => p.X)];

            int totalStep = 0;
            for (int r = 0; r < robots.Length; r++)
            {
                Point robot = robots[r];
                Point goal = goals[r];
                int steps = -1;
                if(useAstar)
                {
                    (Dictionary<Point, Point> ds, Dictionary<Point, int> costs) = AStar.SearchFrom(caveGrid, robot, goal, AStar.DistanceManhattan);
                    steps = costs[goal];
                }
                else
                {
                    Dictionary<Point, Point> distances = BFS.SearchToGoalFunc(caveGrid, robot, x => caveGrid[x] == 'S');
                    Point endPoint = distances.Keys.First(x => caveGrid[x] == 'S');
                    steps = PathLength(distances, endPoint, robot);
                }
                totalStep += steps;
                //Console.WriteLine($"Grid {i}, Robot {robot} -> {steps} steps");
            }
            gridSteps.Add(totalStep);
        }

        long mult = gridSteps.Aggregate((long)1, (x, y) => x * y);

        List<int> gridSteps2 = [];
        for (int i = 0; i < grids.Length; i++)
        {
            long startTimestamp = Stopwatch.GetTimestamp();

            char[,] grid = grids[i];
            //Console.WriteLine($"Grid {i}");
            CaveBroadcastGrid caveGrid = new(grid);

            Point[] robots = [.. grid.Find('@').OrderBy(p => p.X)];
            Point[] goals = [.. grid.Find('S').OrderBy(p => p.X)];

            int steps = -1;
            if(useAstar)
            {
                (var ds, var cs) = AStar.SearchFrom(caveGrid, 
                    robots, 
                    goals, 
                    c => caveGrid.AllAt(c, 'S'), 
                    CaveBroadcastGrid.MaxDistanceManhattanArray, 
                    ArraySequenceEqualityComparer<Point>.Instance);

                steps = cs[goals];
            }
            else
            {
                Dictionary<Point[], Point[]> distances = BFS.SearchToGoalFunc(caveGrid, 
                    robots, 
                    xs => caveGrid.AllAt(xs, 'S'), 
                    ArraySequenceEqualityComparer<Point>.Instance);

                Point[] endPoint = distances.Keys.First(x => caveGrid.AllAt(x, 'S'));
                steps = PathLength(distances, endPoint, robots, ArraySequenceEqualityComparer<Point>.Instance);
            }
            gridSteps2.Add(steps);

            TimeSpan elapsed = Stopwatch.GetElapsedTime(startTimestamp);
            //Console.WriteLine($"Grid {i} -> {steps} steps (in {elapsed})");
        }

        long mult2 = gridSteps2.Aggregate((long)1, (x, y) => x * y);

        return mult + "\n" + mult2;
    }

    private static int PathLength<T>(Dictionary<T,T> distances, T endPoint, T startPoint, IEqualityComparer<T>? comparer = null)
        where T : notnull
    {
        comparer ??= EqualityComparer<T>.Default;
        T current = endPoint;

        int steps = 0;
        while (!comparer.Equals(current, startPoint))
        {
            current = distances[current];
            steps++;
        }
        return steps;
    }

    private class ArraySequenceEqualityComparer<T> : IEqualityComparer<T[]>
    {
        public static readonly ArraySequenceEqualityComparer<T> Instance = new();

        public bool Equals(T[]? x, T[]? y) => ReferenceEquals(x, y) 
            || (x is not null && y is not null && x.SequenceEqual(y));

        public int GetHashCode([DisallowNull] T[] obj)
        {
            HashCode hash = new ();

            foreach (var item in obj)
            {
                hash.Add(item);
            }

            return hash.ToHashCode();
        }
    }

    private class CaveBroadcastGrid : IRectGrid<Point[]>, IWeightedGraph<Point[], int>
    {
        private readonly char[,] _grid;

        public CaveBroadcastGrid(char[,] grid)
        {
            _grid = grid;
            Width = _grid.Width();
            Height = _grid.Heigth();
        }

        public int Width { get; }
        public int Height { get; }

        public IEnumerable<Point[]> Neighbors(Point[] node)
        {
            foreach (var neighbor in SquareGrid.SquareNeightbors)
            {
                Point[] newNode = new Point[node.Length];

                for (int i = 0; i < node.Length; i++)
                {
                    Point pt = node[i];
                    Point result = pt + neighbor;
                    newNode[i] = InRange(result) && IsPassable(result) ? result : pt;
                }

                if(newNode.SequenceEqual(node))
                {
                    // Skip when none of the robots changes position.
                    continue;
                }

                yield return newNode;
            }
        }

        public char this[Point p] => _grid[p.X, p.Y];

        public bool AllAt(Point[] node, char c) => node.All(x => this[x] == c);

        private bool IsPassable(Point p) => this[p] is not '#';

        protected bool InRange(Point p) => p.X >= 0 && p.X < Width &&
                                           p.Y >= 0 && p.Y < Height;

        public string Format(Point p) => this[p].ToString();

        public static int MaxDistanceManhattanArray(Point[] a, Point[] b) 
            => a.Zip(b).Max(ps => AStar.DistanceManhattan(ps.First, ps.Second));

        // All Neighbors are always 1 distance away from the current node.
        public int Cost(Point[] a, Point[] b) => 1;
    }

    private class CaveGrid : IRectGrid<Point>, IStyle<Point>, IWeightedGraph<Point, int>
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
        }

        private bool IsPassable(Point p) => this[p] is not '#';

        protected bool InRange(Point p) => p.X >= 0 && p.X < Width &&
                                           p.Y >= 0 && p.Y < Height;

        public string Format(Point p) => this[p].ToString();

        public int Cost(Point a, Point b) => AStar.DistanceManhattan(a, b);
    }

    private static char[][,] Parse(string[] lines)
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

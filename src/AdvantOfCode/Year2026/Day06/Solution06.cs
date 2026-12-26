using System.Diagnostics;

namespace AdventOfCode.Year2026.Day06;

[DayInfo(2026, 06)]
public class Solution06 : SolutionAsync
{
    public async Task<string> RunAsync()
    {
        string[] input = await this.ReadLinesAsync();
        Wiring[] wirings = Parse(input);

        // Connections per ID.
        Dictionary<int, List<int>> connections = [];

        foreach(var wires in wirings)
        {
            List<int> list = connections.GetOrCreate(wires.Id);
            foreach(var wire in wires.Connections)
            {
                List<int> listTarget = connections.GetOrCreate(wire);
                listTarget.Add(wires.Id);
                list.Add(wire);
            }
        }

        // foreach(var c in connections.OrderByDescending(x => x.Value.Count))
        // {
        //     Console.WriteLine($"{c.Key} - {string.Join(",", c.Value)}");
        // }

        Dictionary<int, Wiring> wiringDict = connections
            .ToDictionary(x => x.Key, x => new Wiring(x.Key, x.Value.ToArray()));
        IEnumerable<IGrouping<int, Wiring>> groups = connections
            .Select(x => new Wiring(x.Key, x.Value.ToArray()))
            .GroupBy(x => x.Connections.Length);
        foreach(var g in groups)
        {
            //Console.WriteLine($"{g.Key}, {g.Count()}x");
        }

        IGrouping<int, Wiring> corners = groups.First(x => x.Key == 2);
        IGrouping<int, Wiring> edges = groups.First(x => x.Key == 3);
        IGrouping<int, Wiring> inner = groups.First(x => x.Key == 4);

        Wiring[] cornerNodes = [.. corners];
        Dictionary<int, Wiring> cornerDict = cornerNodes.ToDictionary(x => x.Id, x => x);
        Wiring[] edgeNodes = [.. edges];
        Dictionary<int, Wiring> edgeDict = edgeNodes.ToDictionary(x => x.Id, x => x);
        Wiring[] innerNodes = [.. inner];
        Dictionary<int, Wiring> innerDict = innerNodes.ToDictionary(x => x.Id, x => x);

        // Pick one, doesnt matter which (for part 1)
        Wiring start = cornerNodes[0];
        // Can be swapped, rotation doesnt matter.
        int rowNode = start.Connections[0];
        int colNode = start.Connections[1];

        // First column
        List<int> col = [start.Id];
        {
            col.Add(colNode);

            Wiring current = start;
            Wiring previous = current;
            current = wiringDict[colNode];

            Wiring? next;
            while((next = GetNextEdge(current, previous.Id, edgeDict)) is not null)
            {
                col.Add(next.Id);

                previous = current;
                current = next;
            }

            // Add corner
            Wiring? corner = GetNextEdge(current, previous.Id, cornerDict);
            ArgumentNullException.ThrowIfNull(corner);
            col.Add(corner.Id);
        }

        // Top row
        List<List<int>> rows = [];
        {
            List<int> row = [start.Id];
            rows.Add(row);

            Wiring current = start;
            row.Add(rowNode);

            Wiring previous = current;
            current = wiringDict[rowNode];

            Wiring? next;
            while((next = GetNextEdge(current, previous.Id, edgeDict)) is not null)
            {
                row.Add(next.Id);

                previous = current;
                current = next;
            }

            // Add corner
            Wiring? corner = GetNextEdge(current, previous.Id, cornerDict);
            ArgumentNullException.ThrowIfNull(corner);
            row.Add(corner.Id);
        }

        // Middle rows
        for(int r = 1; r < (col.Count - 1); r++)
        {
            List<int> prevRow = rows[r - 1];

            Wiring current = wiringDict[col[r]];
            List<int> row = [current.Id];
            rows.Add(row);

            while(row.Count < prevRow.Count)
            {
                int aboveId = prevRow[row.Count];
                int notAboveId = prevRow[row.Count - 1];

                Wiring? next;
                while((next = GetNextInnerEdge(current, notAboveId, aboveId, innerDict)) is not null)
                {
                    row.Add(next.Id);

                    aboveId = prevRow[row.Count];
                    notAboveId = prevRow[row.Count - 1];
                    current = next;
                }

                Wiring? end = GetNextInnerEdge(current, -1, aboveId, edgeDict);
                ArgumentNullException.ThrowIfNull(end);
                row.Add(end.Id);

            }
        }

        // Last row
        {
            int cornerId = col[col.Count -1];
            List<int> row = [cornerId];

            rows.Add(row);

            Wiring current = wiringDict[cornerId];

            // Next must not be previous.Id
            Wiring previous = wiringDict[col[col.Count - 2]];

            Wiring? next;
            while((next = GetNextEdge(current, previous.Id, edgeDict)) is not null)
            {
                row.Add(next.Id);

                previous = current;
                current = next;
            }

            // Add corner
            Wiring? corner = GetNextEdge(current, previous.Id, cornerDict);
            ArgumentNullException.ThrowIfNull(corner);
            row.Add(corner.Id);
        }

        if(false)
        {
            foreach(var row in rows)
            {
                Console.WriteLine($"{string.Join("--", row.Select(x => x.ToString().PadLeft(4)))}");
            }
        }
        List<int> middleRow = rows[rows.Count / 2];
        int middleId = middleRow[middleRow.Count / 2];

        // For the given input only flipping the order of the rows is required to allign the coordinates.
        List<List<int>> flippedRows = [.. rows];
        flippedRows.Reverse();

        string coordinate;
        {
            FindId(flippedRows, 1, out int oneX, out int oneY);
            //Console.WriteLine($"1 @ ({oneX},{oneY})");
            FindId(flippedRows, 2, out int twoX, out int twoY);
            //Console.WriteLine($"2 @ ({twoX},{twoY})");
            FindId(flippedRows, 3, out int threeX, out int threeY);
            //Console.WriteLine($"3 @ ({threeX},{threeY})");
            FindId(flippedRows, 2026, out int yearX, out int yearY);
            //Console.WriteLine($"2026 @ ({yearX},{yearY})");

            int offsetX = 47 - oneX;
            int offsetY = 30 - oneY;

            coordinate = $"{yearX + offsetX},{yearY + offsetY}";
        }

        return middleId + "\n" + coordinate;
    }

    private record Wiring(int Id, int[] Connections);

    private static Wiring[] Parse(string[] input)
    {
        Wiring[] result = new Wiring[input.Length];

        for(int i = 0; i < input.Length; i++)
        {
            LineReader reader = new(input[i]);
            int id = reader.ReadInt();
            reader.ReadChar('-');
            List<int> connections = [];
            do
            {
                int connection = reader.ReadInt();
                connections.Add(connection);
                if(!reader.IsDone)
                {
                    reader.ReadChar(',');
                }
            } while(!reader.IsDone);
            result[i] = new Wiring(id, [.. connections]);
        }

        return result;
    }

    private Wiring? GetNextEdge(Wiring current, int notId, Dictionary<int, Wiring> edges)
    {
        foreach(var connection in current.Connections)
        {
            if(connection == notId)
            {
                continue;
            }

            if(edges.TryGetValue(connection, out Wiring? next))
            {
                return next;
            }
        }

        return null;
    }

    private Wiring? GetNextInnerEdge(Wiring current, int notId, int aboveId, Dictionary<int, Wiring> edges)
    {
        foreach(var connection in current.Connections)
        {
            if(edges.TryGetValue(connection, out Wiring? next))
            {
                if(next.Id == notId)
                {
                    continue;
                }
                // Check if connected to "aboveId"
                // Are 2 connected to current and above, make sure the pick the correct one.
                if(next.Connections.Contains(aboveId))
                {
                    return next;
                }
                else
                {
                    continue;
                }
            }
        }

        return null;
    }

    private static bool FindId(List<List<int>> grid, int id, out int idX, out int idY)
    {
        for(int y = 0; y < grid.Count; y++)
        {
            List<int> row = grid[y];
            for(int x = 0; x < row.Count; x++)
            {
                if(row[x] == id)
                {
                    idX = x;
                    idY = y;
                    return true;
                }
            }
        }

        idX = -1;
        idY = -1;
        return false;
    }
}    
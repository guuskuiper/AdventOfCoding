namespace AdventOfCode.Year2026.Day01;

[DayInfo(2026, 01)]
public class Solution01 : SolutionAsync
{
    private record Group(int Id, long Count);

    public async Task<string> RunAsync()
    {
        string[] input = await this.ReadLinesAsync();
        Group[] groups = ParseInput(input);

        Group[] maxGroups = groups
            .OrderByDescending(x => x.Count)
            .Take(3)
            .ToArray();
        long mult = Mult(maxGroups);
        
        Group[] minGroups = groups
            .OrderBy(x => x.Count)
            .Take(3)
            .ToArray();
        long multMin = Mult(minGroups);

        return mult.ToString() + "\n" + multMin.ToString();
    }

    private Group[] ParseInput(string[] input) => input.Select(int.Parse)
            .GroupBy(x => x)
            .Select(x => new Group(x.Key, x.Count()))
            .ToArray();

    private static long Mult(Group[] groups) => groups
        .Select(x => x.Id)
        .Aggregate(1, (x, y) => x * y);
}    
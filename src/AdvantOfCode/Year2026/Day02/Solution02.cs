namespace AdventOfCode.Year2026.Day02;

[DayInfo(2026, 02)]
public class Solution02 : SolutionAsync
{
    public async Task<string> RunAsync()
    {
        string[] input = await this.ReadLinesAsync();
        string program = input[0];

        long totalDistance = TotalDistance(program);

        string rearranged = Rearrange(program);
        long totalMaxDistance = TotalDistance(rearranged);

        return totalDistance.ToString() + "\n" + totalMaxDistance.ToString();
    }

    private static long TotalDistance(string program)
    {
        char current = 'r';
        long totalDistance = 0;
        foreach(var target in program)
        {
            totalDistance += Distance(current, target);
            current = target;
        }

        return totalDistance;
    }

    private static int Distance(char cur, char target)
    {
        if(cur == target)
        {
            return 6;
        }

        int count = 0;
        do
        {
            cur = Next(cur);
            count++;
        }
        while(cur != target);

        return count;
    }

    private static char Next(char cur) => cur switch
    {
        'r' => 'o',
        'o' => 'y',
        'y' => 'g',
        'g' => 'b',
        'b' => 'v',
        'v' => 'r',
        _ => throw new ArgumentOutOfRangeException(nameof(cur), $"Invalid input {cur}")
    };

    private static string Rearrange(string program) => new([.. program
        .Select(ToColorByte)
        .OrderDescending()
        .Select(ToColorChar)]);

    private static byte ToColorByte(char c) => c switch
    {
        'o' => 1,
        'y' => 2,
        'g' => 3,
        'b' => 4,
        'v' => 5,
        'r' => 6,
        _ => throw new ArgumentOutOfRangeException(nameof(c), $"Invalid input {c}")
    };

    private static char ToColorChar(byte b) => b switch
    {
         1 => 'o',
         2 => 'y',
         3 => 'g',
         4 => 'b',
         5 => 'v',
         6 => 'r',
        _ => throw new ArgumentOutOfRangeException(nameof(b), $"Invalid input {b}")
    };
}    
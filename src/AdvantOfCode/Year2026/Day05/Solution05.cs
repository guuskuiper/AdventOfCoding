namespace AdventOfCode.Year2026.Day05;

[DayInfo(2026, 05)]
public class Solution05 : SolutionAsync
{
    public async Task<string> RunAsync()
    {
        string[] input = await this.ReadLinesAsync();
        string[] buttonText = input[0].Split(" ");
        Button[] buttons = [.. buttonText.Select(ParseButton)];

        long start = 0;
        return "1" + "\n";
    }

    private record Button(string Text, Func<long, long> Operation);

    private Button ParseButton(string text)
    {
        ReadOnlySpan<char> trimmed = text.AsSpan(1, text.Length - 2);

        Func<long, long> method = trimmed switch
        {
            [char n] => x => x == 0 ? n - '0' : x * 10 + (n - '0'),
            ['*', char n] => x => x == 0 ? n - '0' : x * (n - '0'),
            ['/', char n] => x => x == 0 ? n - '0' : x / (n - '0'),
            [char n, '-', '>', char nn] => x => x, // FIXME
            "oct" => x => x, // FIXME
            "bksp" => x => x / 10, // FIXME
            _ => throw new NotImplementedException(),
        };
        return new Button(text, method);
    }
}    
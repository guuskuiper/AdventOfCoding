namespace AdventOfCode.Year2026.Day05;

[DayInfo(2026, 05)]
public class Solution05 : SolutionAsync
{
    public async Task<string> RunAsync()
    {
        string[] input = await this.ReadLinesAsync();
        //input = ["[9] [*9] [/2] [1->9] [oct] [bksp]"];
        string[] buttonText = input[0].Split(" ");
        Button[] buttons = [.. buttonText.Select(ParseButton)];

        HashSet<long> combinations = [];
        for(int i = 0; i <= 3; i++)
        {
            if(i == 0)
            {
                combinations.Add(0);
                continue;
            }

            foreach(var comb in buttons.CombinationsWithRepetition(i))
            {
                long start = 0;
                foreach(Button b in comb)
                {
                    start = b.Operation(start);
                }
                //System.Console.WriteLine($"{start}: {string.Join("", comb.Select(x => x.Text))}");
                combinations.Add(start);
            }
        }

        long sum = combinations.Sum();

        return sum.ToString() + "\n";
    }

    private record Button(string Text, Func<long, long> Operation);

    private Button ParseButton(string text)
    {
        ReadOnlySpan<char> trimmed = text.AsSpan(1, text.Length - 2);

        Func<long, long> method = trimmed switch
        {
            [char n] => x => Append(x, Parse(n)),
            ['*', char n] => x => Mult(x, Parse(n)),
            ['/', char n] => x => Div(x, Parse(n)),
            [char a, '-', '>', char b] => x => Replace(x, a, b),
            "oct" => x => Oct(x),
            "bksp" => x => Div(x, 10),
            _ => throw new NotImplementedException(),
        };
        return new Button(text, method);
    }

    private static long Parse(char c) => c - '0';

    private static long Append(long a, long b) => a * 10 + b;
    private static long Mult(long a, long b) => a * b;
    private static long Div(long a, long b) => a / b;
    
    private static long Replace(long a, char b, char c)
    {
        long from = Parse(b);
        long to = Parse(c);

        long selector = 1;
        long result = 0;
        long remainder = a;
        do
        {
            long current = remainder % 10;

            long toAdd = current == from ? to : current;
            result += Mult(selector, toAdd); 
            
            selector = Mult(selector, 10);
            remainder = remainder / 10;
        } while (remainder > 0);
        
        return result;
    }

    private static long Oct(long a)
    {
        long result = 0;
        long remainder = a;

        long selector = 1;
        while(remainder > 0)
        {
            long quotient = Math.DivRem(remainder, 8, out long current);

            result += current * selector;

            remainder = quotient;
            selector *= 10;
        }

        return result;  
    }
}    
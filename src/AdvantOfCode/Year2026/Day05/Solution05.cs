using System.Collections.ObjectModel;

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

        HashSet<long> numbers = [with(10_000), 0];
        ReadOnlySet<long> toProcess = [0];
        while(toProcess.Count > 0)
        {
            HashSet<long> newNumbers = [];
            foreach(long n in toProcess)
            {
                foreach(var button in buttons)
                {
                    long result = button.Operation(n);
                    if (result >= 10_000)
                    {
                        continue;
                    }

                    bool newNumber = numbers.Add(result);
                    if (newNumber)
                    {
                        newNumbers.Add(result);
                    }
                }
            }
            toProcess = newNumbers.AsReadOnly();
            //Console.WriteLine($"Iteration: new {toProcess.Count} - total {numbers.Count}");
        }

        long sumAll = numbers.Sum();

        return sum.ToString() + "\n" + sumAll.ToString();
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
            "oct" => Oct,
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
        long remainingDigits = a;
        do
        {
            remainingDigits = Math.DivRem(remainingDigits, 10, out long currentDigit);
            long toAdd = currentDigit == from ? to : currentDigit;
            result += selector * toAdd; 
            selector *= 10;
        } while (remainingDigits > 0);
        
        return result;
    }

    private static long Oct(long a)
    {
        long result = 0;
        long remaining = a;

        long selector = 1;
        while(remaining > 0)
        {
            remaining = Math.DivRem(remaining, 8, out long currentBase8Rev);
            result += currentBase8Rev * selector;
            selector *= 10;
        }

        return result;  
    }
}    
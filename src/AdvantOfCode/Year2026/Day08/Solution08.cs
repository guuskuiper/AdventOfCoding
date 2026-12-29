using System.Security.Cryptography.X509Certificates;

namespace AdventOfCode.Year2026.Day08;

[DayInfo(2026, 08)]
public class Solution08 : SolutionAsync
{
    public async Task<string> RunAsync()
    {
        string[] input = await this.ReadLinesAsync();
        string example = """
Seed: abcde
Password start: 60
Password length: 8
""";
        //input = example.Split(Environment.NewLine);
        PasswordInfo passwordInfo = Parse(input);

        // TODO: how much buffer to we need?
        int max = 5320;
        long maxSize = Sum(max+1);
        Span<char> buffer = new char[maxSize];
        //Span<char> buffer = new char[passwordInfo.Start + passwordInfo.Length + 150];
        int size = 0;
        passwordInfo.Seed.CopyTo(buffer);
        size += passwordInfo.Seed.Length;

        for(int i = 1; i <= max;i++)
        {
            // if(size >= passwordInfo.Start + passwordInfo.Length)
            // {
            //     break;
            // }

            ReadOnlySpan<char> from = buffer.Slice(i - 1, i);
            Span<char> target = buffer.Slice(size, i);

            //Console.WriteLine($"Create {i}: [{i-1},{i}x] => [{size}, {i}x]");

            CopyToReverse(target, from);
            size += from.Length;

            if(i <= 11)
            {
                Console.WriteLine($"{i:D4}: ({size:D8}x) {buffer[..size]}");
            }
            else if(i >= (max - 2))
            {
                //Console.WriteLine($"{i:D4}: ({size:D8}x) ...+{target}");
            }
        }

        ReadOnlySpan<char> password = buffer.Slice(passwordInfo.Start - 1, passwordInfo.Length);

        string resultPart2 = "";
        {
            //14142135
            //ReadOnlySpan<char> sbuffer = GetBin(14142135, passwordInfo, buffer);
            long targetStart = passwordInfo.Start + 100000000000000;
            int bin = GetBinNumber(targetStart, passwordInfo);
            int binOffset = GetBinOffset(targetStart, passwordInfo, bin);
            ReadOnlySpan<char> sbuffer = GetBin(bin, passwordInfo, buffer);
            ReadOnlySpan<char> result = sbuffer.Slice(binOffset, passwordInfo.Length);

            resultPart2 = result.ToString();
        }

        return password.ToString() + "\n" + resultPart2;
    }

    private static ReadOnlySpan<char> GetBin(int size, PasswordInfo info, ReadOnlySpan<char> buffer)
    {
        Span<char> data = new char[size];
        int fillSize = 0;

        int startLetter = size;
        int length = size;

        if((startLetter + length) < buffer.Length)
        {
            // Easy case :)
            buffer.Slice(startLetter - 1, length).CopyTo(data);
        }
        else
        {
            // Recurse
            while(fillSize < size)
            {
                int currentLetter = startLetter + fillSize;
                int bin = GetBinNumber(currentLetter, info);
                int offset = GetBinOffset(currentLetter, info, bin);
                ReadOnlySpan<char> subData = GetBin(bin, info, buffer);
                int sz = (int)Math.Min(bin - offset, data.Length - fillSize);
                subData.Slice(offset, sz).CopyTo(data.Slice(fillSize, sz));
                fillSize += sz;
            }

        }

        data.Reverse();

        return data;
    }

    /// <summary>
    /// Location starts at 1, the N'th letter in the generated extended seed.
    /// </summary>
    /// <param name="location"></param>
    /// <param name="info"></param>
    /// <returns></returns>
    private static int GetBinNumber(long location, PasswordInfo info)
    {
        long index = location - info.Seed.Length;
        if(index < 1 )
        {
            // Part of the seed.
            return 0;
        }
        double inverseSum = InverseSum(index);
        return (int)Math.Ceiling(inverseSum);
    }

    private static int GetBinOffset(long location, PasswordInfo info, int bin)
    {
        // bin 2 [7-8]
        // location 7, in bin 2 -> offset 0
        // location 8, in bin 2 -> offset 1
        // sum(2)+5 = 8

        long sum = Sum(bin) + info.Seed.Length;
        long offset = location - sum + bin - 1;
        if(offset < 0 || offset >= bin)
        {
            throw new ArgumentOutOfRangeException(nameof(location));
        }
        return (int)offset;
    }

    /// <summary>
    /// Sum = n * (n + 1) / 2
    /// </summary>
    /// <param name="upto"></param>
    /// <returns></returns>
    private static long Sum(long upto) => upto * (upto + 1) / 2;

    /// <summary>
    /// Sum = S = n * (n + 1) / 2
    /// n^2 + n - 2*S = 0
    /// n = (-1 + Sqrt(1 + 8*S))/2
    /// </summary>
    /// <param name="sum"></param>
    /// <returns></returns>
    private static double InverseSum(long sum) => (-1 + Math.Sqrt(1 + 8 * sum)) / 2;

    private static void CopyToReverse(Span<char> target, ReadOnlySpan<char> source)
    {
        ArgumentOutOfRangeException.ThrowIfNotEqual(target.Length, source.Length);

        source.CopyTo(target);
        target.Reverse();
    }

    private record PasswordInfo(string Seed, int Start, int Length);

    private PasswordInfo Parse(string[] lines)
    {
        string seed; 
        {
            LineReader reader = new(lines[0]);
            reader.ReadChars("Seed: ");
            seed = reader.ReadLetters().ToString();
        }

        int start;
        {
            LineReader reader = new(lines[1]);
            reader.ReadChars("Password start: ");
            start = reader.ReadInt();
        }

        int length;
        {
            LineReader reader = new(lines[2]);
            reader.ReadChars("Password length: ");
            length = reader.ReadInt();
        }

        return new PasswordInfo(seed, start, length);
    }
}    
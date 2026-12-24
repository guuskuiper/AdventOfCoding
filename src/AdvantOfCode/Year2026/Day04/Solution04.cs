using System.Reflection.Emit;

namespace AdventOfCode.Year2026.Day04;

[DayInfo(2026, 04)]
public class Solution04 : SolutionAsync
{
    public async Task<string> RunAsync()
    {
        string[] input = await this.ReadLinesAsync();

        string test = """
rro??
?g
?g???
??r?????
??g?
??
yy?v?o
???v
b?g??
?y??v?or
????r?o
??
?????
?r??v?r
""";
        //input = test.Split(Environment.NewLine);

        int total = 0;
        foreach(var code in input)
        {
            int minSize = 0;
            for(int s = 1; s <= code.Length ; s++)
            {
                bool canFill = CanFill(code, s);
                if(canFill)
                {
                    minSize = s;
                    break;
                }
            }
            total += minSize;
        }

        string totalBarcode = string.Join("", input);
        int totalSingleBarcode = 0;
        for(int s = 1; s <= totalBarcode.Length ; s++)
        {
            bool canFill = CanFill(totalBarcode, s);
            if(canFill)
            {
                totalSingleBarcode = s;
                break;
            }
        }

        return total + "\n" + totalSingleBarcode;
    }

    private static bool CanFill(string barcode, int length)
    {
        if(length >= barcode.Length)
        {
            // Ok, but not short.
            return true;
        }

        bool isValid = true;
        outer: for(int i = 0; i < length; i++)
        {
            char expected = barcode[i];

            // Check that this char can be repeated.
            for(int r = i + length; r < barcode.Length; r += length)
            {
                char current = barcode[r];
                
                if(current == '?')
                {
                    continue;
                }
                else if(expected == '?')
                {
                    expected = current;
                    continue;
                }
                else if(expected != current)
                {
                    isValid = false;
                    break outer;
                }
            }
        }

        return isValid;
    }
}    
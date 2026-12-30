namespace AdventOfCode.Year2026.Day11;

[DayInfo(2026, 11)]
public class Solution11 : SolutionAsync
{
    public async Task<string> RunAsync()
    {
        string[] input = await this.ReadLinesAsync();
        Instruction[] instructions = [.. input.Select(Parse)];

        long acc = 2026;

        foreach(Instruction instruction in instructions)
        {
            acc = instruction.Execute(acc);
        }

        return acc + "\n";
    }

    private static Instruction Parse(string line)
    {
        Instruction instruction;
        LineReader reader = new(line);
        reader.ReadChars("acc = ");
        if(reader.NextEquals('a'))
        {
            reader.ReadChars("acc + ");
            long value = reader.ReadLong();
            if(reader.IsDone)
            {
                instruction = new AddInstruction(value);
            }
            else
            {
                reader.ReadChars(" if acc ");
                char cmp = reader.ReadChar();
                reader.ReadChar(' ');
                long cmpValue = reader.ReadLong();
                instruction = new AddConditionalInstruction(value, cmp == '>', cmpValue);
            }
        }
        else
        {
            long value = reader.ReadLong();
            reader.ReadChars(" - acc");
            if(reader.IsDone)
            {
                instruction = new SubtractInstruction(value);
            }
            else
            {
                reader.ReadChars(" if acc ");
                char cmp = reader.ReadChar();
                reader.ReadChar(' ');
                long cmpValue = reader.ReadLong();
                instruction = new SubtractConditionalInstruction(value, cmp == '>', cmpValue);
            }
        }

        return instruction;
    }

    private closed record Instruction()
    {
        public abstract long Execute(long acc);
    }

    private record AddInstruction(long Value) : Instruction
    {
        public override long Execute(long acc) => acc + Value;
    }

    private record AddConditionalInstruction(long Value, bool Larger, long Compare) : AddInstruction(Value)
    {
        public override long Execute(long acc) 
        { 
            if(Larger)
            {
                return acc > Compare ? acc + Value : acc;
            }
            else
            {
                return acc < Compare ? acc + Value : acc;
            }
        }
    }

    private record SubtractInstruction(long Value) : Instruction
    {
        public override long Execute(long acc) => Value - acc;
    }

    private record SubtractConditionalInstruction(long Value, bool Larger, long Compare) : SubtractInstruction(Value)
    {
        public override long Execute(long acc) 
        { 
            if(Larger)
            {
                return acc > Compare ? Value - acc : acc;
            }
            else
            {
                return acc < Compare ? Value - acc : acc;
            }
        }
    }
}    
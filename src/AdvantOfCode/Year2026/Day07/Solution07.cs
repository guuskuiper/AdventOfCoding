using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using Microsoft.FSharp.Data.UnitSystems.SI.UnitNames;

namespace AdventOfCode.Year2026.Day07;

[DayInfo(2026, 07)]
public class Solution07 : SolutionAsync
{
    public async Task<string> RunAsync()
    {
        string[] input = await this.ReadLinesAsync();
        string example = """
A is at 10606,13707
B is +17,-161 from A
C is -91,+60 from D
E is at 10379,13888
G is +0,-0 from H
SHOVEL is between F and C
F is at 9960,13817
D is between E and B
""";
        //input = example.Split(Environment.NewLine);

        LocationInstruction[] instructions = [.. input.Select(ParseLine)];
        Dictionary<string, LocationInstruction[]> instructionMap = instructions.GroupBy(x => x.Label).ToDictionary(x => x.Key, x => x.ToArray());

        Point? part1 = SolveIteratively("SHOVEL", instructionMap, instructions);
        string coordinate = part1 is Point pt ? $"{pt.X},{pt.Y}" : "";

        if(false)
        {
            string test = """
A is at 0,0
A is between Aone and Atwo
AX is between Aone and Atwo
Athree is between AX and Afour
Athree is between AY and Afour
AY is between B and M
B is +10,-10 from C
N is -10,+10 from M
X is between C and N
""";
            instructions = [.. test.Split(Environment.NewLine).Select(ParseLine)];
            instructionMap = instructions.GroupBy(x => x.Label).ToDictionary(x => x.Key, x => x.ToArray());
        }

        List<LocationInstruction> reflections = FindReflections(instructions);
        List<LocationInstruction> sideReflections = FindSideReflections(instructionMap);
        List<LocationInstruction> twistedReflections = FindTwistedReflections(instructions, instructionMap);

        LocationInstruction[] instructionsB = [.. instructions, .. reflections, .. sideReflections, .. twistedReflections];
        Dictionary<string, LocationInstruction[]> instructionMapB = instructionsB.GroupBy(x => x.Label).ToDictionary(x => x.Key, x => x.ToArray());

        Point? part2 = SolveIteratively("X", instructionMapB, instructionsB);
        string coordinate2 = part2 is Point pt2 ? $"{pt2.X},{pt2.Y}" : "";
        return coordinate + "\n" + coordinate2;
    }

    private static Dictionary<string, List<string>> CalcUpdates(LocationInstruction[] instructions)
    {
        Dictionary<string, List<string>> updates = [];

        foreach(LocationInstruction instruction in instructions)
        {
            string[] instUpdates = instruction.Updates();
            if(instUpdates.Length == 1)
            {
                // cant have any other updates
                continue;
            }
            else if(instUpdates.Length == 2)
            {
                string left = instUpdates[0];
                string right = instUpdates[1];

                updates.GetOrCreate(left).Add(right);
                updates.GetOrCreate(right).Add(left);
            } 
            else if (instUpdates.Length == 3)
            {
                string one = instUpdates[0];
                string two = instUpdates[1];
                string three = instUpdates[2];

                updates.GetOrCreate(one).AddRange([two, three]);
                updates.GetOrCreate(two).AddRange([one, three]);
                updates.GetOrCreate(three).AddRange([one, two]);
            }
            else
            {
                throw new Exception("Impossible");
            }
        }

        return updates;
    }

    private static List<LocationInstruction> FindReflections(LocationInstruction[] instructions)
    {
        // A reflections where:
        // M1 is between A and B
        // M2 is between A and B
        // So M1 and M2 are the same.

        IEqualityComparer<HashSet<string>> comparer = HashSet<string>.CreateSetComparer();
        Dictionary<HashSet<string>, string> uniqueBetweens = [with(comparer)];

        BetweenLocationInstruction[] betweens = [.. instructions.OfType<BetweenLocationInstruction>()];

        List<LocationInstruction> addedConstrains = [];
        foreach(BetweenLocationInstruction between in betweens)
        {
            HashSet<string> targets = [between.Left, between.Right];

            if(uniqueBetweens.TryGetValue(targets, out string? label))
            {
                RelativeLocationInstruction samePosition = new(between.Label, Size.Empty, label);
                addedConstrains.Add(samePosition);
            }
            else
            {
                uniqueBetweens.Add(targets, between.Label);
            }
        }

        return addedConstrains;
    }

    private static List<LocationInstruction> FindSideReflections(Dictionary<string, LocationInstruction[]> instructionMap)
    {
        // A reflections where:
        // M is between A1 and B
        // M is between A2 and B
        // So A1 and A2 are the same.

        List<LocationInstruction> addedConstrains = [];

        foreach((string id, LocationInstruction[] nodeInstructions) in instructionMap)
        {
            BetweenLocationInstruction[] betweens = [.. nodeInstructions.OfType<BetweenLocationInstruction>()];
            if(betweens.Length < 2)
            {
                continue;
            }

            // Map inputs of betweens. (left-to-right and also right-to-left)
            Dictionary<string, string> inputs = [];

            foreach(var between in betweens)
            {
                if(inputs.TryGetValue(between.Left, out string? label))
                {
                    addedConstrains.Add(new RelativeLocationInstruction(label, Size.Empty, between.Right));
                }
                else
                {
                    inputs[between.Left] = between.Right;
                }

                if(inputs.TryGetValue(between.Right, out label))
                {
                    addedConstrains.Add(new RelativeLocationInstruction(label, Size.Empty, between.Left));
                }
                else
                {
                    inputs[between.Right] = between.Left;
                }
            }
        }

        return addedConstrains;
    }

    private static List<LocationInstruction> FindTwistedReflections(LocationInstruction[] instructions, Dictionary<string, LocationInstruction[]> instructionMap)
    {
        // A reflections where:
        // M1 is between A1 and B1
        // M2 is between A2 and B2
        // A1 is dx,dy from A2
        // B1 is dx,dy from B2
        // So M1 is dx,dy from M2

        IEqualityComparer<HashSet<string>> comparer = HashSet<string>.CreateSetComparer();
        Dictionary<HashSet<string>, string> uniqueBetweens = [with(comparer)];

        BetweenLocationInstruction[] betweens = [.. instructions.OfType<BetweenLocationInstruction>()];

        foreach(BetweenLocationInstruction between in betweens)
        {
            HashSet<string> targets = [between.Left, between.Right];

            if(!uniqueBetweens.ContainsKey(targets))
            {
                uniqueBetweens.Add(targets, between.Label);
            }
        }

        RelativeLocationInstruction[] relatives = [.. instructions.OfType<RelativeLocationInstruction>()];
        int inversePairCount = 0;
        List<LocationInstruction> addedConstrains = [];
        for(int x = 0; x < relatives.Length; x++)
        {
            RelativeLocationInstruction cur = relatives[x];
            Size inverse = new(-cur.Distance.Width, -cur.Distance.Height);
            for(int y = x + 1; y < relatives.Length; y++)
            {
                RelativeLocationInstruction cmp = relatives[y];
                if(inverse == cmp.Distance)
                {
                    inversePairCount++;
                    HashSet<string> between1 = [cmp.Label, cur.From];
                    HashSet<string> between2 = [cmp.From, cur.Label];
                    // Find betweens for these 2 sets.
                    if(uniqueBetweens.TryGetValue(between1, out string? label1) 
                        && uniqueBetweens.TryGetValue(between2, out string? label2))
                    {
                        LocationInstruction add = new RelativeLocationInstruction(label1, cmp.Distance, label2);
                        addedConstrains.Add(add);
                    }
                }
            }
        }

        return addedConstrains;
    }

    private static Point? SolveIteratively(string target, Dictionary<string, LocationInstruction[]> map, LocationInstruction[] instructions)
    {
        Queue<string> targets = [];

        // Add all absolute positions.
        foreach(AbsoluteLocationInstruction abs in instructions.OfType<AbsoluteLocationInstruction>())
        {
            targets.Enqueue(abs.Label);
        }

        Dictionary<string, List<LocationInstruction>> reverseInstructions = [];
        foreach(RelativeLocationInstruction abs in instructions.OfType<RelativeLocationInstruction>())
        {
            reverseInstructions.GetOrCreate(abs.From).Add(abs);
        }
        foreach(BetweenLocationInstruction bet in instructions.OfType<BetweenLocationInstruction>())
        {
            reverseInstructions.GetOrCreate(bet.Left).Add(bet);
            reverseInstructions.GetOrCreate(bet.Right).Add(bet);
        }

        // When adding new position, add all possible nodes connected to the changes node to the targets to (re)check.
        Dictionary<string, Point> positions = [];
        Dictionary<string, List<string>> updates = CalcUpdates(instructions);

        while(targets.Count > 0)
        {
            string current = targets.Dequeue();

            // Already processed.
            if(positions.ContainsKey(current))
            {
                continue;
            }

            // Detect if we can now update the position.

            // Starting instructions
            Point? result = null; 
            foreach(LocationInstruction instr in map.TryGetValue(current, out var instrs) ? instrs : [])
            {
                Point? pos = instr switch
                {
                    AbsoluteLocationInstruction abs => abs.Position,
                    RelativeLocationInstruction rel => positions.TryGetValue(rel.From, out Point r) ? r + rel.Distance : null,
                    BetweenLocationInstruction bet => positions.TryGetValue(bet.Left, out Point l) && positions.TryGetValue(bet.Right, out Point r) ? new Point(((Size)l + (Size)r) / 2) : null,
                };
                if(pos is not null)
                {
                    result = pos;
                    break;
                }
            }

            // Also check other instructions! (reverse relative, and between where 2 are known no matter which)
            foreach(LocationInstruction revIns in reverseInstructions.TryGetValue(current, out var instr) ? instr : [])
            {
                Point? pos = revIns switch
                {
                    // Absolute cannot be reversed
                    AbsoluteLocationInstruction abs => null, 

                    // Reverse a Relative
                    RelativeLocationInstruction rel => positions.TryGetValue(rel.Label, out Point label) ? label - rel.Distance : null,
                    
                    // Any 2 IDs are sufficient to solve a Between.
                    BetweenLocationInstruction bet when bet.Left == current => positions.TryGetValue(bet.Label, out Point label) && positions.TryGetValue(bet.Right, out Point r) ? label + (Size)(label - (Size)r) : null,
                    BetweenLocationInstruction bet when bet.Right == current => positions.TryGetValue(bet.Label, out Point label) && positions.TryGetValue(bet.Left, out Point l) ? label + (Size)(label - (Size)l) : null,
                    _ => throw new InvalidOperationException()
                };
                if(pos is not null)
                {
                    result = pos;
                    break;
                }
            }

            if(result is null)
            {
                continue;
            }
            positions[current] = result.Value;

            if(current == target)
            {
                break;
            }

            // Propagate.
            foreach(string id in updates[current])
            {
                targets.Enqueue(id);
            }
        }
        
        return positions.TryGetValue(target, out Point pt) ? pt : null;
    }
    
    private closed record LocationInstruction(string Label)
    {
        public abstract string[] Updates();
    }
    private record AbsoluteLocationInstruction(string Label, Point Position) : LocationInstruction(Label)
    {
        public override string[] Updates() => [Label];
    }

    private record RelativeLocationInstruction(string Label, Size Distance, string From) : LocationInstruction(Label)
    {
        public override string[] Updates() => [Label, From];
    }

    private record BetweenLocationInstruction(string Label, string Left, string Right) : LocationInstruction(Label)
    {
        public override string[] Updates() => [Label, Left, Right];
    }

    private LocationInstruction ParseLine(string input)
    {
        LineReader reader = new(input);
        ReadOnlySpan<char> label = reader.ReadLetters();
        reader.ReadChars(" is ");

        LocationInstruction instruction;        
        if(reader.NextEquals('a'))
        {
            reader.ReadChars("at ");
            int x = reader.ReadInt();
            reader.ReadChar(',');
            int y = reader.ReadInt();
            
            instruction = new AbsoluteLocationInstruction(label.ToString(), new Point(x, y));
        }
        else if(reader.NextEquals('b'))
        {
            reader.ReadChars("between ");
            ReadOnlySpan<char> left = reader.ReadLetters();
            reader.ReadChars(" and ");
            ReadOnlySpan<char> right = reader.ReadLetters();

            instruction = new BetweenLocationInstruction(label.ToString(), left.ToString(), right.ToString());
        }
        else
        {
            int x = reader.ReadInt();
            reader.ReadChar(',');
            int y = reader.ReadInt();
            reader.ReadChars(" from ");
            ReadOnlySpan<char> from = reader.ReadLetters();

            instruction = new RelativeLocationInstruction(label.ToString(), new Size(x, y), from.ToString());
        }

        Debug.Assert(reader.IsDone);

        return instruction;
    }
}    
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Text;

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


        LocationInstruction[] shovels = instructionMap["SHOVEL"];
        LocationInstruction x = instructions.First(x => x is RelativeLocationInstruction rel && rel.From == "X");
        // Also add reverse instructions for RelativeLocationInstruction?

        LocationInstruction target = shovels[0];
        Console.WriteLine(target);
        
        // Use BFS, to go level by level (assume that full depth is not needed)
        Point? location = SolveNode(target, instructionMap);
        string coordinate = location is Point pt ? $"{pt.X},{pt.Y}" : "";

        //Point? locationRelativeX = SolveNode(x, instructionMap);

        return coordinate + "\n" + "";
    }

    private class Node
    {
        private readonly string _id;
        private readonly Node? _parent;
        private readonly LocationInstruction[] _instructions;

        public Node(string id, Dictionary<string, LocationInstruction[]> map, Node? parent) 
            : this(id, map.TryGetValue(id, out var instrs) ? instrs : [], parent) 
        {}

        public Node(string id, LocationInstruction[] instructions, Node? parent)
        {
            _id = id;
            _parent = parent;
            _instructions = instructions;
        }

        public Point? Solve(Dictionary<string, Node> nodes)
        {
            if(IsSolved)
            {
                return Position!;
            }

            Point? target;
            foreach(LocationInstruction instruction in _instructions)
            {
                Point? pos = instruction switch
                {
                    AbsoluteLocationInstruction abs => abs.Position,
                    RelativeLocationInstruction rel => nodes.TryGetValue(rel.From, out Node n) && n.IsSolved 
                                                      ? n.Solve(nodes) + rel.Distance 
                                                      : null,
                    BetweenLocationInstruction bet => nodes.TryGetValue(bet.Left, out Node l) && l.IsSolved
                                                      && nodes.TryGetValue(bet.Right, out Node r) && r.IsSolved
                                                      ? new Point((l.Position.Value.X + r.Position.Value.X) / 2, (l.Position.Value.Y + r.Position.Value.Y) / 2) 
                                                      : null,
                };
                if(pos is not null)
                {
                    Position = pos;
                    Console.WriteLine($"Solved {_id} @ {pos} ({instruction})");
                }
            }

            return IsSolved ? Position : null;
        }

        public string Id => _id;
        public LocationInstruction[] Instructions => _instructions;
        
        [MemberNotNullWhen(false, nameof(Parent))]
        public bool IsRoot => _parent is null;
        
        public Node? Parent => _parent; 
        public Point? Position {get; private set; }
        public bool IsSolved => Position is not null;
    }

    private static Point? SolveNode(LocationInstruction target, Dictionary<string, LocationInstruction[]> map)
    {
        Queue<Node> targets = [];
        Node root = new(target.Label, map, null);
        targets.Enqueue(root);

        Dictionary<string, Node> nodes = [];
        nodes[target.Label] = root;

        while(targets.Count > 0)
        {
            Node current = targets.Dequeue();

            Point? pos = current.Solve(nodes);
            if(pos is not null)
            {
                // Try to solve to root
                Node up = current;
                while(!up.IsRoot && up.IsSolved)
                {
                    up = up.Parent;
                    up.Solve(nodes);
                    if(up.IsSolved)
                    {
                        Console.WriteLine($"Up Solved {up.Id} to {up.Position}");
                    }
                    else
                    {
                        Console.WriteLine($"Up Solved {up.Id} FAILED");
                    }
                }

                if(up.IsRoot && up.IsSolved)
                {
                    break;
                }
                continue;
            }

            foreach(LocationInstruction instruction in current.Instructions)
            {
                switch(instruction)
                {
                    case AbsoluteLocationInstruction abs:
                    {
                        // Should already be solved :)
                        break;  
                    } 
                    case RelativeLocationInstruction rel:
                    {
                        Node relNode = new(rel.From, map, current);
                        nodes[rel.From] = relNode;
                        targets.Enqueue(relNode);
                        Console.WriteLine($"Unknown {relNode.Id}");

                        break;  
                    }  
                    case BetweenLocationInstruction bet:
                    {
                        Node leftNode = new(bet.Left, map, current);
                        nodes[bet.Left] = leftNode;
                        targets.Enqueue(leftNode);
                        Console.WriteLine($"Unknown {leftNode.Id}");

                        Node rightNode = new(bet.Right, map, current);
                        nodes[bet.Right] = rightNode;
                        targets.Enqueue(rightNode);
                        Console.WriteLine($"Unknown {rightNode.Id}");

                        break;  
                    } 
                }
            }
        }

        return root.IsSolved ? root.Position : null;   
    }

    private closed record LocationInstruction(string Label);
    private record AbsoluteLocationInstruction(string Label, Point Position) : LocationInstruction(Label);
    private record RelativeLocationInstruction(string Label, Size Distance, string From) : LocationInstruction(Label);
    private record BetweenLocationInstruction(string Label, string Left, string Right) : LocationInstruction(Label);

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
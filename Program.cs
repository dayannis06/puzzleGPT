using System;
using System.Collections.Generic;
using System.Linq;

var start = new State(false, false, false, false);
var goal = new State(true, true, true, true);

var solution = FindSolution(start, goal);

if (solution is null)
{
    Console.WriteLine("No solution was found.");
    return;
}

Console.WriteLine("Fox, Goose, and Grain River Crossing");
Console.WriteLine();

for (var stepIndex = 0; stepIndex < solution.Count; stepIndex++)
{
    var step = solution[stepIndex];
    Console.WriteLine($"{stepIndex + 1}. {step.Move}");
    Console.WriteLine($"   {step.State}");
}

static List<Step>? FindSolution(State start, State goal)
{
    var queue = new Queue<State>();
    var visited = new HashSet<State> { start };
    var previous = new Dictionary<State, (State? Parent, string Move)>();

    queue.Enqueue(start);
    previous[start] = (null, "Start on the left bank.");

    while (queue.Count > 0)
    {
        var current = queue.Dequeue();

        if (current == goal)
        {
            return BuildPath(goal, previous);
        }

        foreach (var next in GetValidMoves(current))
        {
            if (visited.Add(next.State))
            {
                previous[next.State] = (current, next.Description);
                queue.Enqueue(next.State);
            }
        }
    }

    return null;
}

static List<Step> BuildPath(
    State goal,
    IReadOnlyDictionary<State, (State? Parent, string Move)> previous)
{
    var path = new List<Step>();
    var current = goal;

    while (true)
    {
        var entry = previous[current];
        path.Add(new Step(entry.Move, current));

        if (entry.Parent is null)
        {
            break;
        }

        current = entry.Parent.Value;
    }

    path.Reverse();
    return path;
}

static IEnumerable<(State State, string Description)> GetValidMoves(State state)
{
    var nextSide = !state.Farmer;
    var direction = nextSide ? "right" : "left";

    var candidates = new List<(State State, string Description)>
    {
        (state with { Farmer = nextSide }, $"Farmer crosses alone to the {direction} bank.")
    };

    if (state.Fox == state.Farmer)
    {
        candidates.Add((
            state with { Farmer = nextSide, Fox = nextSide },
            $"Farmer takes the fox to the {direction} bank."));
    }

    if (state.Goose == state.Farmer)
    {
        candidates.Add((
            state with { Farmer = nextSide, Goose = nextSide },
            $"Farmer takes the goose to the {direction} bank."));
    }

    if (state.Grain == state.Farmer)
    {
        candidates.Add((
            state with { Farmer = nextSide, Grain = nextSide },
            $"Farmer takes the grain to the {direction} bank."));
    }

    return candidates.Where(candidate => candidate.State.IsValid());
}

readonly record struct State(bool Farmer, bool Fox, bool Goose, bool Grain)
{
    public bool IsValid()
    {
        var foxWithGooseWithoutFarmer = Fox == Goose && Farmer != Fox;
        var gooseWithGrainWithoutFarmer = Goose == Grain && Farmer != Goose;

        return !foxWithGooseWithoutFarmer && !gooseWithGrainWithoutFarmer;
    }

    public override string ToString()
    {
        return $"Left: {DescribeBank(false)} | Right: {DescribeBank(true)}";
    }

    private string DescribeBank(bool side)
    {
        var items = new List<string>();

        if (Farmer == side) items.Add("Farmer");
        if (Fox == side) items.Add("Fox");
        if (Goose == side) items.Add("Goose");
        if (Grain == side) items.Add("Grain");

        return items.Count == 0 ? "None" : string.Join(", ", items);
    }
}

readonly record struct Step(string Move, State State);
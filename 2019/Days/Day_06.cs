using Core;

namespace AoC_2019.Days;

public sealed class Day_06 : BaseDay
{
    private readonly Graph<string, string> _graph;
    private readonly BreadthFirstSearch<GraphNode<string, string>> _search;

    public Day_06()
    {
        var input = File.ReadAllLines(InputFilePath);
        _graph = Graph.FromEdges(input, s => s.Split(')').ToTuple2());
        _search = new BreadthFirstSearch<GraphNode<string, string>>(_graph.NodeComparer, node => node.Neighbors)
        {
            PerformParallelSearch = false
        };
    }

    public override async ValueTask<string> Solve_1()
    {
        var depths = _search.FindAll(_graph.Nodes["COM"], _ => true);
        return depths.Sum(path => path.Length).ToString();
    }

    public override async ValueTask<string> Solve_2()
    {
        var path = _search.FindFirst(_graph.Nodes["SAN"], x => x.Value == "YOU")!;
        return (path.Length - 2).ToString();
    }
}

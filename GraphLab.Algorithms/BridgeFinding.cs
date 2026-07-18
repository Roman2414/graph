using GraphLab.Algorithms.Abstractions;

namespace GraphLab.Algorithms;

public class BridgeFinding<TVertex, TEdge>(
    Graph<TVertex, TEdge> graph,
    Action notifyHandler) : Algorithm(notifyHandler)
    where TVertex : class, IVertex
    where TEdge : class, IEdge<TVertex>
{
    public HashSet<TEdge> Bridges { get; } = new();

    private int _timer;
    private readonly Dictionary<TVertex, int> _disc = new();
    private readonly Dictionary<TVertex, int> _low = new();

    protected override async Task Solve()
    {
        _timer = 0;
        _disc.Clear();
        _low.Clear();
        Bridges.Clear();

        foreach (var vertex in graph.Vertices)
        {
            if (!_disc.ContainsKey(vertex))
                await Dfs(vertex, null);
        }
    }

    private async Task Dfs(TVertex vertex, TEdge? parentEdge)
    {
        _disc[vertex] = _low[vertex] = _timer++;
        graph.Visit(vertex);
        await Pause();

        foreach (var edge in GraphHelpers.GetUndirectedEdges(graph, vertex))
        {
            if (ReferenceEquals(edge, parentEdge))
                continue;

            var neighbor = edge.Source == vertex ? edge.Target : edge.Source;

            if (!_disc.ContainsKey(neighbor))
            {
                graph.Visit(edge);
                await Pause();

                await Dfs(neighbor, edge);
                _low[vertex] = Math.Min(_low[vertex], _low[neighbor]);

                if (_low[neighbor] > _disc[vertex])
                {
                    Bridges.Add(edge);
                    graph.Visit(edge);
                    await Pause();
                }
            }
            else
            {
                _low[vertex] = Math.Min(_low[vertex], _disc[neighbor]);
            }
        }
    }
}

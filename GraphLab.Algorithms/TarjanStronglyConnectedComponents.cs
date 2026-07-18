using GraphLab.Algorithms.Abstractions;

namespace GraphLab.Algorithms;

public class TarjanStronglyConnectedComponents<TVertex, TEdge>(
    Graph<TVertex, TEdge> graph,
    Action notifyHandler) : Algorithm(notifyHandler)
    where TVertex : class, IVertex
    where TEdge : class, IEdge<TVertex>
{
    public Dictionary<TVertex, int> ComponentOf { get; } = new();
    public int ComponentCount { get; private set; }

    private int _index;
    private readonly Stack<TVertex> _stack = new();
    private readonly Dictionary<TVertex, int> _indices = new();
    private readonly Dictionary<TVertex, int> _lowlink = new();
    private readonly HashSet<TVertex> _onStack = new();

    protected override async Task Solve()
    {
        _index = 0;
        ComponentCount = 0;

        foreach (var vertex in graph.Vertices)
        {
            if (!_indices.ContainsKey(vertex))
                await StrongConnect(vertex);
        }
    }

    private async Task StrongConnect(TVertex vertex)
    {
        _indices[vertex] = _index;
        _lowlink[vertex] = _index;
        _index++;
        _stack.Push(vertex);
        _onStack.Add(vertex);

        graph.Visit(vertex);
        await Pause();

        foreach (var neighbor in graph.GetAdjustments(vertex))
        {
            var edge = graph.GetEdges(vertex, neighbor).First();
            graph.Visit(edge);
            await Pause();

            if (!_indices.ContainsKey(neighbor))
            {
                await StrongConnect(neighbor);
                _lowlink[vertex] = Math.Min(_lowlink[vertex], _lowlink[neighbor]);
            }
            else if (_onStack.Contains(neighbor))
            {
                _lowlink[vertex] = Math.Min(_lowlink[vertex], _indices[neighbor]);
            }
        }

        if (_lowlink[vertex] != _indices[vertex]) return;

        ComponentCount++;
        while (true)
        {
            var w = _stack.Pop();
            _onStack.Remove(w);
            ComponentOf[w] = ComponentCount;
            graph.Visit(w);
            await Pause();
            if (EqualityComparer<TVertex>.Default.Equals(w, vertex)) break;
        }
    }
}

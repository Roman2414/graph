namespace GraphLab.Algorithms.Abstractions;

public interface IVertex
{
    string Id { get; set; }
}

public interface IEdge<out TVertex>
    where TVertex : class, IVertex
{
    TVertex Source { get; }
    TVertex Target { get; }
}

public abstract class Graph<TVertex, TEdge>
    where TVertex : class, IVertex
    where TEdge : class, IEdge<TVertex>
{
    protected readonly HashSet<TVertex> _vertices = [];
    public IEnumerable<TVertex> Vertices => _vertices;

    protected readonly HashSet<TEdge> _edges = [];
    public IEnumerable<TEdge> Edges => _edges;

    public abstract TVertex CreateVertex();
    public abstract TEdge CreateEdge(TVertex source, TVertex target);

    public void Clear()
    {
        _edges.Clear();
        _vertices.Clear();
    }

    public IEnumerable<TVertex> GetAdjustments(TVertex vertex) =>
        _edges.Where(edge => edge.Source == vertex).Select(edge => edge.Target).Distinct();

    public IEnumerable<TEdge> GetEdges(TVertex source, TVertex target) =>
        _edges.Where(edge => edge.Source == source && edge.Target == target);

    public event Action<TVertex>? OnVertexVisit;
    public void Visit(TVertex vertex) => OnVertexVisit?.Invoke(vertex);

    public event Action<TEdge>? OnEdgeVisit;
    public void Visit(TEdge edge) => OnEdgeVisit?.Invoke(edge);

    public void ClearEvents()
    {
        if (OnEdgeVisit is not null)
            foreach (var handler in OnEdgeVisit.GetInvocationList())
                OnEdgeVisit -= (Action<TEdge>)handler;

        if (OnVertexVisit is not null)
            foreach (var handler in OnVertexVisit.GetInvocationList())
                OnVertexVisit -= (Action<TVertex>)handler;
    }
}

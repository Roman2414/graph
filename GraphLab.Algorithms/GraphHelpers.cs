using GraphLab.Algorithms.Abstractions;

namespace GraphLab.Algorithms;

public class GraphHelpers
{
    public static IEnumerable<TVertex> GetUndirectedNeighbors<TVertex, TEdge>(
        Graph<TVertex, TEdge> graph, TVertex vertex)
        where TVertex : class, IVertex
        where TEdge : class, IEdge<TVertex>
    {
        var seen = new HashSet<TVertex>();
        foreach (var edge in graph.Edges)
        {
            TVertex? neighbor = null;
            if (edge.Source == vertex)
                neighbor = edge.Target;
            else if (edge.Target == vertex)
                neighbor = edge.Source;

            if (neighbor is not null && seen.Add(neighbor))
                yield return neighbor;
        }
    }

    public static IEnumerable<TEdge> GetUndirectedEdges<TVertex, TEdge>(
        Graph<TVertex, TEdge> graph, TVertex vertex)
        where TVertex : class, IVertex
        where TEdge : class, IEdge<TVertex>
    {
        foreach (var edge in graph.Edges)
        {
            if (edge.Source == vertex || edge.Target == vertex)
                yield return edge;
        }
    }

    public static TEdge? GetUndirectedEdge<TVertex, TEdge>(
        Graph<TVertex, TEdge> graph, TVertex a, TVertex b)
        where TVertex : class, IVertex
        where TEdge : class, IEdge<TVertex>
    {
        return graph.Edges.FirstOrDefault(e =>
            (e.Source == a && e.Target == b) || (e.Source == b && e.Target == a));
    }
}

using GraphLab.Algorithms.Abstractions;

namespace GraphLab.Algorithms;

public class ConnectedComponents<TVertex, TEdge>(
    Graph<TVertex, TEdge> graph,
    Action notifyHandler) : Algorithm(notifyHandler)
    where TVertex : class, IVertex
    where TEdge : class, IEdge<TVertex>
{
    public Dictionary<TVertex, int> ComponentOf { get; } = new();
    public int ComponentCount { get; private set; }

    protected override async Task Solve()
    {
        var visited = new HashSet<TVertex>();
        ComponentCount = 0;

        foreach (var start in graph.Vertices)
        {
            if (visited.Contains(start)) continue;

            ComponentCount++;
            var stack = new Stack<TVertex>();
            stack.Push(start);
            visited.Add(start);

            while (stack.Count > 0)
            {
                var vertex = stack.Pop();
                ComponentOf[vertex] = ComponentCount;
                graph.Visit(vertex);
                await Pause();

                foreach (var neighbor in GraphHelpers.GetUndirectedNeighbors(graph, vertex))
                {
                    if (visited.Contains(neighbor)) continue;

                    var edge = GraphHelpers.GetUndirectedEdge(graph, vertex, neighbor);
                    if (edge is not null) graph.Visit(edge);

                    visited.Add(neighbor);
                    stack.Push(neighbor);
                    await Pause();
                }
            }
        }
    }
}

using GraphLab.Algorithms.Abstractions;

namespace GraphLab.Algorithms;

public class DepthFirstSearch<TVertex, TEdge>(
    Graph<TVertex, TEdge> graph,
    TVertex startVertex,
    Action notifyHandler) : Algorithm(notifyHandler)
    where TVertex : class, IVertex
    where TEdge : class, IEdge<TVertex>
{
    protected override async Task Solve()
    {
        var visited = new HashSet<TVertex>();
        var stack = new Stack<(TVertex, TEdge?)>();

        stack.Push((startVertex, null));
        graph.Visit(startVertex);
        visited.Add(startVertex);
        await Pause();

        while (stack.Count > 0)
        {
            var (currentVertex, _) = stack.Peek();

            var nextVertex = graph.GetAdjustments(currentVertex)
                .FirstOrDefault(adjustmentVertex => !visited.Contains(adjustmentVertex));

            if (nextVertex is not null)
            {
                var edge = graph.GetEdges(currentVertex, nextVertex).First();
                stack.Push((nextVertex, edge));
                graph.Visit(nextVertex);
                graph.Visit(edge);
                visited.Add(nextVertex);
                await Pause();
                continue;
            }

            stack.Pop();
        }
    }
}

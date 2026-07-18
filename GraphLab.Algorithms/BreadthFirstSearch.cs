using GraphLab.Algorithms.Abstractions;

namespace GraphLab.Algorithms;

public class BreadthFirstSearch<TVertex, TEdge>(
    Graph<TVertex, TEdge> graph,
    TVertex startVertex,
    Action notifyHandler) : Algorithm(notifyHandler)
    where TVertex : class, IVertex
    where TEdge : class, IEdge<TVertex>
{
    protected override async Task Solve()
    {
        var visited = new HashSet<TVertex>();
        var queue = new Queue<TVertex>();

        queue.Enqueue(startVertex);
        graph.Visit(startVertex);
        visited.Add(startVertex);
        await Pause();

        while (queue.Count > 0)
        {
            var currentVertex = queue.Dequeue();
            foreach (var neighbor in graph.GetAdjustments(currentVertex))
            {
                if (visited.Contains(neighbor)) continue;

                var edge = graph.GetEdges(currentVertex, neighbor).First();
                queue.Enqueue(neighbor);
                graph.Visit(neighbor);
                graph.Visit(edge);
                visited.Add(neighbor);
                await Pause();
            }
        }
    }
}

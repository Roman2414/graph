using GraphLab.Algorithms.Abstractions;

namespace GraphLab.Algorithms;

public class FordFulkerson<TVertex, TEdge>(
    WeightedGraph<TVertex, TEdge> graph,
    TVertex source,
    TVertex sink,
    Action notifyHandler) : Algorithm(notifyHandler)
    where TVertex : class, IVertex
    where TEdge : class, IWeightEdge<TVertex>
{
    public float MaxFlow { get; private set; }

    protected override async Task Solve()
    {
        if (EqualityComparer<TVertex>.Default.Equals(source, sink))
        {
            MaxFlow = 0;
            return;
        }

        var flow = graph.Edges.ToDictionary(e => e, _ => 0f);
        MaxFlow = 0;

        while (true)
        {
            var parent = new Dictionary<TVertex, (TVertex Prev, TEdge? Edge)>();
            var queue = new Queue<TVertex>();
            queue.Enqueue(source);
            parent[source] = (source, null);

            graph.Visit(source);
            await Pause();

            while (queue.Count > 0 && !parent.ContainsKey(sink))
            {
                var current = queue.Dequeue();

                foreach (var edge in graph.Edges)
                {
                    TVertex? next = null;
                    var used = flow.GetValueOrDefault(edge);

                    if (edge.Source == current && used < edge.Weight)
                        next = edge.Target;
                    else if (edge.Target == current && used > 0)
                        next = edge.Source;

                    if (next is null || parent.ContainsKey(next)) continue;

                    parent[next] = (current, edge);
                    queue.Enqueue(next);
                    graph.Visit(edge);
                    graph.Visit(next);
                    await Pause();
                }
            }

            if (!parent.ContainsKey(sink)) break;

            var pathFlow = float.MaxValue;
            for (var v = sink; !EqualityComparer<TVertex>.Default.Equals(v, source);)
            {
                var (prev, edge) = parent[v];
                if (edge is null) break;

                if (edge.Target == v)
                    pathFlow = Math.Min(pathFlow, edge.Weight - flow[edge]);
                else
                    pathFlow = Math.Min(pathFlow, flow[edge]);

                v = prev;
            }

            for (var v = sink; !EqualityComparer<TVertex>.Default.Equals(v, source);)
            {
                var (prev, edge) = parent[v];
                if (edge is null) break;

                if (edge.Target == v)
                    flow[edge] += pathFlow;
                else
                    flow[edge] -= pathFlow;

                graph.Visit(edge);
                v = prev;
            }

            MaxFlow += pathFlow;
            await Pause();
        }
    }
}

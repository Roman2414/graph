using GraphLab.Algorithms.Abstractions;

namespace GraphLab.Algorithms;

public class BellmanFord<TVertex, TEdge>(
    WeightedGraph<TVertex, TEdge> graph,
    TVertex startVertex,
    TVertex endVertex,
    Action notifyHandler) : Algorithm(notifyHandler)
    where TVertex : class, IVertex
    where TEdge : class, IWeightEdge<TVertex>
{
    public bool HasNegativeCycle { get; private set; }
    public float? ShortestDistance { get; private set; }

    protected override async Task Solve()
    {
        var vertices = graph.Vertices.ToList();
        var distance = vertices.ToDictionary(v => v, _ => float.MaxValue);
        var previous = new Dictionary<TVertex, TVertex>();

        distance[startVertex] = 0;
        graph.Visit(startVertex);
        await Pause();

        for (var i = 0; i < vertices.Count - 1; i++)
        {
            foreach (var edge in graph.Edges)
            {
                if (distance[edge.Source] == float.MaxValue) continue;

                var newDist = distance[edge.Source] + edge.Weight;
                if (newDist < distance[edge.Target])
                {
                    distance[edge.Target] = newDist;
                    previous[edge.Target] = edge.Source;
                    graph.Visit(edge);
                    graph.Visit(edge.Target);
                    await Pause();
                }
            }
        }

        foreach (var edge in graph.Edges)
        {
            if (distance[edge.Source] == float.MaxValue) continue;
            if (distance[edge.Source] + edge.Weight < distance[edge.Target])
            {
                HasNegativeCycle = true;
                graph.Visit(edge);
                await Pause();
                return;
            }
        }

        if (distance[endVertex] == float.MaxValue)
        {
            ShortestDistance = null;
            return;
        }

        ShortestDistance = distance[endVertex];

        var path = new List<TVertex>();
        for (var at = endVertex; ;)
        {
            path.Add(at);
            if (EqualityComparer<TVertex>.Default.Equals(at, startVertex)) break;
            if (!previous.TryGetValue(at, out var prev)) break;
            at = prev;
        }
        path.Reverse();

        for (var i = 0; i < path.Count; i++)
        {
            graph.Visit(path[i]);
            if (i > 0)
            {
                var edge = graph.GetEdges(path[i - 1], path[i]).FirstOrDefault();
                if (edge is not null) graph.Visit(edge);
            }
            await Pause();
        }
    }
}

using GraphLab.Algorithms.Abstractions;

namespace GraphLab.Algorithms;

public class FloydWarshall<TVertex, TEdge>(
    WeightedGraph<TVertex, TEdge> graph,
    Action notifyHandler) : Algorithm(notifyHandler)
    where TVertex : class, IVertex
    where TEdge : class, IWeightEdge<TVertex>
{
    public int[,] Distance { get; private set; } = null!;

    protected override Task Solve()
    {
        var vertices = graph.Vertices.ToList();
        var n = vertices.Count;
        Distance = new int[n, n];

        for (int i = 0; i < n; i++)
            for (int j = 0; j < n; j++)
                Distance[i, j] = i == j ? 0 : int.MaxValue;

        foreach (var edge in graph.Edges)
        {
            var i = vertices.IndexOf(edge.Source);
            var j = vertices.IndexOf(edge.Target);
            Distance[i, j] = Convert.ToInt32(edge.Weight);
        }

        for (int k = 0; k < n; k++)
        {
            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < n; j++)
                {
                    if (Distance[i, k] < int.MaxValue && Distance[k, j] < int.MaxValue)
                        Distance[i, j] = Math.Min(Distance[i, j], Distance[i, k] + Distance[k, j]);
                }
            }
        }

        notifyHandler();
        return Task.CompletedTask;
    }
}

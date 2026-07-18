using GraphLab.Algorithms.Abstractions;
using System.Linq;

namespace GraphLab.Algorithms;

public class Dijkstra<TVertex, TEdge>(
    WeightedGraph<TVertex, TEdge> graph,
    TVertex startVertex,
    TVertex endVertex,
    Action notifyHandler) : Algorithm(notifyHandler)
    where TVertex : class, IVertex
    where TEdge : class, IWeightEdge<TVertex>
{
    public float? ShortestDistance { get; private set; }

    protected override async Task Solve()
    {
        int nVertices = graph.Vertices.Count();
        int curId = 0;
        Dictionary<string, int> identificatorsOfCities = new Dictionary<string, int>();
        foreach (var vertex in graph.Vertices)
        {
            identificatorsOfCities.Add(vertex.Id, curId);
            ++curId;
        }

        int idStart = identificatorsOfCities[startVertex.Id];
        int idEnd = identificatorsOfCities[endVertex.Id];
        float[,] weightMatrix = new float[nVertices, nVertices];
        float[] distances = Enumerable.Repeat(float.MaxValue, nVertices).ToArray();
        distances[idStart] = 0;

        foreach (var edge in graph.Edges)
            weightMatrix[identificatorsOfCities[edge.Source.Id], identificatorsOfCities[edge.Target.Id]] = edge.Weight;

        var prQueue = new SortedSet<(float Distance, int VertexId)>();
        prQueue.Add((0, idStart));
        int[] previous = Enumerable.Repeat(-1, nVertices).ToArray();

        while (prQueue.Count > 0)
        {
            var (curDist, curVertexId) = prQueue.Min;
            prQueue.Remove(prQueue.Min);
            if (curDist > distances[curVertexId]) continue;
            if (curVertexId == idEnd) break;

            for (int neighborId = 0; neighborId < nVertices; neighborId++)
            {
                if (weightMatrix[curVertexId, neighborId] <= 0) continue;

                float newDistance = curDist + weightMatrix[curVertexId, neighborId];
                if (newDistance < distances[neighborId])
                {
                    distances[neighborId] = newDistance;
                    previous[neighborId] = curVertexId;
                    prQueue.Add((newDistance, neighborId));
                }
            }
        }

        if (distances[idEnd] == float.MaxValue)
        {
            ShortestDistance = null;
            return;
        }

        ShortestDistance = distances[idEnd];

        var path = new List<TVertex>();
        for (int at = idEnd; at != -1; at = previous[at])
        {
            var cityId = identificatorsOfCities.First(x => x.Value == at).Key;
            path.Add(graph.Vertices.Single(x => x.Id == cityId));
        }
        path.Reverse();

        for (int i = 0; i < path.Count; i++)
        {
            graph.Visit(path[i]);
            if (i > 0)
            {
                var edge = graph.GetEdges(path[i - 1], path[i]).First();
                graph.Visit(edge);
            }
            await Pause();
        }
    }
}

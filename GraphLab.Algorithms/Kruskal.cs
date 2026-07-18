using GraphLab.Algorithms.Abstractions;

namespace GraphLab.Algorithms;

public class Kruskal<TVertex, TEdge>(
    Graph<TVertex, TEdge> graph,
    Dictionary<TEdge, float> edgeWithWeight,
    Action notifyHandler) : Algorithm(notifyHandler)
    where TVertex : class, IVertex
    where TEdge : class, IEdge<TVertex>
{
    protected override Task Solve()
    {
        List<TVertex> city = new List<TVertex>();
        edgeWithWeight = edgeWithWeight.OrderBy(pair => pair.Value).ToDictionary(pair => pair.Key, pair => pair.Value);
        city.Add(edgeWithWeight.First().Key.Source);
        city.Add(edgeWithWeight.First().Key.Target);
        graph.Visit(city[0]);
        graph.Visit(city[1]);
        graph.Visit(edgeWithWeight.First().Key);
        edgeWithWeight.Remove(edgeWithWeight.First().Key);
        for (int i = 0; i < edgeWithWeight.Count && city.Count != graph.Vertices.Count(); i++)
        {
            TEdge ed = edgeWithWeight.ToList()[i].Key;
            if ((city.Contains(ed.Source) && !city.Contains(ed.Target)))
            {
                city.Add(ed.Target);
                graph.Visit(ed.Target);
                graph.Visit(ed);
                edgeWithWeight.Remove(ed);
                i = 0;
            }
            if ((!city.Contains(ed.Source) && city.Contains(ed.Target)))
            {
                city.Add(ed.Source);
                graph.Visit(ed.Source);
                graph.Visit(ed);
                edgeWithWeight.Remove(ed);
                i = 0;
            }
        }
        return Task.CompletedTask;
    }
}

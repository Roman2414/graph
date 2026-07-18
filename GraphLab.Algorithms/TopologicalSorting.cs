using GraphLab.Algorithms.Abstractions;

namespace GraphLab.Algorithms;

public class TopologicalSorting<TVertex, TEdge>(
    Graph<TVertex, TEdge> graph,
    Action notifyHandler) : Algorithm(notifyHandler)
    where TVertex : class, IVertex
    where TEdge : class, IEdge<TVertex>
{
    public bool HasCycle { get; private set; }
    public IReadOnlyList<TVertex> Order { get; private set; } = [];

    protected override async Task Solve()
    {
        var exploredNodes = new HashSet<TVertex>();
        var nodesInProcess = new HashSet<TVertex>();
        var orderedNodes = new List<TVertex>();
        HasCycle = false;

        async Task Visit(TVertex vertex)
        {
            if (nodesInProcess.Contains(vertex))
            {
                HasCycle = true;
                return;
            }

            nodesInProcess.Add(vertex);
            foreach (var neighbor in graph.GetAdjustments(vertex))
            {
                if (exploredNodes.Contains(neighbor))
                    continue;

                await Visit(neighbor);
                if (HasCycle)
                    return;
            }

            nodesInProcess.Remove(vertex);
            exploredNodes.Add(vertex);
            orderedNodes.Add(vertex);
        }

        foreach (var vertex in graph.Vertices)
        {
            if (!exploredNodes.Contains(vertex))
                await Visit(vertex);
            if (HasCycle)
                break;
        }

        if (HasCycle)
        {
            Order = [];
            return;
        }

        orderedNodes.Reverse();
        Order = orderedNodes;

        foreach (var vertex in orderedNodes)
        {
            graph.Visit(vertex);
            await Pause();
        }
    }
}

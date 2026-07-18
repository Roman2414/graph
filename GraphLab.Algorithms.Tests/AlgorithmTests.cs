using GraphLab.Algorithms;
using GraphLab.Algorithms.Abstractions;
using Xunit;

namespace GraphLab.Algorithms.Tests;

public class AlgorithmTests
{
    private static void RunToCompletion(Algorithm algorithm)
    {
        algorithm.Start();
        var deadline = DateTime.UtcNow.AddSeconds(10);
        while (!algorithm.IsFinished && DateTime.UtcNow < deadline)
        {
            Thread.Sleep(1);
            if (!algorithm.IsFinished)
                algorithm.Step();
        }

        Assert.True(algorithm.IsFinished, "Algorithm did not finish in time.");
    }

    private static TestNetwork BuildNetwork(Action<TestNetwork> configure)
    {
        var graph = new TestNetwork();
        configure(graph);
        return graph;
    }

    [Fact]
    public void BellmanFord_FindsShortestPath()
    {
        var graph = BuildNetwork(g =>
        {
            var a = g.CreateVertex(); a.Id = "A";
            var b = g.CreateVertex(); b.Id = "B";
            var c = g.CreateVertex(); c.Id = "C";
            g.CreateEdge(a, b).Weight = 5;
            g.CreateEdge(b, c).Weight = 3;
        });

        var a = graph.Vertices.Single(v => v.Id == "A");
        var c = graph.Vertices.Single(v => v.Id == "C");
        var alg = new BellmanFord<TestCity, TestRoad>(graph, a, c, () => { });
        RunToCompletion(alg);

        Assert.False(alg.HasNegativeCycle);
        Assert.Equal(8f, alg.ShortestDistance);
    }

    [Fact]
    public void Dijkstra_FindsShortestPath()
    {
        var graph = BuildNetwork(g =>
        {
            var a = g.CreateVertex(); a.Id = "A";
            var b = g.CreateVertex(); b.Id = "B";
            var c = g.CreateVertex(); c.Id = "C";
            g.CreateEdge(a, b).Weight = 2;
            g.CreateEdge(a, c).Weight = 10;
            g.CreateEdge(b, c).Weight = 1;
        });

        var a = graph.Vertices.Single(v => v.Id == "A");
        var c = graph.Vertices.Single(v => v.Id == "C");
        var alg = new Dijkstra<TestCity, TestRoad>(graph, a, c, () => { });
        RunToCompletion(alg);

        Assert.Equal(3f, alg.ShortestDistance);
    }

    [Fact]
    public void ConnectedComponents_FindsTwoComponents()
    {
        var graph = BuildNetwork(g =>
        {
            var a = g.CreateVertex(); a.Id = "A";
            var b = g.CreateVertex(); b.Id = "B";
            g.CreateVertex().Id = "C";
            g.CreateEdge(a, b).Weight = 1;
        });

        var alg = new ConnectedComponents<TestCity, TestRoad>(graph, () => { });
        RunToCompletion(alg);

        Assert.Equal(2, alg.ComponentCount);
        var a = graph.Vertices.Single(v => v.Id == "A");
        var c = graph.Vertices.Single(v => v.Id == "C");
        Assert.Equal(alg.ComponentOf[a], alg.ComponentOf[graph.Vertices.Single(v => v.Id == "B")]);
        Assert.NotEqual(alg.ComponentOf[a], alg.ComponentOf[c]);
    }

    [Fact]
    public void Tarjan_FindsStronglyConnectedComponents()
    {
        var graph = BuildNetwork(g =>
        {
            var a = g.CreateVertex(); a.Id = "A";
            var b = g.CreateVertex(); b.Id = "B";
            g.CreateVertex().Id = "C";
            g.CreateEdge(a, b).Weight = 1;
            g.CreateEdge(b, a).Weight = 1;
        });

        var alg = new TarjanStronglyConnectedComponents<TestCity, TestRoad>(graph, () => { });
        RunToCompletion(alg);

        Assert.Equal(2, alg.ComponentCount);
        var a = graph.Vertices.Single(v => v.Id == "A");
        var b = graph.Vertices.Single(v => v.Id == "B");
        var c = graph.Vertices.Single(v => v.Id == "C");
        Assert.Equal(alg.ComponentOf[a], alg.ComponentOf[b]);
        Assert.NotEqual(alg.ComponentOf[a], alg.ComponentOf[c]);
    }

    [Fact]
    public void BridgeFinding_FindsBridgeInLineGraph()
    {
        var graph = BuildNetwork(g =>
        {
            var a = g.CreateVertex(); a.Id = "A";
            var b = g.CreateVertex(); b.Id = "B";
            var c = g.CreateVertex(); c.Id = "C";
            g.CreateEdge(a, b).Weight = 1;
            g.CreateEdge(b, c).Weight = 1;
        });

        var alg = new BridgeFinding<TestCity, TestRoad>(graph, () => { });
        RunToCompletion(alg);

        Assert.Equal(2, alg.Bridges.Count);
    }

    [Fact]
    public void BridgeFinding_FindsNoBridgeInTriangle()
    {
        var graph = BuildNetwork(g =>
        {
            var a = g.CreateVertex(); a.Id = "A";
            var b = g.CreateVertex(); b.Id = "B";
            var c = g.CreateVertex(); c.Id = "C";
            g.CreateEdge(a, b).Weight = 1;
            g.CreateEdge(b, c).Weight = 1;
            g.CreateEdge(c, a).Weight = 1;
        });

        var alg = new BridgeFinding<TestCity, TestRoad>(graph, () => { });
        RunToCompletion(alg);

        Assert.Empty(alg.Bridges);
    }

    [Fact]
    public void BridgeFinding_IgnoresParallelEdgesBetweenVertices()
    {
        var graph = BuildNetwork(g =>
        {
            var a = g.CreateVertex(); a.Id = "A";
            var b = g.CreateVertex(); b.Id = "B";
            var c = g.CreateVertex(); c.Id = "C";
            g.CreateEdge(a, b).Weight = 1;
            g.CreateEdge(b, a).Weight = 1;
            g.CreateEdge(b, c).Weight = 1;
        });

        var ab = graph.Edges.First(e => e.Source.Id == "A");
        var bc = graph.Edges.First(e => e.Source.Id == "B" && e.Target.Id == "C");

        var alg = new BridgeFinding<TestCity, TestRoad>(graph, () => { });
        RunToCompletion(alg);

        Assert.DoesNotContain(ab, alg.Bridges);
        Assert.Contains(bc, alg.Bridges);
        Assert.Single(alg.Bridges);
    }

    [Fact]
    public void FordFulkerson_ComputesMaxFlow()
    {
        var graph = BuildNetwork(g =>
        {
            var s = g.CreateVertex(); s.Id = "S";
            var a = g.CreateVertex(); a.Id = "A";
            var t = g.CreateVertex(); t.Id = "T";
            g.CreateEdge(s, a).Weight = 10;
            g.CreateEdge(a, t).Weight = 5;
        });

        var s = graph.Vertices.Single(v => v.Id == "S");
        var t = graph.Vertices.Single(v => v.Id == "T");
        var alg = new FordFulkerson<TestCity, TestRoad>(graph, s, t, () => { });
        RunToCompletion(alg);

        Assert.Equal(5f, alg.MaxFlow);
    }

    [Fact]
    public void FordFulkerson_ReturnsZeroWhenSourceEqualsSink()
    {
        var graph = BuildNetwork(g =>
        {
            var s = g.CreateVertex(); s.Id = "S";
            g.CreateEdge(s, s).Weight = 10;
        });

        var s = graph.Vertices.Single();
        var alg = new FordFulkerson<TestCity, TestRoad>(graph, s, s, () => { });
        RunToCompletion(alg);

        Assert.Equal(0f, alg.MaxFlow);
    }

    [Fact]
    public void FordFulkerson_SumsDisjointPaths()
    {
        var graph = BuildNetwork(g =>
        {
            var s = g.CreateVertex(); s.Id = "S";
            var a = g.CreateVertex(); a.Id = "A";
            var b = g.CreateVertex(); b.Id = "B";
            var t = g.CreateVertex(); t.Id = "T";
            g.CreateEdge(s, a).Weight = 10;
            g.CreateEdge(s, b).Weight = 7;
            g.CreateEdge(a, t).Weight = 10;
            g.CreateEdge(b, t).Weight = 7;
        });

        var s = graph.Vertices.Single(v => v.Id == "S");
        var t = graph.Vertices.Single(v => v.Id == "T");
        var alg = new FordFulkerson<TestCity, TestRoad>(graph, s, t, () => { });
        RunToCompletion(alg);

        Assert.Equal(17f, alg.MaxFlow);
    }

    [Fact]
    public void FordFulkerson_UsesBackwardEdgesInResidualGraph()
    {
        var graph = BuildNetwork(g =>
        {
            var s = g.CreateVertex(); s.Id = "S";
            var a = g.CreateVertex(); a.Id = "A";
            var b = g.CreateVertex(); b.Id = "B";
            var t = g.CreateVertex(); t.Id = "T";
            g.CreateEdge(s, a).Weight = 10;
            g.CreateEdge(s, b).Weight = 10;
            g.CreateEdge(a, b).Weight = 10;
            g.CreateEdge(a, t).Weight = 5;
            g.CreateEdge(b, t).Weight = 10;
        });

        var s = graph.Vertices.Single(v => v.Id == "S");
        var t = graph.Vertices.Single(v => v.Id == "T");
        var alg = new FordFulkerson<TestCity, TestRoad>(graph, s, t, () => { });
        RunToCompletion(alg);

        Assert.Equal(15f, alg.MaxFlow);
    }

    [Fact]
    public void FordFulkerson_ReturnsZeroWhenSinkUnreachable()
    {
        var graph = BuildNetwork(g =>
        {
            var s = g.CreateVertex(); s.Id = "S";
            var a = g.CreateVertex(); a.Id = "A";
            var t = g.CreateVertex(); t.Id = "T";
            g.CreateEdge(s, a).Weight = 10;
        });

        var s = graph.Vertices.Single(v => v.Id == "S");
        var t = graph.Vertices.Single(v => v.Id == "T");
        var alg = new FordFulkerson<TestCity, TestRoad>(graph, s, t, () => { });
        RunToCompletion(alg);

        Assert.Equal(0f, alg.MaxFlow);
    }

    [Fact]
    public void TopologicalSorting_OrdersDagCorrectly()
    {
        var graph = BuildNetwork(g =>
        {
            var a = g.CreateVertex(); a.Id = "A";
            var b = g.CreateVertex(); b.Id = "B";
            var c = g.CreateVertex(); c.Id = "C";
            var d = g.CreateVertex(); d.Id = "D";
            g.CreateEdge(a, b).Weight = 1;
            g.CreateEdge(a, c).Weight = 1;
            g.CreateEdge(b, d).Weight = 1;
            g.CreateEdge(c, d).Weight = 1;
        });

        var alg = new TopologicalSorting<TestCity, TestRoad>(graph, () => { });
        RunToCompletion(alg);

        Assert.False(alg.HasCycle);
        Assert.Equal(4, alg.Order.Count);
        var position = alg.Order.Select((vertex, index) => (vertex, index)).ToDictionary(x => x.vertex, x => x.index);
        foreach (var edge in graph.Edges)
            Assert.True(position[edge.Source] < position[edge.Target]);
    }

    [Fact]
    public void TopologicalSorting_DetectsCycle()
    {
        var graph = BuildNetwork(g =>
        {
            var a = g.CreateVertex(); a.Id = "A";
            var b = g.CreateVertex(); b.Id = "B";
            g.CreateEdge(a, b).Weight = 1;
            g.CreateEdge(b, a).Weight = 1;
        });

        var alg = new TopologicalSorting<TestCity, TestRoad>(graph, () => { });
        RunToCompletion(alg);

        Assert.True(alg.HasCycle);
        Assert.Empty(alg.Order);
    }

    [Fact]
    public void ClearEvents_RemovesVertexHandlers()
    {
        var graph = BuildNetwork(g => g.CreateVertex().Id = "A");

        var a = graph.Vertices.Single();
        var count = 0;
        graph.OnVertexVisit += _ => count++;
        graph.Visit(a);
        Assert.Equal(1, count);

        graph.ClearEvents();
        graph.Visit(a);
        Assert.Equal(1, count);
    }
}

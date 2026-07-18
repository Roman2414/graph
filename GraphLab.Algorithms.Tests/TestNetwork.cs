using GraphLab.Algorithms.Abstractions;

namespace GraphLab.Algorithms.Tests;

internal class TestCity(string id) : IVertex
{
    public string Id { get; set; } = id;
}

internal class TestRoad(TestCity source, TestCity target, float weight) : IWeightEdge<TestCity>
{
    public TestCity Source { get; } = source;
    public TestCity Target { get; } = target;
    public float Weight { get; set; } = weight;
}

internal class TestNetwork : WeightedGraph<TestCity, TestRoad>
{
    public override TestCity CreateVertex()
    {
        var city = new TestCity(string.Empty);
        _vertices.Add(city);
        return city;
    }

    public override TestRoad CreateEdge(TestCity source, TestCity target)
    {
        var road = new TestRoad(source, target, 0);
        _edges.Add(road);
        return road;
    }
}

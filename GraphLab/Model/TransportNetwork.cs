using GraphLab.Algorithms.Abstractions;

namespace GraphLab.Model;

public class City(string id) : IVertex
{
    public string Id { get; set; } = id;
    public int? Rank { get; set; } = null;
}

public class Road(City source, City target, float weight) : IWeightEdge<City>
{
    public City Source { get; } = source;
    public City Target { get; } = target;
    public float Weight { get; set; } = weight;
    public bool Marked { get; set; } = false;
}

public class TransportNetwork : WeightedGraph<City, Road>
{
    public override City CreateVertex()
    {
        var city = new City(string.Empty);
        _vertices.Add(city);
        return city;
    }

    public override Road CreateEdge(City source, City target)
    {
        if (!_vertices.Contains(source) || !_vertices.Contains(target))
            throw new ArgumentException("");
        var road = new Road(source, target, 0);
        _edges.Add(road);
        return road;
    }
}

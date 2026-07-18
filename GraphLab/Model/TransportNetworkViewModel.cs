using Blazor.Diagrams;
using Blazor.Diagrams.Core.Models;
using System.Numerics;
using Point = Blazor.Diagrams.Core.Geometry.Point;

namespace GraphLab.Model;

public class TransportNetworkViewModel
{
    private readonly TransportNetwork _graph;
    private readonly Random _random;
    private readonly BlazorDiagram _diagram;
    private readonly Dictionary<City, CityViewModel> _cities = [];
    public Dictionary<City, CityViewModel> Cities => _cities;
    private readonly Dictionary<Road, RoadViewModel> _roads = [];

    public TransportNetworkViewModel(TransportNetwork transportNetwork, BlazorDiagram diagram)
    {
        _random = new Random();
        _graph = transportNetwork;
        _diagram = diagram;

        diagram.RegisterComponent<CityViewModel, CityWidget>();

        Update();
    }

    public void AddCityViewModel(City city, Point point) =>
        _cities.Add(city, _diagram.Nodes.Add(new CityViewModel(city, point)));

    public void AddRoadViewModel(Road road)
    {
        _roads.Add(road, _diagram.Links.Add(new RoadViewModel(road, _cities)));
    }

    public async Task EmulatePhisycs(Func<Task> updateDelegate, CancellationToken cancelationToken)
    {
        do
        {
            foreach (var source in _cities.Keys)
            {
                var sourcePosition = _cities[source].Position;
                var totalForceVector = new Vector2();

                foreach (var target in _graph.Vertices)
                {
                    if (target == source) continue;

                    var targetPosition = _cities[target].Position;
                    var forceVector = new Vector2(
                        (float)(sourcePosition.X - targetPosition.X),
                        (float)(sourcePosition.Y - targetPosition.Y));

                    var edges = _graph.GetEdges(source, target);

                    var forceModule = forceVector.Length() < 250 ? -forceVector.Length() : 0;
                    if (edges.Any())
                        forceModule = forceVector.Length() - edges.Min(road => road.Weight);

                    forceVector *= forceModule / forceVector.Length() / 100;
                    totalForceVector += forceVector;
                }

                _cities[source].Position = new Point(sourcePosition.X - totalForceVector.X, sourcePosition.Y - totalForceVector.Y);
                _cities[source].Refresh();
                _cities[source].RefreshLinks();
            }

            await updateDelegate();
        } while (!cancelationToken.IsCancellationRequested);
    }

    public void Update()
    {
        var edgesToRemove = _roads.Keys.Except(_graph.Edges);
        foreach (var edge in edgesToRemove) RemoveRoad(edge);
        var verteciesToRemove = _cities.Keys.Except(_graph.Vertices);
        foreach (var vertex in verteciesToRemove) RemoveCity(vertex);

        var verteciesToAdd = _graph.Vertices.Except(_cities.Keys);
        foreach (var city in verteciesToAdd)
            AddCityViewModel(city, new Point(_random.Next(100), _random.Next(100)));
        var edgesToAdd = _graph.Edges.Except(_roads.Keys);
        foreach (var road in edgesToAdd)
            AddRoadViewModel(road);

        foreach (var cityVM in _cities.Values) cityVM.RefreshAll();
        foreach (var road in _roads.Keys) _roads[road].Refresh();
    }

    private void RemoveCity(City vertex)
    {
        _diagram.Nodes.Remove(_cities[vertex]);
        _cities.Remove(vertex);
    }

    private void RemoveRoad(Road edge)
    {
        _diagram.Links.Remove(_roads[edge]);
        _roads.Remove(edge);
    }

    public void Update(City city)
    {
        if (!_cities.TryGetValue(city, out var cityNode)) return;
        cityNode.RefreshAll();
    }

    public void Update(Road road)
    {
        if (!_roads.TryGetValue(road, out var roadVM)) return;
        roadVM.Refresh();
    }
}

public class CityViewModel : NodeModel
{
    private readonly City _city;

    public CityViewModel(City city, Point position) : base(position)
    {
        _city = city;
    }

    public string Name
    {
        get => _city.Id;
        set => _city.Id = value;
    }

    public int? Rank => _city.Rank;
    public City City => _city;
    public event Action<CityViewModel>? OnCityClicked;

    public void HandleClick()
    {
        OnCityClicked?.Invoke(this);
    }
}

public class RoadViewModel : LinkModel
{
    private readonly Road _road;

    public RoadViewModel(Road road, Dictionary<City, CityViewModel> citiesViewModels)
        : base(citiesViewModels[road.Source], citiesViewModels[road.Target])
    {
        _road = road;
        AddLabel(road.Weight.ToString("F0"));
        TargetMarker = LinkMarker.Arrow;
    }

    public string Weight => _road.Weight.ToString("F0");

    public override void Refresh()
    {
        Color = _road.Marked ? "#7c3aed" : "#c8d0dc";
        Width = _road.Marked ? 3 : 1.5;
        Labels.Single().Content = _road.Weight.ToString("F0");
        base.Refresh();
    }
}

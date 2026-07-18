namespace GraphLab.Algorithms.Abstractions;

public interface IWeightEdge<out TVertex> : IEdge<TVertex>
    where TVertex : class, IVertex
{
    float Weight { get; }
}

public abstract class WeightedGraph<TVertex, TEdge> : Graph<TVertex, TEdge>
    where TVertex : class, IVertex
    where TEdge : class, IWeightEdge<TVertex>
{
}

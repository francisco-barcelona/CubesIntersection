namespace CubesIntersection.Domain.Abstractions;
public interface IIntersectionPolicy
{
    decimal Epsilon { get; }
    bool IsIntersects(decimal ox, decimal oy, decimal oz);
    bool IsTouching(decimal ox, decimal oy, decimal oz);
}

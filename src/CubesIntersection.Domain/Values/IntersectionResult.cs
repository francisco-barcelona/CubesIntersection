namespace CubesIntersection.Domain.Values;
public readonly record struct IntersectionResult(bool Intersects, bool IsTouching, decimal Volume);

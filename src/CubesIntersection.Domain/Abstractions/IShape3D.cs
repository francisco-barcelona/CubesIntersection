using CubesIntersection.Domain.Values;

namespace CubesIntersection.Domain.Abstractions;

// Domain Abstraction
public interface IShape3D
{
    bool IsValid { get; }
    BoundingBox GetBoundingBox(); // minimal contract
}

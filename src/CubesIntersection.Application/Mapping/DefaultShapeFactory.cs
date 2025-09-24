using CubesIntersection.Contracts.Shapes;
using CubesIntersection.Domain.Abstractions;
using CubesIntersection.Domain.Models.Cube;
using CubesIntersection.Domain.Values;

namespace CubesIntersection.Application.Mapping;
public sealed class DefaultShapeFactory : IShapeFactory
{
    public IShape3D Create(ShapeCommand shape) => shape switch
    {
        CubeCommand c => new Cube(new Vector3(c.X, c.Y, c.Z), c.Edge),
        _ => throw new NotSupportedException($"Shape '{shape.Kind}' is not supported.")
    };
}
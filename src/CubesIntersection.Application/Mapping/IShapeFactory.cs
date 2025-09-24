using CubesIntersection.Contracts.Shapes;
using CubesIntersection.Domain.Abstractions;

namespace CubesIntersection.Application.Mapping;
public interface IShapeFactory
{
    IShape3D Create(ShapeCommand shape);
}

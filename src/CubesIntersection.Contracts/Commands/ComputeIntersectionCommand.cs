using CubesIntersection.Contracts.Shapes;

namespace CubesIntersection.Contracts.Commands;
public sealed record ComputeIntersectionCommand(ShapeCommand A, ShapeCommand B);

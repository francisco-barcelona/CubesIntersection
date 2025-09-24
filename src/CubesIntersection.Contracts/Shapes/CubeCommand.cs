namespace CubesIntersection.Contracts.Shapes;
public sealed record CubeCommand(decimal X, decimal Y, decimal Z, decimal Edge)
    : ShapeCommand(ShapeKind.Cube);

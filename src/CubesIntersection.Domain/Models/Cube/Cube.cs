using CubesIntersection.Domain.Abstractions;
using CubesIntersection.Domain.Values;

namespace CubesIntersection.Domain.Models.Cube;

public sealed class Cube : IShape3D
{
    public Vector3 Center { get; }
    public decimal Edge { get; }
    public bool IsValid => Edge > 0m;

    public Cube(Vector3 center, decimal edge)
    {
        if (edge <= 0m)
            throw new ArgumentOutOfRangeException(nameof(edge), "Edge must be > 0.");

        var half = edge / 2m;

        // Validar que center ± half caben en decimal (evita overflow posterior)
        if (center.X < decimal.MinValue + half || center.X > decimal.MaxValue - half)
            throw new ArgumentOutOfRangeException(nameof(center), center, "X out of range for bounding box.");
        if (center.Y < decimal.MinValue + half || center.Y > decimal.MaxValue - half)
            throw new ArgumentOutOfRangeException(nameof(center), center, "Y out of range for bounding box.");
        if (center.Z < decimal.MinValue + half || center.Z > decimal.MaxValue - half)
            throw new ArgumentOutOfRangeException(nameof(center), center, "Z out of range for bounding box.");

        Center = center;
        Edge = edge;
    }

    public BoundingBox GetBoundingBox()
    {
        var h = Edge / 2m;
        return new BoundingBox(
            new Vector3(Center.X - h, Center.Y - h, Center.Z - h),
            new Vector3(Center.X + h, Center.Y + h, Center.Z + h)
        );
    }
}

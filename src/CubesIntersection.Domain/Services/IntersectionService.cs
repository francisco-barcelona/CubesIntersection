using CubesIntersection.Domain.Abstractions;
using CubesIntersection.Domain.Policies;
using CubesIntersection.Domain.Values;

namespace CubesIntersection.Domain.Services;
// Intersection service (works for any IShape3D using bounding boxes)
public static class IntersectionService
{
    public static IntersectionResult Compute(IShape3D a, IShape3D b, IIntersectionPolicy? policy = null)
    {
        policy ??= DefaultIntersectionPolicy.Instance;

    // By simply knowing the lowest and highest values ​​on each axis, you can form the 8 possible combinations.
    // Center: (0, 0, 0) Edge: 2, so Middle edge = 1
    // Min = (-1, -1, -1)
    // Max = (1, 1, 1)
    // A cube has 8 corners = all combinations of Min or Max on each axis:
    // (X, Y, Z):
    // (-1, -1, -1)(-1, -1, 1)
    // (-1, 1, -1)(-1, 1, 1)
    // (1, -1, -1)(1, -1, 1)
    // (1, 1, -1)(1, 1, 1)

        var boxA = a.GetBoundingBox();
        var boxB = b.GetBoundingBox();

        var ox = Overlap(boxA.Min.X, boxA.Max.X, boxB.Min.X, boxB.Max.X);
        var oy = Overlap(boxA.Min.Y, boxA.Max.Y, boxB.Min.Y, boxB.Max.Y);
        var oz = Overlap(boxA.Min.Z, boxA.Max.Z, boxB.Min.Z, boxB.Max.Z);

        if (ox < -policy.Epsilon || oy < -policy.Epsilon || oz < -policy.Epsilon)
            return new IntersectionResult(false, false, 0m);

        if (policy.IsIntersects(ox, oy, oz))
        {
            var vx = ox > 0 ? ox : 0m;
            var vy = oy > 0 ? oy : 0m;
            var vz = oz > 0 ? oz : 0m;
            return new IntersectionResult(true, false, vx * vy * vz);
        }

        var touching = policy.IsTouching(ox, oy, oz);
        return new IntersectionResult(false, touching, 0m);

        static decimal Overlap(decimal minA, decimal maxA, decimal minB, decimal maxB)
            => decimal.Min(maxA, maxB) - decimal.Max(minA, minB);
    }
}

using CubesIntersection.Domain.Abstractions;

namespace CubesIntersection.Domain.Policies;

public sealed class StrictPolicyZeroEpsilon : IIntersectionPolicy
{
    public decimal Epsilon => 0m;

    public bool IsIntersects(decimal ox, decimal oy, decimal oz)
        => ox > 0 && oy > 0 && oz > 0;

    public bool IsTouching(decimal ox, decimal oy, decimal oz)
    {
        if (ox < 0 || oy < 0 || oz < 0) return false;
        return (ox == 0) || (oy == 0) || (oz == 0);
    }
}

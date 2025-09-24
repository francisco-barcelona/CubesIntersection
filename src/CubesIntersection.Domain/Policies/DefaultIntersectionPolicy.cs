using CubesIntersection.Domain.Abstractions;

namespace CubesIntersection.Domain.Policies;
public sealed class DefaultIntersectionPolicy : IIntersectionPolicy
{
    public static readonly DefaultIntersectionPolicy Instance = new();
    public decimal Epsilon => 1e-9m;

    public bool IsIntersects(decimal ox, decimal oy, decimal oz)
        // TODOS los overlaps deben ser estrictamente mayores que epsilon
        => ox > Epsilon && oy > Epsilon && oz > Epsilon;

    public bool IsTouching(decimal ox, decimal oy, decimal oz)
    {
        // Si alguno es claramente negativo, no tocan: están separados
        if (ox < -Epsilon || oy < -Epsilon || oz < -Epsilon) return false;

        // Touching: no intersectan y al menos un eje está ~0
        return ApproximatelyZero(ox) || ApproximatelyZero(oy) || ApproximatelyZero(oz);
    }

    private bool ApproximatelyZero(decimal v) => decimal.Abs(v) <= Epsilon;
}

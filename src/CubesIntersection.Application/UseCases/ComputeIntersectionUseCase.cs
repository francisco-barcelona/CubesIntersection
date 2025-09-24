using CubesIntersection.Application.Mapping;
using CubesIntersection.Contracts.Commands;
using CubesIntersection.Contracts.Dtos;
using CubesIntersection.Domain.Abstractions;
using CubesIntersection.Domain.Policies;
using CubesIntersection.Domain.Services;

namespace CubesIntersection.Application.UseCases;
public sealed class ComputeIntersectionUseCase(
    IIntersectionPolicy? policy = null,
    IShapeFactory? factory = null)
{
    private readonly IIntersectionPolicy _policy = policy ?? DefaultIntersectionPolicy.Instance;
    private readonly IShapeFactory _factory = factory ?? new DefaultShapeFactory();

    public IntersectionDto Handle(ComputeIntersectionCommand cmd)
    {
        var a = _factory.Create(cmd.A);
        var b = _factory.Create(cmd.B);
        var r = IntersectionService.Compute(a, b, _policy);
        return new IntersectionDto(r.Intersects, r.IsTouching, r.Volume);
    }
}
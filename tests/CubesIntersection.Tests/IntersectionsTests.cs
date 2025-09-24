using CubesIntersection.Application.Mapping;
using CubesIntersection.Application.UseCases;
using CubesIntersection.Contracts.Commands;
using CubesIntersection.Contracts.Shapes;
using CubesIntersection.Domain.Policies;
using Xunit;

namespace CubesIntersection.Tests;

public class IntersectionsTests
{
    // Total intersection
    [Fact]
    public void Identical_Cubes_Should_Fully_Overlap()
    {
        // Arrange
        var useCase = new ComputeIntersectionUseCase();
        var cmd = new ComputeIntersectionCommand(
            new CubeCommand(0,0,0,2),
            new CubeCommand(0,0,0,2)
        );

        // Act
        var dto = useCase.Handle(cmd);

        // Assert
        Assert.True(dto.Intersects);
        Assert.False(dto.IsTouching);
        Assert.Equal(8m, dto.Volume); // 2^3 = 8
    }

    // Partial overlapping in X
    [Fact]
    public void Partial_Overlap_On_X_Should_Compute_Correct_Volume()
    {
        // Arrange
        var useCase = new ComputeIntersectionUseCase();
        var cmd = new ComputeIntersectionCommand(
            new CubeCommand(0,0,0,2),
            new CubeCommand(0.5m,0,0,2)
        );

        // Act
        var dto = useCase.Handle(cmd);

        // Assert
        Assert.True(dto.Intersects);
        Assert.Equal(6m, dto.Volume);
    }

    // No overlapping
    [Fact]
    public void No_Overlap_Should_Return_NoIntersection_And_ZeroVolume()
    {
        // Arrange
        var useCase = new ComputeIntersectionUseCase();
        var cmd = new ComputeIntersectionCommand(
            new CubeCommand(0,0,0,2),
            new CubeCommand(3,0,0,2)
            );

        // Act
        var dto = useCase.Handle(cmd);

        // Assert
        Assert.False(dto.Intersects);
        Assert.False(dto.IsTouching);
        Assert.Equal(0, dto.Volume);
    }

    // Touching by side
    [Fact]
    public void Touching_On_Face_Should_Be_Touching_Not_Intersecting()
    {
        // Arrange
        var useCase = new ComputeIntersectionUseCase();
        var cmd = new ComputeIntersectionCommand(
            new CubeCommand(0,0,0,2),
            new CubeCommand(2,0,0,2)
            );

        // Act
        var dto = useCase.Handle(cmd);

        // Assert
        Assert.False(dto.Intersects);
        Assert.True(dto.IsTouching);
        Assert.Equal(0m, dto.Volume);
    }

    // Touching by edge
    [Fact]
    public void Touching_On_Edge_Should_Be_Touching()
    {
        // Arrange
        var useCase = new ComputeIntersectionUseCase();
        var cmd = new ComputeIntersectionCommand(
            new CubeCommand(0,0,0,2),
            new CubeCommand(2,2,0,2));

        // Act
        var dto = useCase.Handle(cmd);

        // Assert
        Assert.False(dto.Intersects);
        Assert.True(dto.IsTouching);
    }

    // Domain validation. Not valid edge
    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void Invalid_Edge_Should_Throw(decimal edge)
    {
        // Arrange
        var useCase = new ComputeIntersectionUseCase();

        var cmd = new ComputeIntersectionCommand(
            new CubeCommand(0,0,0,edge),
            new CubeCommand(0,0,0,2)
        );

        // Assert
        Assert.Throws<ArgumentOutOfRangeException>(() => useCase.Handle(cmd));
    }

    // Robustness with epsilon (default): near contact should not be counted as intersection
    [Fact]
    public void Near_Border_Should_Not_Be_Touching()
    {
        // Arrange
        var useCase = new ComputeIntersectionUseCase();
        var cmd = new ComputeIntersectionCommand(
            new CubeCommand(0,0,0,2),
            new CubeCommand(2 + 1e-10m, 0,0,2)
        );

        // Act
        var dto = useCase.Handle(cmd);

        // Assert
        Assert.False(dto.Intersects);
        Assert.True(dto.IsTouching);
        Assert.Equal(0m, dto.Volume);
    }

    // Strict policy (epsilon = 0). Not touching.
    [Fact]
    public void StrictPolicy_WithZeroEpsilon_Should_Be_Separate()
    {
        // Arrange
        var strict = new StrictPolicyZeroEpsilon();
        var useCase = new ComputeIntersectionUseCase(strict);
        var cmd = new ComputeIntersectionCommand(
            new CubeCommand(0,0,0,2),
            new CubeCommand(2 + 1e-10m,0,0,2)
            );

        // Act
        var dto = useCase.Handle(cmd);

        // Assert
        Assert.False(dto.Intersects);
        Assert.False(dto.IsTouching); // No epsilon, separated
        Assert.Equal(0m, dto.Volume);
    }

    // Big values
    [Fact]
    public void Large_Values_Should_Be_Handled()
    {
        // Arrange
        var useCase = new ComputeIntersectionUseCase();
        var cmd = new ComputeIntersectionCommand(
            new CubeCommand(1_000_000m,0,0, 1_000_100m),
            new CubeCommand(1_000_100m, 0, 0, 1_000_000m)
            );

        // Act
        var dto = useCase.Handle(cmd);

        // Assert
        Assert.True(dto.Volume >= 0m);
    }

    // Cube fully inside another (same center)
    [Fact]
    public void Inner_Cube_Fully_Contained_Should_Intersect_With_Inner_Volume()
    {
        // Arrange
        var useCase = new ComputeIntersectionUseCase();
        var outer = new ComputeIntersectionCommand(
            new CubeCommand(0,0,0,4),
            new CubeCommand(0,0,0,2)
        );

        // Act
        var dto = useCase.Handle(outer);

        // Assert
        Assert.True(dto.Intersects);
        Assert.False(dto.IsTouching);
        Assert.Equal(8m, dto.Volume); // intersection = small cube
    }

    // Cube fully inside another (offset)
    [Fact]
    public void Inner_Cube_Offset_But_Contained_Should_Intersect_With_Inner_Volume()
    {
        // Arrange
        var useCase = new ComputeIntersectionUseCase();
        var cmd = new ComputeIntersectionCommand(
            new CubeCommand(0,0,0,4),
            new CubeCommand(0.5m, -0.5m,0.25m,2)
        );

        // Act
        var dto = useCase.Handle(cmd);


        // Assert
        Assert.True(dto.Intersects);
        Assert.False(dto.IsTouching);
        Assert.Equal(8m, dto.Volume); // small cube
    }

    [Fact]
    public void Decimal_Overflow_When_Center_Is_MaxValue_Should_Be_Rejected()
    {
        // Arrange
        var useCase = new ComputeIntersectionUseCase();
        var cmd = new ComputeIntersectionCommand(
            new CubeCommand(decimal.MaxValue,0,0,2),
            new CubeCommand(0, 0, 0, 2)
        );

        // Assert
        Assert.Throws<ArgumentOutOfRangeException>(() => useCase.Handle(cmd));
    }

    [Fact]
    public void Decimal_Overflow_When_Center_Is_MinValue_Should_Be_Rejected()
    {
        // Arrange
        var useCase = new ComputeIntersectionUseCase();
        var cmd = new ComputeIntersectionCommand(
            new CubeCommand(decimal.MinValue, 0, 0, 2),
            new CubeCommand(0, 0, 0, 2)
        );

        // Assert
        Assert.Throws<ArgumentOutOfRangeException>(() => useCase.Handle(cmd));
    }

    // Fake shape not supported simulating a non implemented sphere
    private sealed record FakeShape(decimal X, decimal Y, decimal Z) : ShapeCommand((ShapeKind)999);

    [Fact]
    public void DefaultShapeFactory_Should_Throw_For_Unsupported_Shape()
    {
        // Arrange
        var factory = new DefaultShapeFactory();
        var weird = new FakeShape(0, 0, 0);

        // Act
        var ex = Assert.Throws<NotSupportedException>(() => factory.Create(weird));

        // Assert
        Assert.Contains("not supported", ex.Message, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void UseCase_Should_Propagate_NotSupported_When_Shape_Is_Unsupported()
    {
        // Arrange
        var useCase = new ComputeIntersectionUseCase();
        var cmd = new ComputeIntersectionCommand(
            A: new FakeShape(0, 0, 0),      // not supported
            B: new CubeCommand(0, 0, 0, 2)  // supported
        );

        // Act & Assert
        var ex = Assert.Throws<NotSupportedException>(() => useCase.Handle(cmd));
        Assert.Contains("not supported", ex.Message, StringComparison.OrdinalIgnoreCase);
    }
}

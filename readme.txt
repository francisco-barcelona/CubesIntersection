CubesIntersection Solution

What is this?

A .NET 8 solution that determines whether two 3D shapes (currently cubes) intersect and, if so, computes the intersection volume.
Clear abstractions in the domain.
Use of SOLID principles and DDD-lite concepts.
A clean separation between Domain, Application, and Contracts.
Meaningful unit tests as executable specification.

Domain model
Vector3
Value object for 3D coordinates.

Cube
Value object with Center and Edge.
Invariants: Edge > 0 and Center ± Edge/2 must stay inside the decimal range.
Provides its BoundingBox (Min/Max points) so the intersection logic only works with axis-aligned boxes.

BoundingBox
Defined by Min and Max 3D points. From these two, all 8 corners can be derived.

IntersectionResult
Value object with:
Intersects: true when overlap volume > 0
IsTouching: true when shapes touch (face/edge/vertex) but volume = 0
Volume: intersection volume (0 if none)

IntersectionService (Domain Service)
Computes overlaps on each axis and builds an IntersectionResult.

IIntersectionPolicy
Abstraction for tolerance rules.

Default: decimal precision, Epsilon = 1e-9m.
Custom policies can be injected (e.g. strict epsilon = 0).

Contracts
Polymorphic commands/DTOs so the system can scale beyond cubes.

ShapeCommand (abstract)
Base record for shape inputs.

CubeCommand
Record with (X, Y, Z, Edge).

ComputeIntersectionCommand
Accepts two ShapeCommands (A and B).

IntersectionDto
Immutable record returned by the use case.

Application
IShapeFactory / DefaultShapeFactory
Translates ShapeCommand DTOs into IShape3D domain objects.
Supports CubeCommand now, but easily extendable (Sphere, Cylinder…).

ComputeIntersectionUseCase
Orchestrates the process:
Creates domain objects from contracts via IShapeFactory.
Uses IntersectionService to compute the result with the chosen policy.
Returns an IntersectionDto.

Design choices
Precision: decimal with configurable epsilon to avoid floating-point artifacts.
Value Objects: Cube and Vector3 are immutable and validated at construction.
Domain Service: Encapsulates the intersection logic.
Policy abstraction: IIntersectionPolicy allows plugging different tolerance rules.
Extensibility: Thanks to ShapeCommand + IShapeFactory, supporting new shapes is straightforward.

No UI: The focus is architecture and tests. A console or UI layer could be added later.

Tests
The solution includes xUnit tests that cover:
- Full overlap (identical cubes).
- Partial overlap with correct volume calculation.
- No overlap (separated cubes).
- Touching cases (face, edge, vertex).
- Invalid cube edge length throws exception.
- Overflow inputs (decimal.MaxValue, decimal.MinValue) are rejected.
- Symmetry (Compute(a,b) == Compute(b,a)).
- Robustness with epsilon tolerance.
- Custom strict policy (epsilon = 0).
- Unsupported shapes throw NotSupportedException.

Future extension
Add new shapes (Sphere, Cylinder, …) by:
Creating new ShapeCommand in Contracts.
Adding a corresponding IShape3D implementation in Domain.
Extending DefaultShapeFactory.

File Directory

CubesIntersection/
├─ src/
│  ├─ CubesIntersection.Domain/                 # Domain: VO, entities, services and policies (without dependencies)
│  │  ├─ Abstractions/
│  │  │  ├─ IShape3D.cs
│  │  │  └─ IIntersectionPolicy.cs
│  │  ├─ Values/
│  │  │  ├─ Vector3.cs
│  │  │  ├─ BoundingBox.cs
│  │  │  └─ IntersectionResult.cs
│  │  ├─ Models/
│  │  │  └─ Cube/
│  │  │     └─ Cube.cs
│  │  ├─ Policies/
│  │  │  └─ DefaultIntersectionPolicy.cs
│  │  └─ Services/
│  │     └─ IntersectionService.cs
│  │
│  ├─ CubesIntersection.Contracts/              # Contracts: DTOs/Commands (without dependencies)
│  │  ├─ Commands/
│  │  │  └─ ComputeIntersectionCommand.cs
│  │  ├─ Dtos/
│  │  │  └─ IntersectionDto.cs
│  │  └─ Shapes/
│  │     ├─ ShapeKind.cs
│  │     ├─ ShapeCommand.cs
│  │     └─ CubeCommand.cs … (others may be added)
│  │     
│  │
│  ├─ CubesIntersection.Application/            # Application: Use cases + mappings (depends on Domain and Contracts)
│     ├─ Mapping/
│     │  ├─ IShapeFactory.cs
│     │  └─ DefaultShapeFactory.cs
│     └─ UseCases/
│        └─ ComputeIntersectionUseCase.cs
└─ tests/
   └─ CubesIntersection.Tests/                  # Tests (xUnit)
      ├─ ComputeIntersectionUseCaseTests.cs
      └─ ShapeFactoryTests.cs

namespace CubesIntersection.Domain.Values;

// Reuseable bounding box VO
public readonly record struct BoundingBox(Vector3 Min, Vector3 Max);

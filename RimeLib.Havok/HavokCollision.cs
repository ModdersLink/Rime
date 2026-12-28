namespace RimeLib.Havok;

/// <summary>The collision shapes in a HavokPhysicsData resource and the Frostbite wrapper around its packfiles.</summary>
public sealed record HavokCollision(List<hkpCollisionShape> Shapes, hkpPhysicsWrapper Wrapper);

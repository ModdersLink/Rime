using System.Numerics;

namespace RimeLib.UI.Engine;

/// <summary>
/// A mesh placed in the world.
/// </summary>
public sealed class SceneObject(string p_Name, Mesh p_Mesh, Matrix4x4 p_Transform)
{
    public string Name { get; } = p_Name;
    public Mesh Mesh { get; } = p_Mesh;
    public Matrix4x4 Transform { get; } = p_Transform;

    /// <summary>
    /// Helpers such as the grid draw like any object but do not count towards the scene's bounds.
    /// </summary>
    public bool IsHelper { get; init; }

    public BoundingBox Bounds => Mesh.Bounds.Transform(Transform);
}

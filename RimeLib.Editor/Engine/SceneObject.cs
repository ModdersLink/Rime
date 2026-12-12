using System;
using System.Numerics;

namespace RimeLib.Editor.Engine;

/// <summary>
/// A mesh placed in the world.
/// </summary>
public sealed class SceneObject(string p_Name, Mesh p_Mesh, Matrix4x4 p_Transform)
{
    private Matrix4x4 m_Transform = p_Transform;

    /// <summary>
    /// Raised after the object changes (so far only its transform).
    /// </summary>
    public event EventHandler? Changed;

    public string Name { get; } = p_Name;
    public Mesh Mesh { get; } = p_Mesh;

    public Matrix4x4 Transform
    {
        get => m_Transform;
        set
        {
            if (m_Transform == value)
                return;

            m_Transform = value;
            Changed?.Invoke(this, EventArgs.Empty);
        }
    }

    /// <summary>
    /// Helpers such as the grid draw like any object but do not count towards the scene's bounds.
    /// </summary>
    public bool IsHelper { get; init; }

    public BoundingBox Bounds => Mesh.Bounds.Transform(Transform);
}

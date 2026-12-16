using System;
using System.Collections.Generic;
using System.Numerics;

namespace RimeLib.Editor.Engine;

/// <summary>
/// A mesh placed in the world.
/// </summary>
public sealed class SceneObject(string p_Name, Mesh p_Mesh, Matrix4x4 p_Transform)
{
    private Matrix4x4 m_Transform = p_Transform;

    private bool m_IsVisible = true;
    private float m_Opacity = 1f;
    private bool m_IsLocked;

    /// <summary>
    /// Raised after the object changes: its transform, visibility, opacity or lock.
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

    /// <summary>Hidden objects aren't drawn or picked.</summary>
    public bool IsVisible
    {
        get => m_IsVisible;
        set => Set(ref m_IsVisible, value);
    }

    /// <summary>0 (invisible) to 1 (opaque). Below 1 the object is blended over the opaque ones and doesn't hide what's behind it.</summary>
    public float Opacity
    {
        get => m_Opacity;
        set => Set(ref m_Opacity, System.Math.Clamp(value, 0f, 1f));
    }

    /// <summary>Locked objects can be selected but not moved: the gizmo leaves them where they are.</summary>
    public bool IsLocked
    {
        get => m_IsLocked;
        set => Set(ref m_IsLocked, value);
    }

    /// <summary>Whatever the object stands for (e.g. a level placement), for whoever built the scene.</summary>
    public object? Tag { get; init; }

    private void Set<T>(ref T p_Field, T p_Value)
    {
        if (EqualityComparer<T>.Default.Equals(p_Field, p_Value))
            return;

        p_Field = p_Value;
        Changed?.Invoke(this, EventArgs.Empty);
    }

    /// <summary>
    /// Helpers such as the grid draw like any object but do not count towards the scene's bounds.
    /// </summary>
    public bool IsHelper { get; init; }

    public BoundingBox Bounds => Mesh.Bounds.Transform(Transform);
}

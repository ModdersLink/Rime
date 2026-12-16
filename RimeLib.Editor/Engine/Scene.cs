using System;
using System.Collections.Generic;
using System.Numerics;

namespace RimeLib.Editor.Engine;

/// <summary>
/// Everything the viewports draw. One scene is shared by every viewport, so a change shows in all of them.
/// </summary>
public sealed class Scene
{
    private readonly List<SceneObject> m_Objects = [];

    public IReadOnlyList<SceneObject> Objects => m_Objects;

    /// <summary>
    /// Raised after any change, to the object list or to an object; viewports redraw on it.
    /// </summary>
    public event EventHandler? Changed;

    public void Add(SceneObject p_Object)
    {
        m_Objects.Add(p_Object);
        p_Object.Changed += OnObjectChanged;
        OnChanged();
    }

    public bool Remove(SceneObject p_Object)
    {
        if (!m_Objects.Remove(p_Object))
            return false;

        p_Object.Changed -= OnObjectChanged;
        OnChanged();
        return true;
    }

    /// <summary>Adds many objects, raising <see cref="Changed"/> once.</summary>
    public void AddRange(IEnumerable<SceneObject> p_Objects)
    {
        var s_Count = m_Objects.Count;
        foreach (var s_Object in p_Objects)
        {
            m_Objects.Add(s_Object);
            s_Object.Changed += OnObjectChanged;
        }

        if (m_Objects.Count != s_Count)
            OnChanged();
    }

    /// <summary>Removes every object that matches, raising <see cref="Changed"/> once; returns how many.</summary>
    public int RemoveAll(Predicate<SceneObject> p_Match)
    {
        var s_Removed = 0;
        for (var i = m_Objects.Count - 1; i >= 0; --i)
        {
            if (!p_Match(m_Objects[i]))
                continue;

            m_Objects[i].Changed -= OnObjectChanged;
            m_Objects.RemoveAt(i);
            ++s_Removed;
        }

        if (s_Removed > 0)
            OnChanged();
        return s_Removed;
    }

    /// <summary>
    /// Runs <paramref name="p_Change"/> (e.g. hiding thousands of objects) raising <see cref="Changed"/> once at the end.
    /// </summary>
    public void Batch(Action p_Change)
    {
        ++m_BatchDepth;
        try
        {
            p_Change();
        }
        finally
        {
            if (--m_BatchDepth == 0 && m_ChangedInBatch)
            {
                m_ChangedInBatch = false;
                Changed?.Invoke(this, EventArgs.Empty);
            }
        }
    }

    /// <summary>Asks viewports to draw again although no object changed, e.g. when a texture has loaded.</summary>
    public void Invalidate() => OnChanged();

    private int m_BatchDepth;
    private bool m_ChangedInBatch;

    private void OnObjectChanged(object? p_Sender, EventArgs p_Args) => OnChanged();

    private void OnChanged()
    {
        if (m_BatchDepth > 0)
            m_ChangedInBatch = true;
        else
            Changed?.Invoke(this, EventArgs.Empty);
    }

    /// <summary>
    /// The bounds of every visible non-helper object, or a unit box around the origin when there is none.
    /// </summary>
    public BoundingBox GetBounds()
    {
        var s_Bounds = BoundingBox.Empty;
        foreach (var s_Object in m_Objects)
        {
            if (!s_Object.IsHelper && s_Object.IsVisible)
                s_Bounds = s_Bounds.Union(s_Object.Bounds);
        }

        return s_Bounds.IsEmpty ? new BoundingBox(-Vector3.One, Vector3.One) : s_Bounds;
    }

    /// <summary>
    /// A grid and a test cube standing on it.
    /// </summary>
    public static Scene CreateDefault()
    {
        var s_Scene = new Scene();
        s_Scene.Add(new SceneObject("Grid", Mesh.CreateGrid(10, 1f), Matrix4x4.Identity) { IsHelper = true });
        s_Scene.Add(new SceneObject("Cube", Mesh.CreateCube(1f, new Vector3(0.8f, 0.55f, 0.25f)),
            Matrix4x4.CreateTranslation(0, 0.5f, 0)));
        return s_Scene;
    }
}

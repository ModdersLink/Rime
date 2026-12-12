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

    private void OnObjectChanged(object? p_Sender, EventArgs p_Args) => OnChanged();

    private void OnChanged() => Changed?.Invoke(this, EventArgs.Empty);

    /// <summary>
    /// The bounds of every non-helper object, or a unit box around the origin when there is none.
    /// </summary>
    public BoundingBox GetBounds()
    {
        var s_Bounds = BoundingBox.Empty;
        foreach (var s_Object in m_Objects)
        {
            if (!s_Object.IsHelper)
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

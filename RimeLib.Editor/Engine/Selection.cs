using System;
using System.Collections.Generic;
using System.Linq;

namespace RimeLib.Editor.Engine;

/// <summary>
/// The selected objects. Shared by every view of a scene (viewports, and later outliner and property
/// window), which redraw on <see cref="Changed"/>.
/// </summary>
public sealed class Selection
{
    private readonly HashSet<SceneObject> m_Objects = [];

    public event EventHandler? Changed;

    public IReadOnlyCollection<SceneObject> Objects => m_Objects;

    /// <summary>The selected objects the gizmo may move: those that aren't locked.</summary>
    public IReadOnlyList<SceneObject> Movable => m_Objects.Where(p_Object => !p_Object.IsLocked).ToList();

    public bool Contains(SceneObject p_Object) => m_Objects.Contains(p_Object);

    /// <summary>
    /// Replaces the selection with <paramref name="p_Objects"/>.
    /// </summary>
    public void Set(IEnumerable<SceneObject> p_Objects)
    {
        var s_New = new HashSet<SceneObject>(p_Objects);
        if (s_New.SetEquals(m_Objects))
            return;

        m_Objects.Clear();
        m_Objects.UnionWith(s_New);
        OnChanged();
    }

    public void Add(IEnumerable<SceneObject> p_Objects)
    {
        var s_Count = m_Objects.Count;
        m_Objects.UnionWith(p_Objects);
        if (m_Objects.Count != s_Count)
            OnChanged();
    }

    /// <summary>
    /// Selects the object if it is not selected, and deselects it if it is.
    /// </summary>
    public void Toggle(SceneObject p_Object)
    {
        if (!m_Objects.Remove(p_Object))
            m_Objects.Add(p_Object);

        OnChanged();
    }

    public void Clear()
    {
        if (m_Objects.Count == 0)
            return;

        m_Objects.Clear();
        OnChanged();
    }

    private void OnChanged() => Changed?.Invoke(this, EventArgs.Empty);
}

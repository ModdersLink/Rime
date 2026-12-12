using System.Linq;
using System.Numerics;
using RimeLib.Editor.Engine;

namespace RimeLib.Tests.Engine;

/// <summary>
/// The default scene (grid + cube at (0, 0.5, 0)) seen through a camera framing the cube.
/// </summary>
internal static class EngineTestScene
{
    public static readonly Vector2 ViewportSize = new(800, 600);

    public static (Scene Scene, SceneObject Cube) Create()
    {
        var s_Scene = Scene.CreateDefault();
        return (s_Scene, s_Scene.Objects.Single(p_Object => p_Object.Name == "Cube"));
    }

    public static Camera CameraOn(ViewportKind p_Kind, SceneObject p_Object)
    {
        var s_Camera = new Camera(p_Kind);
        s_Camera.Frame(p_Object.Bounds);
        return s_Camera;
    }
}

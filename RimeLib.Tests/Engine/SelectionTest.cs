using RimeLib.Editor.Engine;
using Xunit;

namespace RimeLib.Tests.Engine;

public class SelectionTest
{
    [Fact]
    public void Changed_IsRaisedOnlyWhenTheSelectionChanges()
    {
        var (s_Scene, s_Cube) = EngineTestScene.Create();
        var s_Other = new SceneObject("Other", s_Cube.Mesh, s_Cube.Transform);
        s_Scene.Add(s_Other);

        var s_Selection = new Selection();
        var s_Changes = 0;
        s_Selection.Changed += (_, _) => s_Changes++;

        s_Selection.Set([s_Cube]);          // change
        s_Selection.Set([s_Cube]);          // same
        s_Selection.Toggle(s_Other);        // change: both
        s_Selection.Toggle(s_Cube);         // change: other
        s_Selection.Add([s_Cube, s_Other]); // change: both
        s_Selection.Add([s_Cube]);          // same
        s_Selection.Set([s_Other, s_Cube]); // same
        s_Selection.Clear();                // change
        s_Selection.Clear();                // same

        Assert.Equal(5, s_Changes);
        Assert.Empty(s_Selection.Objects);
    }
}

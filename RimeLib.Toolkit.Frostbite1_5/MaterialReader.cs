using RimeLib.Shader.Frostbite1_5;
using RimeLib.Toolkit.Authoring;

namespace RimeLib.Toolkit.Frostbite1_5;

public static class MaterialReader
{
    public static List<(string Shader, IReadOnlyList<MaterialPass> Passes)> Log = [];
    public static bool IsUnseen(string p_Shader, IReadOnlyList<MaterialPass> p_Passes) => false;
    public static (ImportedMaterial Material, int Set, int DetailSet) Read(string p_Shader, IReadOnlyList<MaterialPass> p_Passes)
    {
        Log.Add((p_Shader, p_Passes));
        return (new ImportedMaterial(p_Shader, null, null, null, false, false), 0, 0);
    }
}

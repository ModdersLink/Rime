using System.IO;
using RimeLib.Cmd.Attributes;
using RimeLib.Cmd.Contexts;

namespace RimeLib.Cmd.Commands.SbBuilding
{
    /// <summary>
    /// Gives the converted closures the meshes that baked lightmaps light, for a source level whose own are filled by
    /// live radiosity. The textures are the level's: its static light's irradiance and direction (StaticEnlightenData)
    /// and its sky visibility (EnlightenDataAsset); without all four the game lights these meshes by the probes too.
    /// </summary>
    [CommandDescription("Has converted closures light the meshes in the file by baked lightmaps. Needs set_light_probes or set_live_radiosity.")]
    public class SetLightmapsCommand : Command
    {
        // A LightMapInstance as Frostbite 2 stores it, after the atlas' width and height.
        private const int c_HeaderSize = 8, c_InstanceSize = 88;

        [CommandArgument(Description = "The atlas' width and height, 4 bytes each, then per mesh 88 bytes: the GUID of its mesh asset, 12 floats of its transform, 4 of the transform and 2 of the translation from its lightmap UVs to the atlas.")]
        public FileInfo? File { get; set; }

        public override bool Execute(ref ExecutionContext p_Context, TextWriter p_Writer)
        {
            if (File is not { Exists: true } || File.Length <= c_HeaderSize || (File.Length - c_HeaderSize) % c_InstanceSize != 0)
            {
                p_Writer.WriteLine($"'{File}' is not a file of lightmap instances, {c_InstanceSize} bytes each after the atlas' size.");
                return false;
            }

            ((SbBuildingContext)p_Context).Lightmaps = System.IO.File.ReadAllBytes(File.FullName);
            p_Writer.WriteLine($"Lightmaps of {(File.Length - c_HeaderSize) / c_InstanceSize} meshes.");
            return true;
        }
    }
}

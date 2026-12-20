using System;
using System.IO;
using RimeLib.Cmd.Attributes;
using RimeLib.Cmd.Contexts;
using RimeLib.Frostbite.Core;
using RimeLib.Texture.Images;

namespace RimeLib.Cmd.Commands.BundleBuilding
{
    [CommandDescription("Generates a new texture resource and chunks from a DDS texture and adds it to this bundle.")]
    public class AddDdsTextureCommand : Command
    {
        [CommandArgument(Description = "The name of the resource asset to create.")]
        public string? AssetName { get; set; }
        
        [CommandArgument(Description = "The path to the DDS texture.")]
        public FileInfo? FilePath { get; set; }
        
        [CommandArgument(Description = "Whether this texture should use sRGB gamma. Defaults to 'false'.", Optional = true)]
        public bool SrgbGamma { get; set; } = false;

        [CommandArgument(Description = "Whether the texture is streamable. Defaults to 'true'. Use 'false' for a texture shipped self-contained in a mod bundle.", Optional = true)]
        public bool Streaming { get; set; } = true;

        [CommandArgument(Description = "Whether this is a normal map (uses NormalDXT1/DXN formats). Defaults to 'false'.", Optional = true)]
        public bool NormalMap { get; set; } = false;

        // The engine's texture pools gate on the group name, and "Default" is not one the game knows,
        // so a texture under a new name that has no mounted original to copy the group from is never
        // uploaded by the pool.
        [CommandArgument(Description = "TextureGroup override, e.g. 'AtlasTextureGro'. Defaults to the mounted original's group, or 'Default'.", Optional = true)]
        public string? TextureGroup { get; set; }

        public override bool Execute(ref ExecutionContext p_Context, TextWriter p_Writer)
        {
            if (!FilePath!.Exists)
            {
                p_Writer.WriteLine("The specified file could not be found.");
                return false;
            }

            try
            {
                var s_Image = ImageImport.DecodeDds(File.ReadAllBytes(FilePath.FullName), NormalMap);
                s_Image.Options = (Streaming ? TextureOptions.Streaming : TextureOptions.None) | (SrgbGamma ? TextureOptions.SrgbGamma : TextureOptions.None);

                // Textures must always be compressed so set the flag in the GUID.
                var s_ChunkId = new GUID(Guid.NewGuid());
                s_ChunkId.SetCompressionFlag(true);
                s_Image.ChunkId = s_ChunkId;

                ((BundleBuildingContext)p_Context).AddTexture(AssetName!, s_Image, TextureGroup);
            }
            catch (Exception s_Error) when (s_Error is InvalidDataException or ArgumentException)
            {
                p_Writer.WriteLine($"{FilePath.Name}: {s_Error.Message}");
                return false;
            }

            return true;
        }
    }
}

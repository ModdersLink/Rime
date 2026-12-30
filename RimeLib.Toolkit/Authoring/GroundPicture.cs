using RimeLib.Content.Building;
using RimeLib.Content.Mounting;
using RimeLib.Toolkit.Building;

namespace RimeLib.Toolkit.Authoring;

/// <param name="Id">The partition that the texture gets.</param>
/// <param name="Name">The texture's name. It ends in _n for a normal map.</param>
/// <param name="File">A PNG or DDS file in the folder of the request.</param>
public sealed record GroundPictureRequest(Guid Id, string Name, string? File);

/// <summary>Makes a texture for the ground from a picture of the author, in the bundle of a superbundle of its own.</summary>
public static class GroundPicture
{
    /// <summary>Writes the superbundle under the output folder.</summary>
    public static void Build(IEngineMounter p_Mounter, string p_Superbundle, GroundPictureRequest p_Request, string? p_Folder, string p_Output)
    {
        var s_File = File.ReadAllBytes(StoredFile.Find(p_Folder, p_Request.File, "picture", "The request names no picture.",
            "A picture of this project is missing on the server. Choose its file again."));

        try
        {
            var s_Texture = EngineInterfaceRegistry.Create<IAssetPartitions>(p_Mounter.GetEngineType()).GroundTexture(p_Request.Id, p_Request.Name, s_File);
            var s_Bundle = BundleBuilder.Create(p_Superbundle).WithPartition(s_Texture.Partition).WithResource(s_Texture.Resource).WithChunk(s_Texture.Chunk);
            SuperbundleOutput.Write(SuperbundleBuilder.Create(p_Mounter.GetEngineType(), p_Superbundle).WithBundle(s_Bundle.Build()), p_Output, p_Superbundle, p_Mounter);
        }
        catch (InvalidDataException s_Error)
        {
            throw new BuildException(BuildError.InvalidInput, s_Error.Message, Field: "picture");
        }
    }
}

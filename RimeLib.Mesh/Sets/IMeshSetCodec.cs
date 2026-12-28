using System.Collections.Generic;
using System.IO;
using RimeLib.Content.Mounting;
using RimeLib.Frostbite;

namespace RimeLib.Mesh.Sets;

/// <summary>A MeshSet resource's payload and its meta.</summary>
public sealed record MeshSetPayload(byte[] Data, byte[] Meta)
{
    public static MeshSetPayload Read(IResourceObject p_Resource)
    {
        if (!p_Resource.TryGetMeta(out var s_Meta))
            throw new InvalidDataException("a MeshSet without meta");

        return new MeshSetPayload(p_Resource.ReadAll(), s_Meta);
    }
}

/// <summary>
/// Reads an engine's MeshSet into a <see cref="MeshSetModel"/> and writes it back. A codec refuses
/// what the model cannot hold, so a payload written from a decoded one with that payload as the
/// template is the same bytes.
/// </summary>
public interface IMeshSetCodec : IEngineInterface
{
    /// <summary>The LODs this engine's MeshSet has room for.</summary>
    int MaxLodCount { get; }

    /// <summary>The vertex usages this engine names.</summary>
    IReadOnlyCollection<VertexUsage> Usages { get; }

    /// <summary>The bytes of a composite subset's part mask, one bit per part.</summary>
    int PartMaskSize { get; }

    /// <summary>
    /// The vertex layout a mesh of the kind built from authored parts is written in, the one this engine's mesh shaders
    /// are compiled for, and the most bones a skinned subset's palette holds. The surfaces of reticles are compiled for another
    /// layout. None where the engine has no such layout.
    /// </summary>
    (VertexLayout Layout, int MaxPaletteBones)? AuthoredFormat(MeshKind p_Kind, bool p_IsReticle = false, bool p_HasCover = false);

    /// <summary>The layout of a subset with positions alone, which draws the shadows of a mesh of the kind. None where the engine has no such layout.</summary>
    VertexLayout? DepthFormat(MeshKind p_Kind);

    MeshSetModel Decode(MeshSetPayload p_Payload);

    /// <param name="p_Template">
    /// A payload of the same MeshSet whose fields the model does not hold are kept, LOD by LOD and
    /// subset by subset, where the engine has such fields. Without one they get the values most
    /// meshes have.
    /// </param>
    MeshSetPayload Encode(MeshSetModel p_Model, MeshSetPayload? p_Template = null);

    /// <summary>The hash a shader database names the vertex declaration the subset is written with by.</summary>
    uint DeclarationHash(MeshSubsetModel p_Subset);

    /// <summary>A vertex declaration as a shader database stores it, as a subset's elements and streams.</summary>
    (IReadOnlyList<VertexElement> Elements, IReadOnlyList<VertexStream> Streams) ReadDeclaration(byte[] p_Declaration);
}

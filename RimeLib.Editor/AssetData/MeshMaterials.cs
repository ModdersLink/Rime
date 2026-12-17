using RimeLib.Editor.Engine;
using RimeLib.Editor.Levels;
using RimeLib.Editor.Sessions;
using RimeLib.Frostbite.Core;
using RimeLib.Serialization;
using RimeLib.Shader;
using RimeLib.Texture.Images;

namespace RimeLib.Editor.AssetData;

/// <summary>The textures one of a mesh's materials uses, by resource name; either may be missing.</summary>
public sealed record MaterialTextureNames(string? Diffuse, string? Normal);

/// <summary>
/// Finds the textures of a mesh's materials (by MeshAsset material index), looking in this order:
/// <list type="number">
/// <item>the mounted MeshVariationDatabases: their default entry (no variation) for the mesh lists each
/// material's texture parameters (how Frostbite 2 levels keep them);</item>
/// <item>the MeshAsset's own materials' shader texture parameters;</item>
/// <item>the textures the material's shader binds, from the mounted shader databases (a ShaderGraph compiled
/// with its textures names none in data: the shader database lists them).</item>
/// <item>textures named like the material's shader or the mesh, in its folder: the <c>_d</c> texture whose name
/// is the longest start of theirs (<c>vehicleshed_mp_mesh</c> → <c>vehicleshed_d</c>), and its <c>_n</c>. Some
/// shaders (compiled ShaderGraphs) don't name their textures in data at all.</item>
/// </list>
/// Works by type and field names, so it serves every engine whose types use them.
/// </summary>
public sealed class MeshMaterialResolver
{
    private static readonly string[] s_DiffuseNames = ["Diffuse", "MainDiffuse", "MainTexture", "BaseTexture", "ColorTexture", "DiffuseMap", "DiffuseTexture", "BaseColor", "Color", "Albedo", "TileDiffuse", "DiffuseAtlas"];
    private static readonly string[] s_NormalNames = ["Normal", "MainNormal", "NormalMap", "NormalTexture", "TileNormal", "NormalAtlas"];

    private readonly GameSession m_Session;
    private readonly Lazy<Dictionary<GUID, object>> m_Variations;
    private readonly Lazy<Dictionary<string, List<string>>> m_FolderTextures;
    private readonly Lazy<Dictionary<string, IReadOnlyList<string>>> m_ShaderTextures;
    private readonly List<string> m_Problems = [];

    public MeshMaterialResolver(GameSession p_Session)
    {
        m_Session = p_Session;
        m_ShaderTextures = new Lazy<Dictionary<string, IReadOnlyList<string>>>(IndexShaderTextures, LazyThreadSafetyMode.ExecutionAndPublication);
        m_Variations = new Lazy<Dictionary<GUID, object>>(IndexVariations, LazyThreadSafetyMode.ExecutionAndPublication);
        m_FolderTextures = new Lazy<Dictionary<string, List<string>>>(IndexFolderTextures, LazyThreadSafetyMode.ExecutionAndPublication);
    }

    /// <summary>One entry per material of the mesh's MeshAsset (none when it isn't mounted).</summary>
    public IReadOnlyList<MaterialTextureNames> Resolve(string p_Mesh)
    {
        var s_Partition = m_Session.TryGetPartition(p_Mesh);
        var s_Materials = s_Partition is null ? [] : Ebx.Refs(Ebx.Field(s_Partition.PrimaryInstance, "Materials")).ToList();
        m_Variations.Value.TryGetValue(s_Partition?.PartitionGuid ?? GUID.Empty, out var s_Entry);
        var s_EntryMaterials = Ebx.Items(Ebx.Field(s_Entry, "Materials")).ToList();

        var s_ByMesh = ByName(p_Mesh);

        var s_Result = new List<MaterialTextureNames>();
        for (var i = 0; i < System.Math.Max(s_Materials.Count, 1); ++i)
        {
            var s_Parameters = new List<(string Name, string Texture)>();

            // 1. The variation database's material: matched by the material it names, else by position.
            if (s_EntryMaterials.Count > 0)
            {
                var s_Id = i < s_Materials.Count ? s_Materials[i].InstanceId : null;
                var s_Match = s_EntryMaterials.FirstOrDefault(p_M => s_Id is not null && Ebx.Field(p_M, "Material") is CtrRefBase s_Ref && s_Ref.InstanceId.Equals(s_Id))
                              ?? (i < s_EntryMaterials.Count ? s_EntryMaterials[i] : null);
                s_Parameters.AddRange(Textures(Ebx.Field(s_Match, "TextureParameters")));
            }

            // 2. The MeshAsset's own material.
            var s_Material = s_Partition is not null && i < s_Materials.Count
                ? s_Partition.Instances.FirstOrDefault(p_I => p_I.InstanceId.Equals(s_Materials[i].InstanceId))
                : null;
            if (s_Parameters.Count == 0 && s_Material is not null)
                s_Parameters.AddRange(Textures(Ebx.Field(Ebx.Field(s_Material, "Shader"), "TextureParameters")));

            var s_Diffuse = Pick(s_Parameters, s_DiffuseNames, "diffuse", "_d") ?? OnlyColor(s_Parameters);
            var s_Normal = Pick(s_Parameters, s_NormalNames, "normal", "_n");

            // 3. The textures the shader database lists for the material's shader.
            var s_ShaderName = ShaderName(s_Material);
            if ((s_Diffuse is null || s_Normal is null) && s_ShaderName is not null &&
                m_ShaderTextures.Value.TryGetValue(s_ShaderName, out var s_Bound))
            {
                s_Diffuse ??= PickBySuffix(s_Bound, "_d");
                s_Normal ??= PickBySuffix(s_Bound, "_n");
            }

            // 4. Textures named like the material's shader, else like the mesh.
            if (s_Diffuse is null)
            {
                var s_ByName = s_ShaderName is not null && ByName(s_ShaderName) is { Diffuse: not null } s_ByShader ? s_ByShader : s_ByMesh;
                s_Diffuse = s_ByName.Diffuse;
                s_Normal ??= s_ByName.Normal;
            }

            s_Result.Add(new MaterialTextureNames(s_Diffuse, s_Normal));
        }

        return s_Result;
    }

    /// <summary>
    /// Reads a texture for drawing: the largest mip level no bigger than <paramref name="p_MaxSize"/> and the
    /// smaller ones, block-compressed formats kept as they are, others decoded to 8-bit RGBA.
    /// </summary>
    public static MeshTextureImage? ReadImage(GameSession p_Session, string p_Name, int p_MaxSize, CancellationToken p_Cancel)
    {
        var s_Data = p_Session.Readers.Read<TextureData>(p_Session, p_Name, p_Cancel);
        return ToImage(s_Data, p_MaxSize) ?? throw new InvalidDataException(
            s_Data.Warnings.Count > 0 ? string.Join(" ", s_Data.Warnings) : "It has no texels.");
    }

    /// <summary>See <see cref="ReadImage"/>; null when the texture has no texels (its chunk isn't mounted).</summary>
    public static MeshTextureImage? ToImage(TextureData p_Data, int p_MaxSize)
    {
        if (p_Data.Layers.Count == 0 || p_Data.Layers[0].Count == 0)
            return null;

        var s_Surfaces = p_Data.Layers[0];
        var s_First = 0;
        while (s_First < s_Surfaces.Count - 1 && System.Math.Max(s_Surfaces[s_First].Width, s_Surfaces[s_First].Height) > p_MaxSize)
            ++s_First;
        var s_Top = s_Surfaces[s_First];

        // Mip levels must halve from the top one; stop at a gap.
        var s_Levels = new List<TextureSurface>();
        for (var m = s_First; m < s_Surfaces.Count; ++m)
        {
            var s_Surface = s_Surfaces[m];
            if (s_Surface.Width != System.Math.Max(1, s_Top.Width >> (m - s_First)) || s_Surface.Height != System.Math.Max(1, s_Top.Height >> (m - s_First)))
                break;
            s_Levels.Add(s_Surface);
        }

        var s_Encoding = p_Data.Format is TexturePixelFormat.NormalDxt5 or TexturePixelFormat.NormalDxt5Rga
            ? NormalEncoding.AlphaGreen
            : NormalEncoding.RedGreen;

        MeshTextureFormat? s_Compressed = p_Data.Format switch
        {
            TexturePixelFormat.Dxt1 or TexturePixelFormat.NormalDxt1 => MeshTextureFormat.Bc1,
            TexturePixelFormat.Dxt1A => MeshTextureFormat.Bc1,
            TexturePixelFormat.Dxt3 => MeshTextureFormat.Bc2,
            TexturePixelFormat.Dxt5 or TexturePixelFormat.NormalDxt5 or TexturePixelFormat.NormalDxt5Rga => MeshTextureFormat.Bc3,
            TexturePixelFormat.Dxt5A => MeshTextureFormat.Bc4,
            TexturePixelFormat.Dxn or TexturePixelFormat.NormalDxn => MeshTextureFormat.Bc5,
            TexturePixelFormat.Bc7 => MeshTextureFormat.Bc7,
            _ => null,
        };

        if (s_Compressed is { } s_Format)
        {
            return new MeshTextureImage(s_Format, s_Top.Width, s_Top.Height, s_Levels.Select(p_S => p_S.Data.ToArray()).ToList())
            {
                HasAlpha = p_Data.Format is TexturePixelFormat.Dxt1A or TexturePixelFormat.Dxt3 or TexturePixelFormat.Dxt5 or TexturePixelFormat.Bc7,
                NormalEncoding = s_Encoding,
            };
        }

        var s_Mips = new List<byte[]>();
        var s_HasAlpha = false;
        foreach (var s_Surface in s_Levels)
        {
            var s_Texels = TexelDecoder.Decode(p_Data.Format, s_Surface);
            s_HasAlpha = (s_Texels.Channels & TexelChannels.A) != 0;
            s_Mips.Add(s_Texels.Rgba8 ?? ToBytes(s_Texels));
        }

        return new MeshTextureImage(MeshTextureFormat.Rgba8, s_Top.Width, s_Top.Height, s_Mips) { HasAlpha = s_HasAlpha, NormalEncoding = s_Encoding };
    }

    private static byte[] ToBytes(DecodedTexels p_Texels)
    {
        var s_Floats = p_Texels.RgbaF!;
        var s_Bytes = new byte[s_Floats.Length];
        for (var i = 0; i < s_Floats.Length; ++i)
            s_Bytes[i] = (byte)(System.Math.Clamp(float.IsNaN(s_Floats[i]) ? 0 : s_Floats[i], 0, 1) * 255 + 0.5f);
        return s_Bytes;
    }

    /// <summary>Shader databases that couldn't be read (their shaders' textures are then looked up by name only).</summary>
    public IReadOnlyList<string> Problems
    {
        get
        {
            lock (m_Problems)
                return m_Problems.ToList();
        }
    }

    /// <summary>
    /// The mounted colour textures the shader database lists for a shader, best first: its <c>_d</c> textures, then
    /// its <c>_c</c> ones (terrain layers use both), each the surface's own before masks, details and placeholders.
    /// None when the shader isn't listed.
    /// </summary>
    public IReadOnlyList<string> ShaderColourTextures(string p_Shader) =>
        m_ShaderTextures.Value.TryGetValue(p_Shader, out var s_Bound)
            ? BySuffix(s_Bound, "_d").Concat(BySuffix(s_Bound, "_c")).Select(Existing).OfType<string>().Distinct(StringComparer.OrdinalIgnoreCase).ToList()
            : [];

    // Words in a texture's name that mark it as a mask, detail or placeholder rather than the surface's own.
    private static readonly string[] s_SecondaryWords = ["mask", "detail", "dirt", "default", "dummy", "black", "white"];

    /// <summary>
    /// The mounted texture ending in <paramref name="p_Suffix"/> among a shader's, preferring the surface's own over
    /// masks, details and placeholders.
    /// </summary>
    private string? PickBySuffix(IReadOnlyList<string> p_Textures, string p_Suffix) =>
        BySuffix(p_Textures, p_Suffix).Select(Existing).FirstOrDefault(p_T => p_T is not null);

    /// <summary>The textures ending in <paramref name="p_Suffix"/>, the surface's own first, mounted or not.</summary>
    private static IEnumerable<string> BySuffix(IReadOnlyList<string> p_Textures, string p_Suffix)
    {
        var s_Candidates = p_Textures.Where(p_T => p_T.EndsWith(p_Suffix, StringComparison.OrdinalIgnoreCase)).ToList();
        var s_Own = s_Candidates.Where(p_T =>
        {
            var s_Name = p_T[(p_T.LastIndexOf('/') + 1)..];
            return !s_SecondaryWords.Any(p_W => s_Name.Contains(p_W, StringComparison.OrdinalIgnoreCase));
        });
        return s_Own.Concat(s_Candidates.Except(s_Own));
    }

    /// <summary>The textures every mounted shader database binds, by shader name (any case).</summary>
    private Dictionary<string, IReadOnlyList<string>> IndexShaderTextures()
    {
        var s_Index = new Dictionary<string, IReadOnlyList<string>>(StringComparer.OrdinalIgnoreCase);
        if (!EngineInterfaceRegistry.IsSupported<IShaderResolver>(m_Session.Engine))
            return s_Index;

        foreach (var (s_Name, s_Resource) in m_Session.Assets.Resources)
        {
            if (s_Resource.FirstVariant?.GetResourceType() != Content.Frostbite.ResourceType.IShaderDatabase)
                continue;

            try
            {
                var s_Resolver = EngineInterfaceRegistry.Create<IShaderResolver>(m_Session.Engine);
                s_Resolver.Initialize(s_Resource.FirstVariant, m_Session.Mounter, m_Session.Types);
                foreach (var (s_Shader, s_Textures) in s_Resolver.GetTexturesByShader())
                    s_Index.TryAdd(s_Shader, s_Textures.ToList());
            }
            catch (Exception s_Ex)
            {
                lock (m_Problems)
                    m_Problems.Add($"Shader database {s_Name} couldn't be read: {s_Ex.Message}");
            }
        }

        return s_Index;
    }

    /// <summary>The name of the shader a MeshAsset material uses, if it's mounted.</summary>
    private string? ShaderName(object? p_Material) =>
        Ebx.Field(Ebx.Field(p_Material, "Shader"), "Shader") is CtrRefBase { } s_Ref && !s_Ref.IsNull() &&
        m_Session.Mounter.TryGetPartitionByGuid(s_Ref.PartitionGuid, out var s_Name, out _)
            ? s_Name
            : null;

    /// <summary>
    /// The <c>_d</c> texture in <paramref name="p_Asset"/>'s folder whose name (without <c>_d</c>) is the longest
    /// start of the asset's name (without <c>_mesh</c>), and the <c>_n</c> next to it, else the <c>_n</c> found the same way.
    /// </summary>
    private MaterialTextureNames ByName(string p_Asset)
    {
        var s_Slash = p_Asset.LastIndexOf('/');
        if (!m_FolderTextures.Value.TryGetValue(s_Slash < 0 ? "" : p_Asset[..s_Slash], out var s_Textures))
            return new MaterialTextureNames(null, null);

        var s_Name = p_Asset[(s_Slash + 1)..];
        if (s_Name.EndsWith("_mesh", StringComparison.OrdinalIgnoreCase))
            s_Name = s_Name[..^5];

        string? Best(string p_Suffix) => s_Textures
            .Where(p_T => p_T.EndsWith(p_Suffix, StringComparison.OrdinalIgnoreCase))
            .Select(p_T => (Texture: p_T, Stem: p_T[(s_Slash + 1)..^p_Suffix.Length]))
            .Where(p_T => p_T.Stem.Length >= 4 && s_Name.StartsWith(p_T.Stem, StringComparison.OrdinalIgnoreCase))
            .OrderByDescending(p_T => p_T.Stem.Length)
            .Select(p_T => p_T.Texture)
            .FirstOrDefault();

        var s_Diffuse = Best("_d");
        var s_Normal = s_Diffuse is not null && Existing(s_Diffuse[..^2] + "_n") is { } s_Beside ? s_Beside : Best("_n");
        return new MaterialTextureNames(s_Diffuse, s_Normal);
    }

    /// <summary>Every mounted <c>_d</c> and <c>_n</c> resource, by folder.</summary>
    private Dictionary<string, List<string>> IndexFolderTextures()
    {
        var s_Index = new Dictionary<string, List<string>>(StringComparer.OrdinalIgnoreCase);
        foreach (var s_Name in m_Session.Assets.Resources.Select(p_R => p_R.Key))
        {
            if (!s_Name.EndsWith("_d", StringComparison.OrdinalIgnoreCase) && !s_Name.EndsWith("_n", StringComparison.OrdinalIgnoreCase))
                continue;

            var s_Slash = s_Name.LastIndexOf('/');
            var s_Folder = s_Slash < 0 ? "" : s_Name[..s_Slash];
            if (!s_Index.TryGetValue(s_Folder, out var s_List))
                s_Index[s_Folder] = s_List = [];
            s_List.Add(s_Name);
        }

        return s_Index;
    }

    /// <summary>The default (unvaried) entry of every mounted MeshVariationDatabase, by its mesh's partition.</summary>
    private Dictionary<GUID, object> IndexVariations()
    {
        var s_Index = new Dictionary<GUID, object>();
        foreach (var s_Name in m_Session.Assets.Partitions.Select(p_P => p_P.Key).Where(p_N => p_N.Contains("meshvariationdb", StringComparison.OrdinalIgnoreCase)).ToList())
        {
            DatabasePartitionBase? s_Database;
            try
            {
                s_Database = m_Session.TryGetPartition(s_Name);
            }
            catch (Exception)
            {
                continue;
            }

            if (s_Database is null)
                continue;

            foreach (var s_Entry in s_Database.Instances.Where(p_I => Ebx.IsA(p_I, "MeshVariationDatabaseEntry")))
            {
                if (Ebx.Field(s_Entry, "VariationAssetNameHash") is uint s_Hash && s_Hash != 0)
                    continue;
                if (Ebx.Field(s_Entry, "Mesh") is CtrRefBase s_Mesh)
                    s_Index.TryAdd(s_Mesh.PartitionGuid, s_Entry);
            }
        }

        return s_Index;
    }

    /// <summary>A material's texture parameters whose texture is mounted, as (parameter name, texture name).</summary>
    private IEnumerable<(string Name, string Texture)> Textures(object? p_Parameters)
    {
        foreach (var s_Parameter in Ebx.Items(p_Parameters))
        {
            if (Ebx.Field(s_Parameter, "ParameterName") is not string s_Name || Ebx.Field(s_Parameter, "Value") is not CtrRefBase s_Value)
                continue;
            if (m_Session.Mounter.TryGetPartitionByGuid(s_Value.PartitionGuid, out var s_Texture, out _) && Existing(s_Texture) is { } s_Resource)
                yield return (s_Name, s_Resource);
        }
    }

    /// <summary>The texture of the best-named parameter: a known name, then any with the word (not a detail map), then the suffix.</summary>
    private static string? Pick(List<(string Name, string Texture)> p_Parameters, string[] p_Names, string p_Word, string p_Suffix)
    {
        foreach (var s_Name in p_Names)
        {
            var s_Found = p_Parameters.FirstOrDefault(p_P => p_P.Name.Equals(s_Name, StringComparison.OrdinalIgnoreCase));
            if (s_Found.Texture is not null)
                return s_Found.Texture;
        }

        return p_Parameters.FirstOrDefault(p_P => p_P.Name.Contains(p_Word, StringComparison.OrdinalIgnoreCase) && !p_P.Name.Contains("detail", StringComparison.OrdinalIgnoreCase)).Texture
               ?? p_Parameters.FirstOrDefault(p_P => p_P.Texture.EndsWith(p_Suffix, StringComparison.OrdinalIgnoreCase)).Texture;
    }

    // Parameter and texture names of what isn't a surface's colour.
    private static readonly string[] s_NotColorWords = ["normal", "spec", "mask", "detail", "dirt", "soot", "env", "cube", "gloss", "height", "bump"];
    private static readonly string[] s_NotColorSuffixes = ["_n", "_s", "_m", "_spec", "_mask"];

    /// <summary>
    /// For a material none of whose parameters is named as a diffuse (an advert's <c>Texture2</c>): its first
    /// texture that isn't a normal, specular, mask or environment map, by parameter and texture name.
    /// </summary>
    private static string? OnlyColor(List<(string Name, string Texture)> p_Parameters) =>
        p_Parameters.FirstOrDefault(p_P =>
        {
            var s_Texture = p_P.Texture[(p_P.Texture.LastIndexOf('/') + 1)..];
            return !s_NotColorWords.Any(p_W => p_P.Name.Contains(p_W, StringComparison.OrdinalIgnoreCase) || s_Texture.Contains(p_W, StringComparison.OrdinalIgnoreCase))
                   && !s_NotColorSuffixes.Any(p_S => s_Texture.EndsWith(p_S, StringComparison.OrdinalIgnoreCase));
        }).Texture;

    private string? Existing(string p_Texture) =>
        m_Session.Mounter.TryGetResource(p_Texture, out _) ? p_Texture
        : m_Session.Mounter.TryGetResource(p_Texture.ToLowerInvariant(), out _) ? p_Texture.ToLowerInvariant()
        : null;
}

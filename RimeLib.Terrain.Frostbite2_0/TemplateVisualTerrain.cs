using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Numerics;
using RimeLib.Content.Frostbite;
using RimeLib.Content.Mounting;
using RimeLib.Frostbite;
using RimeLib.IO;
using RimeLib.IO.Conversion;
using RimeLib.Terrain.Frostbite2_0.Frostbite.TerrainMask;
using RimeLib.Terrain.Frostbite2_0.Frostbite.VisualTerrain;
using RimeLib.Terrain.Resources;

namespace RimeLib.Terrain.Frostbite2_0;

/// <summary>
/// Gives a Frostbite 2 terrain the visuals of one of the engine's own: its visual terrain, renamed to draw
/// the terrain's streaming tree, with the meshes scattered that are asked for, and decals. Frostbite 2 draws terrain and
/// its decals with shaders generated per level, looked up by name, so the terrain draws with the
/// template's layers once the template's shaders are in the level's shader database
/// (build_shader_database with the template's terrain as an always-held prefix). The decals are the
/// terrain's own, converted from its engine and drawn with the template's decal shaders alike in
/// name, or decals with no geometry when none are given.
/// The terrain's mask, when the bundle holds its streaming tree, is given the template's layers:
/// the engine draws a part of the ground with the first combination holding every layer there, so
/// each layer becomes the template layer that leaves the most nodes such a combination with a
/// surface draw, and an exact one where it can.
/// </summary>
public class TemplateVisualTerrain : ITemplateVisualTerrain
{
    private const string c_Visual = ".visual";
    private const string c_StreamingTree = ".StreamingTree";
    private const string c_Decals = ".Decals";

    public EngineType[] GetSupportedEngines() => new[] { EngineType.Frostbite2_0 };

    public IReadOnlyList<GeneratedResource>? Build(TemplateVisualTerrainRequest p_Request, TextWriter p_Writer)
    {
        var s_Out = new List<GeneratedResource>();
        var s_Game = p_Request.TemplateGame;
        var s_Template = p_Request.Template;

        VisualTerrain s_Visual;
        // Some variants hand back a big-endian reader; the resource is little-endian on PC.
        using (var s_Reader = s_Template.GetReader())
        {
            s_Reader.Endianness = Endianness.LittleEndian;
            s_Visual = new VisualTerrain(s_Reader);
        }

        var s_TemplateDecals = s_Visual.DecalsResourceName;
        s_Visual.StreamingTreeResourceName = p_Request.Terrain + c_StreamingTree;
        s_Visual.DecalsResourceName = p_Request.Terrain + c_Decals;
        Grow(s_Visual, p_Request.Growth, p_Request.LevelOffset);

        foreach (var s_Method in s_Visual.TerrainLayerCombinationDraws.SelectMany(p_D => p_D.Surface3dDrawMethods))
            s_Method.Level = (byte)System.Math.Max(s_Method.Level + p_Request.LevelOffset, 0);

        if (p_Request.EveryNearDraw)
            AddNearDraws(s_Visual);

        if (!s_Visual.Serialize(out var s_VisualData))
        {
            p_Writer.WriteLine("The visual terrain did not serialize.");
            return null;
        }

        var s_Name = p_Request.Terrain.ToLowerInvariant();
        if (p_Request.OwnVisual != null)
        {
            if (OwnVisual(p_Request, s_Visual, p_Writer) is not { } s_Own)
                return null;
            s_VisualData = s_Own;
        }

        s_Out.Add(new GeneratedResource(s_Name + c_Visual, s_VisualData, ResourceType.VisualTerrain, null));
        if (p_Request.OwnVisual == null && MapLayers(p_Request.BundleResources, s_Name + c_StreamingTree.ToLowerInvariant(), s_Visual, p_Writer) is { } s_Tree)
            s_Out.Add(s_Tree);

        if (!s_Game.TryGetResource(s_TemplateDecals.ToLowerInvariant(), out var s_DecalsResource))
        {
            p_Writer.WriteLine($"The template's game has no decals '{s_TemplateDecals}'.");
            return null;
        }

        var s_Converter = new TerrainDecalsConverter();
        TerrainDecalsResource s_TemplateDecalsData;
        using (var s_Reader = s_DecalsResource.FirstVariant.GetReader())
            s_TemplateDecalsData = s_Converter.Read(s_Reader);

        var s_Builder = new TerrainDecalsBuilder(s_TemplateDecalsData);
        s_Builder.AddDecals(p_Request.Decals, p_Request.Height);
        if (p_Request.OpenWater is { } s_Water)
            s_Builder.AddWater(s_Water);
        var s_Decals = s_Builder.Build();
        if (p_Request.OwnDecals != null)
        {
            if (OwnDecals(p_Request, s_TemplateDecalsData, p_Writer) is not { } s_Own)
                return null;
            s_Decals = s_Own;
        }

        var s_Stream = new MemoryStream();
        using (var s_Writer = new RimeWriter(s_Stream))
            s_Converter.Write(s_Writer, s_Decals);
        s_Out.Add(new GeneratedResource(s_Name + c_Decals.ToLowerInvariant(), s_Stream.ToArray(), ResourceType.TerrainDecals, null));

        // The permutations sit beside the folder of the default surface shader (Levels/MP_007/Terrain/MP_007__...).
        var s_Folder = s_Visual.SurfaceShaderName.ToLowerInvariant();
        s_Folder = s_Folder[..s_Folder.LastIndexOf('/')];
        s_Folder = s_Folder[..(s_Folder.LastIndexOf('/') + 1)];
        p_Writer.WriteLine(p_Request.OwnVisual == null
            ? $"'{s_Name}' draws with '{p_Request.TemplateName}''s {s_Visual.Layers.Length} layer(s) and {s_Visual.TerrainLayerCombinationDraws.Length} combination(s); " +
              $"hold its shaders under '{s_Folder}' in the shader database."
            : $"'{s_Name}' draws with its own layers and '{p_Request.TemplateName}''s default surface shader; hold that under '{s_Folder}' in the shader database.");
        return s_Out;
    }

    /// <summary>
    /// Spreads what is given over the layers instead of what the template has there. How each mesh is drawn is taken
    /// from the template, and so are the quadtree levels, for its shaders only write the masks of some layers in each.
    /// </summary>
    public static void Grow(VisualTerrain p_Visual, IReadOnlyDictionary<int, IReadOnlyList<TerrainGrowth>> p_Growth, int p_LevelOffset)
    {
        var s_All = p_Visual.Layers.SelectMany(p_L => p_L.ScatteringTypes).ToList();
        foreach (var (i, s_Layer) in p_Visual.Layers.Index())
        {
            var s_Own = s_Layer.ScatteringTypes;
            s_Layer.ScatteringTypes = s_Own.Length == 0 ? [] : p_Growth.GetValueOrDefault(i, []).Select(p_G =>
            {
                bool Is(MeshScatteringType p_Type) => p_Type.MeshName.Equals(p_G.Like ?? p_G.Mesh, StringComparison.OrdinalIgnoreCase);
                var s_Same = Array.Find(s_Own, Is);
                var s_Levels = s_Same ?? s_Own[0];
                (s_Same ?? s_All.Find(Is) ?? throw new InvalidDataException($"The template does not spread '{p_G.Like ?? p_G.Mesh}'.")).Serialize(out var s_Data);
                var s_Type = new MeshScatteringType();
                s_Type.Deserialize(s_Data!);
                if (p_G.Like != null)
                    s_Type.MeshName = p_G.Mesh;

                (s_Type.Density, s_Type.MinMask, s_Type.MaxMask) = (p_G.Density, p_G.MinMask, p_G.MaxMask);
                (s_Type.MinScaleX, s_Type.MinScaleY, s_Type.MaxScaleX, s_Type.MaxScaleY) = (p_G.MinScale, p_G.MinScale, p_G.MaxScale, p_G.MaxScale);
                s_Type.FirstSpawnLevel = (sbyte)System.Math.Max(s_Levels.FirstSpawnLevel + p_LevelOffset, 0);
                s_Type.SpawnLevelCount = s_Levels.SpawnLevelCount;
                return s_Type;
            }).ToArray();
        }

        if (p_Growth.Count == 0)
            return;

        foreach (var s_Draw in p_Visual.TerrainLayerCombinationDraws)
        {
            s_Draw.MeshScatteringMaskScaleLevelEnd = (byte)System.Math.Max(s_Draw.MeshScatteringMaskScaleLevelEnd + p_LevelOffset, 0);
            foreach (var s_Method in s_Draw.MeshScatteringMaskScaleDrawMethods)
                s_Method.Level = (byte)System.Math.Max(s_Method.Level + p_LevelOffset, 0);
        }

        SkipLevelsWithoutMeshes(p_Visual);
    }

    /// <summary>
    /// Has the draws write no mask in the quadtree levels where none of the layers they write it for spreads a mesh.
    /// The engine never ends the build of a cell that has masks but no mesh, and with a few of them nothing at all grows.
    /// </summary>
    internal static void SkipLevelsWithoutMeshes(VisualTerrain p_Visual)
    {
        bool Spreads(byte p_Layer, int p_Level) =>
            p_Visual.Layers[p_Layer].ScatteringTypes.Any(p_T => p_Level >= p_T.FirstSpawnLevel && p_Level < p_T.FirstSpawnLevel + p_T.SpawnLevelCount);

        foreach (var s_Draw in p_Visual.TerrainLayerCombinationDraws)
        {
            // Each method holds until the level of the next one.
            var s_Result = new List<MeshScatteringMaskScaleMethod>();
            foreach (var (i, s_Method) in s_Draw.MeshScatteringMaskScaleDrawMethods.Index())
            {
                var s_End = i + 1 < s_Draw.MeshScatteringMaskScaleDrawMethods.Length ? s_Draw.MeshScatteringMaskScaleDrawMethods[i + 1].Level : s_Draw.MeshScatteringMaskScaleLevelEnd;
                for (int s_Level = s_Method.Level, s_First = s_Level; s_Level < s_End; ++s_Level)
                {
                    var s_Order = s_Method.OutputLayerOrder.Any(p_L => Spreads(p_L, s_Level)) ? s_Method.OutputLayerOrder : [];
                    if (s_Level > s_First && s_Order.Length == s_Result[^1].OutputLayerOrder.Length)
                        continue;

                    s_Result.Add(new MeshScatteringMaskScaleMethod
                    {
                        MaskedTerrainLayerIndices = s_Method.MaskedTerrainLayerIndices,
                        OutputLayerOrder = s_Order,
                        ShaderName = s_Method.ShaderName,
                        DestructionMaskEnable = s_Method.DestructionMaskEnable,
                        Level = (byte)s_Level,
                    });
                }
            }

            s_Draw.MeshScatteringMaskScaleDrawMethods = s_Result.ToArray();
        }
    }

    /// <summary>Takes the scattered meshes that are not among those the bundle can draw off the layers, for the engine takes each to be loaded; their names.</summary>
    public static IReadOnlyList<string> LeaveOutMissingMeshes(VisualTerrain p_Terrain, IEnumerable<string> p_Drawn)
    {
        var s_Held = p_Drawn.ToHashSet(StringComparer.OrdinalIgnoreCase);
        var s_Missing = p_Terrain.Layers.SelectMany(p_L => p_L.ScatteringTypes).Select(p_T => p_T.MeshName).Where(p_N => !s_Held.Contains(p_N)).Distinct().ToList();
        foreach (var s_Layer in p_Terrain.Layers)
            s_Layer.ScatteringTypes = s_Layer.ScatteringTypes.Where(p_T => s_Held.Contains(p_T.MeshName)).ToArray();
        return s_Missing;
    }

    /// <summary>
    /// The terrain's own visual terrain in this engine's layout, its layer combinations drawn with
    /// its own shaders under their moved names; its mask keeps its layers.
    /// </summary>
    private static byte[]? OwnVisual(TemplateVisualTerrainRequest p_Request, VisualTerrain p_Template, TextWriter p_Writer)
    {
        var s_Engine = p_Request.OwnEngine;
        if (!EngineInterfaceRegistry.IsSupported<IVisualTerrain>(s_Engine) || !EngineInterfaceRegistry.IsSupported<ITerrainLayerCombinations>(s_Engine)
            || !EngineInterfaceRegistry.Create<IVisualTerrain>(s_Engine).ReadVisualTerrain(p_Request.OwnVisual!, p_Request.OwnGame!, out var s_Visual)
            || s_Visual?.Conversion is null
            || !EngineInterfaceRegistry.Create<ITerrainLayerCombinations>(s_Engine).ReadLayerCombinations(p_Request.OwnLayerCombinations!, out var s_Combinations)
            || s_Combinations is null)
        {
            p_Writer.WriteLine($"Visual terrain of {s_Engine} is not converted.");
            return null;
        }

        var s_Converted = FromSource(s_Visual, s_Combinations, p_Template.StreamingTreeResourceName, p_Template.DecalsResourceName, p_Template.SurfaceShaderName,
            p_N => Moved(p_Request, p_N), p_Request.Keep3d, p_Request.Scattering, p_Writer);
        foreach (var s_Mesh in LeaveOutMissingMeshes(s_Converted, p_Request.BundleResources.Keys.Intersect(p_Request.ScatteredMeshes, StringComparer.OrdinalIgnoreCase)))
            p_Writer.WriteLine($"SCATTER LEFT OUT '{s_Mesh}': the bundle has not got that mesh with shaders that draw it scattered; see scatter_meshes.");
        var s_Folders = s_Converted.TerrainLayerCombinationDraws
            .SelectMany(p_D => p_D.Surface2dDrawMethods.Select(p_M => p_M.ShaderName).Concat(p_D.Surface3dDrawMethods.Select(p_M => p_M.ShaderName))
                .Concat(p_D.MeshScatteringMaskScaleDrawMethods.Select(p_M => p_M.ShaderName)))
            .Select(p_N => p_N.ToLowerInvariant())
            .Select(p_N => p_N[..(p_N.LastIndexOf('/') + 1)]).Distinct();
        p_Writer.WriteLine($"Own layers: hold their shaders under '{string.Join("', '", s_Folders)}' in the shader database (add_converted_shaders); the mask keeps its layers.");
        var s_Added = AddExactSubsets(s_Converted);
        p_Writer.WriteLine($"Own layers: {s_Added} combination(s) added for layer sets only a larger one held.");
        SkipLevelsWithoutMeshes(s_Converted);
        return s_Converted.Serialize(out var s_Exact) ? s_Exact : null;
    }

    /// <summary>
    /// Another engine's visual terrain and the draws of its layer combinations as this engine's, drawing the given
    /// streaming tree and decals with the terrain's own layers and shaders, under their names here, the destruction
    /// mask flag each draw's. The meshes scattered on the layers and the mask scale methods, which only scattering
    /// uses, are kept on request, the scattering buffers scaled by the source's factor: this engine has none of its
    /// own. The 3d methods are kept on request, their shaders the level then has to hold too.
    /// </summary>
    /// <param name="p_Visual">The source's visual terrain, with its <see cref="VisualTerrainInfo.Conversion"/>.</param>
    /// <param name="p_Combinations">The source's layer combinations and their draws.</param>
    /// <param name="p_ShaderName">A shader's or mesh's name here.</param>
    public static VisualTerrain FromSource(VisualTerrainInfo p_Visual, VisualTerrainInfo p_Combinations, string p_StreamingTree, string p_Decals,
        string p_SurfaceShader, Func<string, string> p_ShaderName, bool p_Keep3d, bool p_Scattering, TextWriter p_Log)
    {
        var s_Source = p_Visual.Conversion!;
        if (p_Scattering)
        {
            foreach (var s_Warning in s_Source.Warnings)
                p_Log.WriteLine($"SCATTER: {s_Warning}");
        }

        var s_Visual = new VisualTerrain
        {
            MeshScatteringCellFov = s_Source.MeshScatteringCellFov,
            MeshScatteringCellMaskSamplesPerSide = s_Source.MeshScatteringCellMaskSamplesPerSide,
            MeshScatteringInstancePoolSize = p_Scattering ? Scaled(s_Source.MeshScatteringInstancePoolSize, s_Source) : s_Source.MeshScatteringInstancePoolSize,
            MeshScatteringInstanceDrawBufferSize = p_Scattering ? Scaled(s_Source.MeshScatteringInstanceDrawBufferSize, s_Source) : s_Source.MeshScatteringInstanceDrawBufferSize,
            ResourcePatchFov = s_Source.ResourcePatchFov,
            ResourceLodScale = s_Source.ResourceLodScale,
            ResourceTriangleSizeMin = s_Source.ResourceTriangleSizeMin,
            TextureAtlasSampleCountX = p_Visual.TextureAtlasWidth,
            TextureAtlasSampleCountY = p_Visual.TextureAtlasHeight,
            TextureSamplesPerMeterMax = p_Visual.TextureSamplesPerMeterMax,
            TextureDetailFalloffCurve = s_Source.TextureDetailFalloffCurve,
            TextureDetailFalloffDistance = s_Source.TextureDetailFalloffDistance,
            TextureDetailFalloffFactor = s_Source.TextureDetailFalloffFactor,
            TextureInvisibleDetailReductionFactor = s_Source.TextureInvisibleDetailReductionFactor,
            TextureOccludedDetailReductionFactor = s_Source.TextureOccludedDetailReductionFactor,
            SurfaceShaderName = p_SurfaceShader,
            StreamingTreeResourceName = p_StreamingTree,
            DecalsResourceName = p_Decals,
            Layers = Enumerable.Range(0, p_Visual.LayerCount).Select(i => new VisualTerrainLayer
            {
                VirtualTextureEnable = s_Source.LayerVirtualTexture[i],
                ScatteringTypes = p_Scattering ? ScatteringTypes(s_Source, i, p_ShaderName, p_Log) : [],
            }).ToArray(),
        };

        var s_Dropped3d = 0;
        s_Visual.TerrainLayerCombinationDraws = p_Combinations.Combinations.Select((p_Combination, i) =>
        {
            var s_Draws = p_Combinations.Draws.Where(p_D => p_D.Combination == i).ToList();
            var s_3d = s_Draws.Where(p_D => p_D.Kind == "3d").ToList();
            s_Dropped3d += p_Keep3d ? 0 : s_3d.Count;
            return new TerrainLayerCombinationDraw
            {
                TerrainLayerIndices = Bytes(p_Combination.Layers),
                MeshScatteringMaskScaleLevelEnd = p_Scattering ? (byte)p_Combination.MaskScaleLevelEnd : (byte)0,
                MeshScatteringMaskScaleDrawMethods = p_Scattering
                    ? s_Draws.Where(p_D => p_D.Kind == "maskscale").Select(p_D => new MeshScatteringMaskScaleMethod
                    {
                        MaskedTerrainLayerIndices = Bytes(p_D.Layers),
                        OutputLayerOrder = Bytes(p_D.OutputLayers),
                        ShaderName = p_ShaderName(p_D.Shader),
                        DestructionMaskEnable = p_D.DestructionMask,
                        Level = (byte)p_D.Level,
                    }).ToArray()
                    : [],
                Surface2dDrawMethods = s_Draws.Where(p_D => p_D.Kind == "2d").Select(p_D => new Surface2dDrawMethod
                {
                    DrawPassType = (Surface2dDrawMethod.TerrainDrawPassType)p_D.PassType,
                    MaskedTerrainLayerIndices = Bytes(p_D.Layers),
                    ShaderName = p_ShaderName(p_D.Shader),
                    DestructionMaskEnable = p_D.DestructionMask,
                }).ToArray(),
                Surface3dDrawMethods = p_Keep3d
                    ? s_3d.Select(p_D => new Surface3dDrawMethod
                    {
                        MaskedTerrainLayerIndices = Bytes(p_D.Layers),
                        ShaderName = p_ShaderName(p_D.Shader),
                        DestructionMaskEnable = p_D.DestructionMask,
                        Level = (byte)p_D.Level,
                        DrawDirectLayerCount = (byte)p_D.DirectLayers,
                    }).ToArray()
                    : [],
            };
        }).ToArray();

        p_Log.WriteLine($"VISUAL: {s_Visual.Layers.Length} layer(s), {s_Visual.TerrainLayerCombinationDraws.Length} combination(s) with " +
            $"{s_Visual.TerrainLayerCombinationDraws.Sum(p_D => p_D.Surface2dDrawMethods.Length)} 2d and {s_Visual.TerrainLayerCombinationDraws.Sum(p_D => p_D.Surface3dDrawMethods.Length)} 3d method(s); {s_Dropped3d} 3d method(s) left out; " +
            (p_Scattering ? $"{s_Visual.Layers.Sum(p_L => p_L.ScatteringTypes.Length)} scattered mesh(es) with {s_Visual.TerrainLayerCombinationDraws.Sum(p_D => p_D.MeshScatteringMaskScaleDrawMethods.Length)} mask scale method(s)." : "the scattering left out."));
        return s_Visual;

        static byte[] Bytes(List<int> p_Indices) => p_Indices.Select(p_I => (byte)p_I).ToArray();
    }

    /// <summary>The meshes another engine's visual terrain scatters here, each with every method it is drawn with.</summary>
    public IReadOnlyList<ScatteredMesh> ScatteredMeshes(VisualTerrainInfo p_Source) =>
        Enumerable.Range(0, p_Source.LayerCount)
            .SelectMany(i => ScatteringTypes(p_Source.Conversion!, i, p_Name => p_Name, TextWriter.Null))
            .Select(p_T => new ScatteredMesh(p_T.MeshName, Instancing(p_T))).Distinct().ToList();

    /// <summary>
    /// The method this engine draws a type's instances with: by a transform, or for a mesh the vertex shader turns to
    /// the camera by a place and scale, each with a value after it for the terrain's normal and one for its colour.
    /// </summary>
    public static int Instancing(MeshScatteringType p_Type) => (p_Type.BillboardingGpuAccelleration ? 5 : 1) + p_Type.InstanceType;

    /// <summary>A layer's scattering types that grow.</summary>
    private static MeshScatteringType[] ScatteringTypes(VisualTerrainConversion p_Source, int p_Layer, Func<string, string> p_Name, TextWriter p_Log)
    {
        var s_Types = new List<MeshScatteringType>();
        foreach (var s_Type in p_Source.Scattering.Where(p_T => p_T.Layer == p_Layer))
        {
            // The engine divides by what the levels add up to, and its fixup reads the mesh unchecked.
            if (s_Type.Density <= 0 || s_Type.SpawnLevelCount <= 0 || s_Type.MeshName.Length == 0)
            {
                p_Log.WriteLine($"SCATTER: layer {p_Layer} '{s_Type.MeshName}' does not grow.");
                continue;
            }

            var s_Converted = new MeshScatteringType
            {
                MeshName = p_Name(s_Type.MeshName),
                VariationAssetNameHash = s_Type.VariationAssetNameHash,
                Density = s_Type.Density,
                LockDensity = s_Type.LockDensity,
                RandomPositionOffset = s_Type.RandomPositionOffset,
                MinMask = s_Type.MinMask,
                MaxMask = s_Type.MaxMask,
                MinScaleX = s_Type.MinScaleX,
                MinScaleY = s_Type.MinScaleY,
                MaxScaleX = s_Type.MaxScaleX,
                MaxScaleY = s_Type.MaxScaleY,
                MinMaskScaleFactorX = s_Type.MinMaskScaleFactorX,
                MinMaskScaleFactorY = s_Type.MinMaskScaleFactorY,
                ScaleRandomess = s_Type.ScaleRandomess,
                WindScale = s_Type.WindScale,
                FirstSpawnLevel = s_Type.FirstSpawnLevel,
                SpawnLevelCount = s_Type.SpawnLevelCount,
                RotationMode = s_Type.RotationMode,
                OrientationMode = s_Type.OrientationMode,
                RotateTowardSlopeWeight = s_Type.RotateTowardSlopeWeight,
                CastShadowsEnable = s_Type.CastShadowsEnable,
                ShadowViewDistance = s_Type.ShadowViewDistance,
                BillboardingEnable = s_Type.BillboardingEnable,
                BillboardingGpuAccelleration = s_Type.BillboardingGpuAccelleration,
                InstanceType = s_Type.InstanceType,
                GroundClampBoundingBoxEnable = s_Type.GroundClampBoundingBoxEnable,
            };
            p_Log.WriteLine($"SCATTER: layer {p_Layer} '{s_Converted.MeshName}', {s_Converted.Density} per m2 at level(s) " +
                $"{s_Converted.FirstSpawnLevel}-{s_Converted.FirstSpawnLevel + s_Converted.SpawnLevelCount - 1}");
            s_Types.Add(s_Converted);
        }

        return s_Types.ToArray();
    }

    private static uint Scaled(uint p_Size, VisualTerrainConversion p_Source) => (uint)MathF.Ceiling(p_Size * MathF.Max(1, p_Source.MeshScatteringScaleFactor));

    /// <summary>
    /// Gives each set of layers a combination's layers include a combination of its own, the
    /// combinations fewest layers first, each pass masking only its combination's layers: the
    /// engine draws a tile with the first combination holding its layers and expects to find each
    /// layer a pass masks there. A new one
    /// draws with the shader of the smallest combination holding it, masking only its layers;
    /// one whose dropped layers the shader masks last draws exactly. A new one has no 3d method: close
    /// up it keeps the default surface shader, over what its 2d methods drew.
    /// </summary>
    private static int AddExactSubsets(VisualTerrain p_Visual)
    {
        var s_Draws = p_Visual.TerrainLayerCombinationDraws.Where(p_D => p_D.Surface2dDrawMethods.Length > 0).ToList();
        // Each pass masks only its own combination's layers, in ascending order like the layers.
        foreach (var s_Draw in p_Visual.TerrainLayerCombinationDraws)
        {
            s_Draw.TerrainLayerIndices = s_Draw.TerrainLayerIndices.Order().ToArray();
            foreach (var s_Method in s_Draw.Surface2dDrawMethods)
                s_Method.MaskedTerrainLayerIndices = s_Method.MaskedTerrainLayerIndices.Where(s_Draw.TerrainLayerIndices.Contains).ToArray();
        }

        var s_Have = s_Draws.Select(p_D => Key(p_D.TerrainLayerIndices)).ToHashSet();
        var s_Added = new List<TerrainLayerCombinationDraw>();
        foreach (var s_Draw in s_Draws.OrderBy(p_D => p_D.TerrainLayerIndices.Length))
        {
            var s_Layers = s_Draw.TerrainLayerIndices.Order().ToArray();
            for (var s_Bits = 1; s_Bits < 1 << s_Layers.Length; ++s_Bits)
            {
                var s_Subset = s_Layers.Where((_, i) => (s_Bits >> i & 1) != 0).ToArray();
                if (!s_Have.Add(Key(s_Subset)))
                    continue;

                // The smallest holder whose masked layers keep their slots, else the smallest.
                var s_Holder = s_Draws.Where(p_D => s_Subset.All(p_D.TerrainLayerIndices.Contains))
                    .OrderBy(p_D => p_D.Surface2dDrawMethods.All(p_M => MasksFirst(p_M.MaskedTerrainLayerIndices, s_Subset)) ? 0 : 1)
                    .ThenBy(p_D => p_D.TerrainLayerIndices.Length).First();
                var s_MaskScale = MaskScaleMethods(s_Draws, s_Subset);
                s_Added.Add(new TerrainLayerCombinationDraw
                {
                    TerrainLayerIndices = s_Subset,
                    MeshScatteringMaskScaleLevelEnd = s_MaskScale.Methods.Length > 0 ? s_MaskScale.LevelEnd : s_Holder.MeshScatteringMaskScaleLevelEnd,
                    MeshScatteringMaskScaleDrawMethods = s_MaskScale.Methods,
                    Surface2dDrawMethods = s_Holder.Surface2dDrawMethods.Select(p_M => new Surface2dDrawMethod
                    {
                        DrawPassType = p_M.DrawPassType,
                        MaskedTerrainLayerIndices = p_M.MaskedTerrainLayerIndices.Where(s_Subset.Contains).ToArray(),
                        ShaderName = p_M.ShaderName,
                        DestructionMaskEnable = p_M.DestructionMaskEnable,
                    }).ToArray(),
                });
            }
        }

        p_Visual.TerrainLayerCombinationDraws = p_Visual.TerrainLayerCombinationDraws.Concat(s_Added)
            .OrderBy(p_D => p_D.Surface2dDrawMethods.Length > 0 ? p_D.TerrainLayerIndices.Length : int.MaxValue).ToArray();
        return s_Added.Count;

        static string Key(IEnumerable<byte> p_Layers) => string.Join(',', p_Layers.Order());
        static bool MasksFirst(byte[] p_Masked, byte[] p_Subset) =>
            p_Masked.TakeWhile(p_Subset.Contains).Count() == p_Masked.Count(p_Subset.Contains);
    }

    /// <summary>
    /// Gives each set of layers that is drawn without a shader for the near ground a combination of its own with one. Its
    /// other methods are those of the combination that draws the set now.
    /// </summary>
    private static void AddNearDraws(VisualTerrain p_Visual)
    {
        var s_Draws = p_Visual.TerrainLayerCombinationDraws.ToList();
        var s_Near = s_Draws.Where(p_D => p_D.Surface3dDrawMethods.Length > 0).ToList();
        var s_Shader = s_Near[0].Surface3dDrawMethods[0].ShaderName;
        var s_Terrain = s_Shader[..s_Shader.IndexOf("__", StringComparison.Ordinal)];

        foreach (var s_Bits in Enumerable.Range(1, (1 << p_Visual.Layers.Length) - 1).OrderBy(p_B => BitOperations.PopCount((uint)p_B)))
        {
            var s_Layers = Enumerable.Range(0, p_Visual.Layers.Length).Where(i => (s_Bits >> i & 1) != 0).Select(i => (byte)i).ToArray();
            var s_Index = s_Draws.FindIndex(p_D => s_Layers.All(p_D.TerrainLayerIndices.Contains));
            if (s_Index < 0 || s_Draws[s_Index].Surface3dDrawMethods.Length > 0)
                continue;

            // The terrain's lowest layer lies under all others and has no mask.
            var s_HasLowest = s_Layers[0] == 0;
            var s_Like = s_Near.Where(p_D => p_D.TerrainLayerIndices.Contains((byte)0) == s_HasLowest).Select(p_D => p_D.Surface3dDrawMethods[0]).MinBy(p_M => p_M.Level)!;
            var s_Method = new Surface3dDrawMethod
            {
                MaskedTerrainLayerIndices = s_HasLowest ? s_Layers[1..] : s_Layers,
                ShaderName = TerrainLayerTextures.NearShader(s_Terrain, s_Layers.Select(p_L => (int)p_L)),
                DestructionMaskEnable = s_Like.DestructionMaskEnable,
                Level = s_Like.Level,
                DrawDirectLayerCount = (byte)s_Layers.Length,
            };

            var s_Draw = s_Draws[s_Index];
            if (s_Draw.TerrainLayerIndices.Length == s_Layers.Length)
            {
                s_Draw.Surface3dDrawMethods = [s_Method];
                continue;
            }

            s_Draws.Insert(s_Index, new TerrainLayerCombinationDraw
            {
                TerrainLayerIndices = s_Layers,
                MeshScatteringMaskScaleLevelEnd = s_Draw.MeshScatteringMaskScaleLevelEnd,
                MeshScatteringMaskScaleDrawMethods = s_Draw.MeshScatteringMaskScaleDrawMethods,
                Surface2dDrawMethods = s_Draw.Surface2dDrawMethods,
                Surface3dDrawMethods = [s_Method],
            });
        }

        p_Visual.TerrainLayerCombinationDraws = s_Draws.ToArray();
    }

    /// <summary>
    /// The methods rendering where meshes grow for a set of layers no combination was made for: at each level the
    /// one, of any combination, masking the most of these layers and no other, as its shader was built for exactly
    /// the layers it masks. None where no shader fits: the engine then grows nothing there.
    /// </summary>
    public static (MeshScatteringMaskScaleMethod[] Methods, byte LevelEnd) MaskScaleMethods(IReadOnlyList<TerrainLayerCombinationDraw> p_Draws, byte[] p_Layers)
    {
        var s_Methods = new List<MeshScatteringMaskScaleMethod>();
        byte s_End = 0;
        var s_Last = p_Draws.Where(p_D => p_D.MeshScatteringMaskScaleDrawMethods.Length > 0).Select(p_D => (int)p_D.MeshScatteringMaskScaleLevelEnd).DefaultIfEmpty(0).Max();
        for (var s_Level = 0; s_Level < s_Last; ++s_Level)
        {
            var s_Best = p_Draws.Where(p_D => s_Level < p_D.MeshScatteringMaskScaleLevelEnd)
                .Select(p_D => p_D.MeshScatteringMaskScaleDrawMethods.LastOrDefault(p_M => p_M.Level <= s_Level)).OfType<MeshScatteringMaskScaleMethod>()
                .Where(p_M => p_M.MaskedTerrainLayerIndices.All(p_Layers.Contains))
                .OrderByDescending(p_M => p_M.MaskedTerrainLayerIndices.Length).ThenByDescending(p_M => p_M.OutputLayerOrder.Length).FirstOrDefault();
            if (s_Best == null)
                continue;

            s_End = (byte)(s_Level + 1);
            if (s_Methods.Count > 0 && s_Methods[^1].ShaderName == s_Best.ShaderName)
                continue;

            s_Methods.Add(new MeshScatteringMaskScaleMethod
            {
                MaskedTerrainLayerIndices = s_Best.MaskedTerrainLayerIndices,
                OutputLayerOrder = s_Best.OutputLayerOrder,
                ShaderName = s_Best.ShaderName,
                DestructionMaskEnable = s_Best.DestructionMaskEnable,
                Level = (byte)s_Level,
            });
        }

        return (s_Methods.ToArray(), s_End);
    }

    /// <summary>Gives the mask of the bundle's streaming tree the template's layers.</summary>
    private static GeneratedResource? MapLayers(IReadOnlyDictionary<string, IResourceObject> p_Resources, string p_StreamingTree, VisualTerrain p_Template, TextWriter p_Writer)
    {
        if (!p_Resources.TryGetValue(p_StreamingTree, out var s_Resource))
        {
            p_Writer.WriteLine($"The bundle has no '{p_StreamingTree}'; its mask keeps its layers.");
            return null;
        }

        var s_Tree = new TerrainStreamingTree();
        s_Tree.Deserialize(s_Resource.ReadAll());
        if (s_Tree.TerrainMaskTree is not TerrainMaskTree { RootNode: TerrainMaskTree.Node s_Root })
            return null;

        var s_Nodes = new List<TerrainMaskTree.Node>();
        void Collect(TerrainMaskTree.Node p_Node)
        {
            s_Nodes.Add(p_Node);
            foreach (var s_Child in p_Node.Children)
                Collect((TerrainMaskTree.Node)s_Child);
        }
        Collect(s_Root);

        var s_Sets = s_Nodes.Where(p_N => p_N.Subtiles.Count > 0)
            .GroupBy(p_N => string.Join(',', p_N.Subtiles.Select(p_S => p_S.TerrainLayerIndex).Distinct().Order()))
            .Select(p_G => (Layers: p_G.First().Subtiles.Select(p_S => p_S.TerrainLayerIndex).Distinct().ToArray(), Count: p_G.Count()))
            .ToList();
        var s_Source = s_Sets.SelectMany(p_S => p_S.Layers).Distinct().Order().ToArray();
        var s_Draws = p_Template.TerrainLayerCombinationDraws.Where(p_D => p_D.Surface2dDrawMethods.Length > 0).Select(p_D => p_D.TerrainLayerIndices.ToHashSet()).ToList();
        var s_Candidates = s_Draws.SelectMany(p_D => p_D).Distinct().Order().ToArray();
        if (s_Source.Length > s_Candidates.Length)
        {
            p_Writer.WriteLine($"The terrain has {s_Source.Length} layers, the template's combinations {s_Candidates.Length}; its mask keeps its layers.");
            return null;
        }

        // Every injective assignment, scored by the nodes left a combination, then by those left an exact one.
        var s_Best = (Covered: -1, Exact: -1, Map: Array.Empty<byte>());
        var s_Map = new byte[s_Source.Length];
        var s_Used = new bool[s_Candidates.Length];
        void Assign(int p_Index)
        {
            if (p_Index == s_Source.Length)
            {
                int s_Covered = 0, s_Exact = 0;
                foreach (var (s_Layers, s_Count) in s_Sets)
                {
                    var s_Image = s_Layers.Select(p_L => s_Map[Array.IndexOf(s_Source, p_L)]).ToHashSet();
                    if (s_Draws.Any(p_D => p_D.IsSupersetOf(s_Image)))
                        s_Covered += s_Count;
                    if (s_Draws.Any(p_D => p_D.SetEquals(s_Image)))
                        s_Exact += s_Count;
                }

                if (s_Covered > s_Best.Covered || (s_Covered == s_Best.Covered && s_Exact > s_Best.Exact))
                    s_Best = (s_Covered, s_Exact, (byte[])s_Map.Clone());
                return;
            }

            for (var i = 0; i < s_Candidates.Length; ++i)
            {
                if (s_Used[i])
                    continue;

                s_Used[i] = true;
                s_Map[p_Index] = s_Candidates[i];
                Assign(p_Index + 1);
                s_Used[i] = false;
            }
        }
        Assign(0);

        foreach (var s_Subtile in s_Nodes.SelectMany(p_N => p_N.Subtiles))
            s_Subtile.TerrainLayerIndex = s_Best.Map[Array.IndexOf(s_Source, s_Subtile.TerrainLayerIndex)];

        if (!s_Tree.Serialize(out var s_Data))
        {
            p_Writer.WriteLine("The streaming tree did not serialize; its mask keeps its layers.");
            return null;
        }

        var s_NodeCount = s_Sets.Sum(p_S => p_S.Count);
        p_Writer.WriteLine($"Mask layers {string.Join(", ", s_Source.Select((p_L, i) => $"{p_L}->{s_Best.Map[i]}"))}: " +
            $"{s_Best.Covered} of {s_NodeCount} node(s) drawn by a template combination, {s_Best.Exact} by an exact one.");
        return new GeneratedResource(p_StreamingTree, s_Data, ResourceType.TerrainStreamingTree, s_Resource.TryGetMeta(out var s_Meta) ? s_Meta : null);
    }

    /// <summary>The name of one of the terrain's own shaders in the level.</summary>
    private static string Moved(TemplateVisualTerrainRequest p_Request, string p_Name)
    {
        var s_Move = (p_Request.MoveNames ?? "").Split('=', 2);
        return s_Move.Length == 2 && p_Name.StartsWith(s_Move[0], StringComparison.OrdinalIgnoreCase) ? s_Move[1] + p_Name[s_Move[0].Length..] : p_Name;
    }

    /// <summary>
    /// The terrain's own decals in this engine's layout, drawn with the template's decal shaders or, where
    /// chosen so, with their own under their moved names. Water blocks, and blocks whose vertices have no Frostbite 2
    /// layout, are left out.
    /// </summary>
    private static TerrainDecalsResource? OwnDecals(TemplateVisualTerrainRequest p_Request, TerrainDecalsResource p_Template, TextWriter p_Writer)
    {
        var s_Engine = p_Request.OwnEngine;
        if (!EngineInterfaceRegistry.IsSupported<ITerrainDecalsConverter>(s_Engine))
        {
            p_Writer.WriteLine($"Terrain decals of {s_Engine} are not read.");
            return null;
        }

        var s_Reader = EngineInterfaceRegistry.Create<ITerrainDecalsConverter>(s_Engine);
        TerrainDecalsResource s_Source;
        using (var s_Input = p_Request.OwnDecals!.GetReader())
            s_Source = s_Reader.Read(s_Input);

        var s_Overrides = (p_Request.DecalShaders ?? "").Split(';', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Select(p_Pair => p_Pair.Split('=', 2, StringSplitOptions.TrimEntries))
            .Select(p_Pair => (p_Pair[0], p_Pair.Length > 1 ? p_Pair[1] : ""))
            .ToList();
        var s_Shaders = new TemplateDecalShaders(p_Template, s_Overrides);

        var s_Blocks = new List<(DecalBlock Block, DecalGeometryKind Kind, bool As2d, (string Shader, string ZOnlyShader) Target, List<DecalVertex> Vertices, List<uint> Indices)>();
        var s_Matches = new SortedDictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        var s_Skipped = 0;
        foreach (var (s_Kind, s_Geometry) in new[] { (DecalGeometryKind.Decal2d, s_Source.Geometry2d), (DecalGeometryKind.Decal3d, s_Source.Geometry3d) })
        {
            foreach (var s_Block in s_Geometry.Blocks)
            {
                var s_KeepsShader = s_Shaders.KeepsOwn(Moved(p_Request, s_Block.SurfaceShaderName));
                if (BlockGeometry(s_Reader, s_Engine, s_Geometry, s_Block, s_Kind, s_KeepsShader) is not { } s_Built)
                {
                    ++s_Skipped;
                    continue;
                }

                var s_Match = s_Shaders.Match(s_Kind, Moved(p_Request, s_Block.SurfaceShaderName), Moved(p_Request, s_Block.ZOnlySurfaceShaderName));
                s_Matches[$"{s_Kind} {s_Block.SurfaceShaderName}"] = s_Match?.Shader ?? "(left out)";
                if (s_Match is not { } s_Target)
                    continue;

                s_Blocks.Add((s_Block, s_Kind, false, s_Target, s_Built.Vertices, s_Built.Indices));

                // The template draws its 3d decals far away as 2d ones; one with its own shader has its own 2d block, if any.
                if (s_Kind == DecalGeometryKind.Decal3d && s_Shaders.Counterpart2d(s_Target.Shader) is { } s_Target2d)
                    s_Blocks.Add((s_Block, DecalGeometryKind.Decal2d, true, s_Target2d, s_Built.Vertices, s_Built.Indices));
            }
        }

        p_Writer.WriteLine($"Decals of {s_Engine}: {s_Skipped} block(s) with another vertex layout and {s_Source.GeometryWater.BlockCount} water block(s) left out.");

        // Blocks drawn with one shader follow each other.
        var s_Builder = new TerrainDecalsBuilder(p_Template);
        foreach (var (s_Block, s_Kind, s_As2d, s_Target, s_Vertices, s_Indices) in s_Blocks.OrderBy(p_Entry => p_Entry.Target.Shader, StringComparer.OrdinalIgnoreCase))
        {
            if (s_As2d)
                s_Builder.AddAs2d(s_Block, s_Target.Shader, s_Target.ZOnlyShader, s_Vertices, s_Indices);
            else
                s_Builder.Add(s_Kind, s_Block, s_Target.Shader, s_Target.ZOnlyShader, s_Vertices, s_Indices);
        }

        var s_WaterShader = p_Template.GeometryWater.Blocks.GroupBy(p_B => p_B.SurfaceShaderName).MaxBy(p_G => p_G.Count())?.Key;
        foreach (var (s_Min, s_Max) in p_Request.Water)
        {
            if (s_WaterShader != null)
                s_Builder.AddWater(s_WaterShader, s_Min, s_Max);
            p_Writer.WriteLine($"Water from {s_Min} to {s_Max} " + (s_WaterShader != null ? $"drawn with '{s_WaterShader}'." : "not drawn: the template has none."));
        }

        foreach (var (s_From, s_To) in s_Matches)
            p_Writer.WriteLine($"  {s_From} -> {s_To}");

        var s_Decals = s_Builder.Build();
        var s_Folders = s_Decals.Geometry2d.Blocks.Concat(s_Decals.Geometry3d.Blocks)
            .Select(p_Block => p_Block.SurfaceShaderName.ToLowerInvariant())
            .Select(p_Name => p_Name[..(p_Name.LastIndexOf('/') + 1)])
            .Distinct();
        p_Writer.WriteLine($"Decals: {s_Decals.Geometry2d.BlockCount} 2d and {s_Decals.Geometry3d.BlockCount} 3d block(s); " +
            $"hold their shaders under '{string.Join("', '", s_Folders)}' in the shader database.");
        return s_Decals;
    }

    /// <summary>
    /// A 2d or 3d block's vertices and indices from decals of <paramref name="p_Engine"/>, in Frostbite 2's vertex
    /// layout, or null when the block has another. Frostbite 2's decal shaders read a decal's opacity from the first
    /// and last user mask (1,0,0,1 inside, fading at the edges); Frostbite 2013.2's decals carry it in the last only,
    /// and their own shaders choose by the others what they draw, a road which of its texture's lines. So a block of
    /// another engine takes its opacity into the first and last mask unless it keeps its own shader.
    /// </summary>
    public static (List<DecalVertex> Vertices, List<uint> Indices)? BlockGeometry(ITerrainDecalsConverter p_Reader, EngineType p_Engine, DecalGeometry p_Geometry,
        DecalBlock p_Block, DecalGeometryKind p_Kind, bool p_KeepsShader)
    {
        if (p_Reader.BlockGeometry(p_Geometry, p_Block, p_Kind) is not { } s_Geometry)
            return null;

        if (p_Engine != EngineType.Frostbite2_0 && !p_KeepsShader)
        {
            foreach (var s_Vertex in s_Geometry.Vertices)
            {
                var s_Opacity = s_Vertex.UserMasks[3];
                s_Vertex.UserMasks = [s_Opacity, 0, 0, s_Opacity];
            }
        }

        return s_Geometry;
    }
}

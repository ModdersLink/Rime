using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Rime.Serialization.Types;
using RimeLib.Frostbite;
using RimeLib.Frostbite.Core;
using RimeLib.Shader.Authoring;
using RimeLib.Shader.Frostbite2_0.Frostbite;
using RimeLib.Shader.Frostbite2_0.Frostbite.ShaderConstants;
using RimeLib.Shader.Frostbite2_0.Frostbite.Solutions;
using RimeLib.Shader.Inspection;
using FrostbiteConstant = RimeLib.Shader.Frostbite2_0.Frostbite.ShaderConstant;
using ShaderInstancingMethod = Rime.Serialization.Frostbite2_0.ShaderInstancingMethod;
using ShaderRenderPath = Rime.Serialization.Frostbite2_0.ShaderRenderPath;

namespace RimeLib.Shader.Frostbite2_0;

/// <summary>
/// Frostbite 2 surface shaders as <see cref="SurfaceModel"/>s. A variant is one solution; its stages carry the constant
/// blocks, functions and samplers the dispatcher binds, per kind the permutation's block before the solution's, and
/// texture functions last.
/// </summary>
public partial class SurfaceCodec : ISurfaceCodec
{
    const string c_ColorParameter = "Color";
    const string c_DiffuseParameter = "Diffuse";

    public virtual EngineType[] GetSupportedEngines() => [EngineType.Frostbite2_0];

    public string ColorParameter => c_ColorParameter;

    public string DiffuseParameter => c_DiffuseParameter;

    protected virtual ShaderDatabaseContainer CreateContainer() => new();

    ShaderDatabaseContainer Read(byte[] p_Data)
    {
        var s_Container = CreateContainer();
        s_Container.Deserialize(p_Data);
        return s_Container;
    }

    public byte[] Encode(IReadOnlyList<SurfaceEdit> p_Surfaces, byte[] p_Template)
    {
        Encode(Read(p_Template), p_Surfaces).Serialize(out var s_Data);
        return s_Data!;
    }

    /// <summary>
    /// The one row writer: adds each surface to the template container as copies of the source solutions its variants
    /// name, under the source surface's table entry, takes the surfaces out into a new container, and regenerates every
    /// pixel program in it. A pixel program that differs from the source's gets a copy of the source's permutation, so it
    /// keeps its constants and functions. Pixel programs Rime compiled for the surfaces are kept as they are.
    /// </summary>
    ShaderDatabaseContainer Encode(ShaderDatabaseContainer p_Template, IReadOnlyList<SurfaceEdit> p_Surfaces)
    {
        var s_Keys = p_Surfaces.Select(p_S => p_S.Key).ToList();
        var s_Produced = new HashSet<string>();
        var s_Added = new List<(ShaderDatabase Database, SurfaceShaderInfo Info)>();
        foreach (var s_Surface in p_Surfaces)
        {
            foreach (var s_Path in s_Surface.Variants.GroupBy(p_V => p_V.Source.RenderPath))
            {
                var s_Database = p_Template.Databases[(ShaderRenderPath)s_Path.Key];
                var s_Sources = s_Path.Select(p_V => p_V.Source.Surface).Distinct().ToList();
                if (s_Sources.Count != 1)
                    throw new ArgumentException($"The variants of surface 0x{s_Surface.Key:x8} in {s_Database.RenderPath} come from {s_Sources.Count} surfaces.", nameof(p_Surfaces));

                var s_Source = s_Database.ShaderInfos.First(p_I => p_I.Key == s_Sources[0]);
                var s_Info = ShaderDatabase.Clone(s_Source);
                s_Info.Key = s_Surface.Key;
                s_Info.SolutionIndices = [];

                foreach (var s_Variant in s_Path)
                {
                    if (!s_Source.SolutionIndices.Contains(checked((ushort)s_Variant.Source.Solution)))
                        throw new ArgumentException($"Surface 0x{s_Sources[0]:x8} has no solution {s_Variant.Source.Solution} in {s_Database.RenderPath}.", nameof(p_Surfaces));

                    var s_Row = Row(s_Database, s_Variant, s_Surface, s_Produced);
                    s_Info.SolutionIndices.Add(checked((ushort)s_Database.Solutions.Count));
                    s_Database.Solutions.Add(s_Row);
                }

                foreach (var s_Texture in s_Info.StreamableTextures)
                    s_Texture.Name = s_Surface.TextureFor(s_Texture.Name);

                s_Added.Add((s_Database, s_Info));
            }
        }

        foreach (var s_Database in p_Template.Databases.Values)
            s_Database.ShaderInfos.RemoveAll(p_I => s_Keys.Contains(p_I.Key));
        foreach (var (s_Database, s_Info) in s_Added)
            s_Database.ShaderInfos.Add(s_Info);

        var s_Merger = new ShaderDatabaseMerger(s_Keys, false);
        s_Merger.Add(p_Template);
        var s_Result = s_Merger.Result(CreateContainer());
        PixelRegeneration.Run(s_Result, s_Produced);
        return s_Result;
    }

    /// <summary>A copy of the source solution a variant names, stored under the key of p_Surface, with the variant's pixel program and pixel solution block.</summary>
    static ShaderSolution Row(ShaderDatabase p_Database, VariantEdit p_Variant, SurfaceEdit p_Surface, HashSet<string> p_Produced)
    {
        var s_Source = p_Database.Solutions[p_Variant.Source.Solution];
        var s_Row = ShaderDatabase.Clone(s_Source);
        s_Row.State = ShaderDatabase.Clone(s_Source.State);
        s_Row.State.SurfaceShaderNameHash = p_Surface.Key;
        if (p_Variant.Model is { } s_Instancing)
        {
            s_Row.State.GeometrySpace = ShaderGeometrySpace.ShaderGeometrySpace_ObjectScaled;
            s_Row.State.InstancingMethod = s_Instancing == ModelInstancing.None
                ? ShaderInstancingMethod.ShaderInstancingMethod_None
                : ShaderInstancingMethod.ShaderInstancingMethod_DxBuffer;
        }

        s_Row.StateHash = s_Row.State.Hash;

        if (s_Source.PixelPermutation is not { } s_Original)
            return s_Row;

        if (p_Variant.Pixel is { } s_Bytecode && !s_Bytecode.AsSpan().SequenceEqual(s_Original.ShaderBytecode))
        {
            var s_Pixel = ShaderDatabase.Clone(s_Original);
            s_Pixel.SetProgram(s_Bytecode);
            s_Row.PixelPermutationIndex = p_Database.PixelPermutations.Count;
            p_Database.PixelPermutations.Add(s_Pixel);
            p_Produced.Add(PixelRegeneration.Id(s_Bytecode));
        }

        var s_Block = p_Variant.PixelBindings is { } s_Bindings ? SolutionBlock(s_Source.PixelConstants, s_Bindings) : null;
        if (p_Surface.Textures != null && (s_Block ?? s_Source.PixelConstants) is { } s_Constants)
        {
            s_Block = ShaderDatabase.Clone(s_Constants);
            foreach (var s_Texture in s_Block.Textures)
                s_Texture.Name = p_Surface.TextureFor(s_Texture.Name);
        }

        if (s_Block != null)
        {
            s_Row.PixelConstantsIndex = p_Database.Constants.Count;
            p_Database.Constants.Add(s_Block);
        }

        return s_Row;
    }

    /// <summary>
    /// The pixel solution block with the external values and textures the bindings put in it, or null when they are the
    /// template's. A record the template has under the same name and slot is copied; another is made from the binding.
    /// </summary>
    static FrostbiteConstant? SolutionBlock(FrostbiteConstant? p_Template, IReadOnlyList<ShaderBinding> p_Bindings)
    {
        var s_Values = p_Bindings.Where(p_B => p_B is { Kind: "externalValue", Block: "solution" }).ToList();
        var s_Textures = p_Bindings.Where(p_B => p_B is { Kind: "externalTexture", Block: "solution" }).ToList();
        var s_Fixed = p_Bindings.Where(p_B => p_B is { Kind: "texture", Block: "solution" }).ToList();
        var s_OldValues = p_Template?.ExternalValues ?? [];
        var s_OldTextures = p_Template?.ExternalTextures ?? [];
        if (s_Values.Select(p_B => (p_B.Name, p_B.Slot)).SequenceEqual(s_OldValues.Select(p_V => ((string?)p_V.Name, (int)p_V.Index))) &&
            s_Textures.Select(p_B => (p_B.Name, p_B.Slot)).SequenceEqual(s_OldTextures.Select(p_T => ((string?)p_T.Name, (int)p_T.Index))) &&
            s_Fixed.All(p_B => p_Template?.Textures.Any(p_T => p_T.Index == p_B.Slot) == true))
            return null;

        var s_Block = p_Template == null ? new FrostbiteConstant() : ShaderDatabase.Clone(p_Template);
        s_Block.ExternalValues = s_Values.Select(p_B => s_OldValues.FirstOrDefault(p_V => p_V.Name == p_B.Name && p_V.Index == p_B.Slot) is { } s_Old
            ? ShaderDatabase.Clone(s_Old)
            : new ExternalValueConstant
            {
                Name = p_B.Name!,
                Handle = RimeLib.Frostbite.Utils.HashQuickLowerCase(p_B.Name!),
                Index = checked((ushort)p_B.Slot),
                ArraySize = ushort.Parse(p_B.Fields!["arraySize"], CultureInfo.InvariantCulture),
                Size = byte.Parse(p_B.Fields["size"], CultureInfo.InvariantCulture),
                Required = bool.Parse(p_B.Fields["required"]),
                DefaultValue = new Vec4
                {
                    x = BitConverter.UInt32BitsToSingle(p_B.Values![0]), y = BitConverter.UInt32BitsToSingle(p_B.Values[1]),
                    z = BitConverter.UInt32BitsToSingle(p_B.Values[2]), w = BitConverter.UInt32BitsToSingle(p_B.Values[3])
                }
            }).ToArray();
        s_Block.ExternalTextures = s_Textures.Select(p_B => s_OldTextures.FirstOrDefault(p_T => p_T.Name == p_B.Name && p_T.Index == p_B.Slot) is { } s_Old
            ? ShaderDatabase.Clone(s_Old)
            : new ExternalTextureConstant
            {
                Name = p_B.Name!,
                Handle = RimeLib.Frostbite.Utils.HashQuickLowerCase(p_B.Name!),
                Index = checked((ushort)p_B.Slot),
                TextureType = Enum.Parse<TextureType>(p_B.Fields!["type"]),
                Required = bool.Parse(p_B.Fields["required"])
            }).ToArray();
        s_Block.Textures = s_Fixed.Select(p_B => s_Block.Textures.FirstOrDefault(p_T => p_T.Index == p_B.Slot) ?? new TextureConstant
        {
            Name = p_B.Name!,
            NameHash = Convert.ToUInt32(p_B.Fields!["nameHash"], 16),
            Index = checked((byte)p_B.Slot),
            TextureType = Enum.Parse<TextureType>(p_B.Fields["type"]),
        }).ToArray();
        return s_Block;
    }
}

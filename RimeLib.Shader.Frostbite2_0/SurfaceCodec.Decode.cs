using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using Rime.Serialization.Types;
using RimeLib.Frostbite;
using RimeLib.Shader.Compilation;
using RimeLib.Shader.Frostbite2_0.Frostbite;
using RimeLib.Shader.Frostbite2_0.Frostbite.Shaders;
using RimeLib.Shader.Frostbite2_0.Frostbite.Solutions;
using RimeLib.Shader.Inspection;
using SharpDX.Direct3D11;
using ShaderProgram = RimeLib.Shader.Compilation.ShaderProgram;
using ShaderRenderPath = Rime.Serialization.Frostbite2_0.ShaderRenderPath;

namespace RimeLib.Shader.Frostbite2_0;

public partial class SurfaceCodec
{
    public uint GetSurfaceKey(string p_Surface) => RimeLib.Frostbite.Utils.HashQuickLowerCase(p_Surface);

    public bool TryParseSurfaceKey(string p_Text, out uint p_Key)
    {
        p_Key = 0;

        return p_Text.StartsWith("0x", StringComparison.OrdinalIgnoreCase)
            && p_Text.Length is > 2 and <= 10
            && uint.TryParse(p_Text.AsSpan(2), NumberStyles.AllowHexSpecifier, CultureInfo.InvariantCulture, out p_Key);
    }

    public SurfaceModel? Decode(string p_Database, byte[] p_Data, uint p_Key, List<InspectionDiagnostic> p_Diagnostics) =>
        Decode(p_Database, Read(p_Data), p_Key, p_Diagnostics);

    public IReadOnlyList<SurfaceModel?> Decode(string p_Database, byte[] p_Data, IEnumerable<uint> p_Keys, List<InspectionDiagnostic> p_Diagnostics)
    {
        var s_Container = Read(p_Data);
        return p_Keys.Select(p_Key => Decode(p_Database, s_Container, p_Key, p_Diagnostics)).ToList();
    }

    SurfaceModel? Decode(string p_Database, ShaderDatabaseContainer p_Container, uint p_Key, List<InspectionDiagnostic> p_Diagnostics)
    {
        var s_Container = p_Container;

        var s_Interfaces = new Dictionary<string, ShaderProgram?>();
        SurfaceModel? s_Surface = null;
        var s_Variants = new List<SurfaceVariant>();

        foreach (var (s_RenderPath, s_Database) in s_Container.Databases)
        {
            var s_Info = s_Database.ShaderInfos.FirstOrDefault(p_Info => p_Info.Key == p_Key);
            if (s_Info == null)
                continue;

            var s_Path = PathName(s_RenderPath);
            s_Surface ??= new SurfaceModel(p_Database, $"0x{p_Key:x8}", Properties(s_Info), StreamedTextures(s_Info), s_Variants);

            for (var i = 0; i < s_Info.Solutions.Length; i++)
            {
                var s_Solution = s_Info.Solutions[i];
                var s_Index = s_Info.SolutionIndices[i];
                var s_Id = $"{p_Database}|{s_Path}|{s_Index}";
                var s_Stages = new List<StageModel>();

                if (s_Solution.VertexPermutation is { } s_Vertex)
                    s_Stages.Add(Stage("Vertex", s_Database.VertexPermutations.IndexOf(s_Vertex), s_Vertex, (int)s_Solution.VertexConstantsIndex,
                        s_Solution.VertexConstants, s_Interfaces, s_Id, p_Diagnostics));
                if (s_Solution.PixelPermutation is { } s_Pixel)
                    s_Stages.Add(Stage("Pixel", s_Database.PixelPermutations.IndexOf(s_Pixel), s_Pixel, (int)s_Solution.PixelConstantsIndex,
                        s_Solution.PixelConstants, s_Interfaces, s_Id, p_Diagnostics));
                if (s_Solution.GeometryPermutation != null)
                    p_Diagnostics.Add(new InspectionDiagnostic("unsupported_stage", "The solution has a geometry shader, which is not inspected.", s_Id));

                s_Variants.Add(new SurfaceVariant(s_Id, p_Database, s_Path, s_Index, i, $"0x{s_Solution.StateHash:x16}", State(s_Solution), s_Stages)
                {
                    Source = new SurfaceVariantSource(p_Database, (int)s_RenderPath, p_Key, s_Index),
                });
            }
        }

        return s_Surface;
    }

    internal static string PathName(ShaderRenderPath p_Path) => p_Path.ToString().Replace("ShaderRenderPath_", "");

    static Dictionary<string, string> Properties(SurfaceShaderInfo p_Info) => new()
    {
        ["surfaceType"] = p_Info.SurfaceShaderType.ToString(),
        ["flags"] = $"0x{p_Info.Flags:x2}",
        ["boolParameterCount"] = p_Info.BoolParameterCount.ToString(CultureInfo.InvariantCulture),
        ["boolParameterDefaultMask"] = $"0x{p_Info.BoolParameterDefaultMask:x2}",
        ["boolParameterRequiredMask"] = $"0x{p_Info.BoolParameterRequiredMask:x2}",
        ["boolParameterIds"] = string.Join(",", p_Info.BoolParameterIds.Take(p_Info.BoolParameterCount).Select(p_Id => $"0x{p_Id:x8}")),
    };

    static List<ShaderBinding> StreamedTextures(SurfaceShaderInfo p_Info)
    {
        Dictionary<string, string> Mapping(SurfaceShaderInfo.StreamableTextureBase p_Texture) => new()
        {
            ["coordType"] = p_Texture.CoordType.ToString(),
            ["vertexUsage"] = p_Texture.VertexUsage.ToString(),
            ["factor"] = p_Texture.Factor.ToString("R", CultureInfo.InvariantCulture),
        };

        var s_Textures = p_Info.StreamableTextures.Select((p_Texture, i) =>
            Binding("streamedTexture", "surface", 0, i, -1, p_Texture.Name, Mapping(p_Texture), (null, "record"))).ToList();
        s_Textures.AddRange(p_Info.StreamableExternalTextures.Select((p_Texture, i) =>
            Binding("streamedExternalTexture", "surface", 0, i, -1, p_Texture.ParameterName,
                new Dictionary<string, string>(Mapping(p_Texture)) { ["parameterId"] = $"0x{p_Texture.ParameterId:x8}" }, (null, "record"))));
        return s_Textures;
    }

    static Dictionary<string, string> State(ShaderSolution p_Solution)
    {
        var s_State = p_Solution.State;
        var s_Fields = new Dictionary<string, string>
        {
            ["flags"] = $"0x{p_Solution.Flags:x2}",
            ["surfaceType"] = p_Solution.SurfaceType.ToString(),
            ["blendMode"] = p_Solution.BlendMode.ToString(),
            ["alphaRef"] = p_Solution.AlphaRef.ToString(CultureInfo.InvariantCulture),
            ["surfaceShaderNameHash"] = $"0x{s_State.SurfaceShaderNameHash:x8}",
            ["vertexShaderFragmentNameHash"] = $"0x{s_State.VertexShaderFragmentNameHash:x8}",
            ["geometryDeclarationHash"] = $"0x{s_State.GeometryDeclarationHash:x8}",
            ["mode"] = s_State.Mode.ToString(),
            ["geometrySpace"] = s_State.GeometrySpace.ToString(),
            ["skinningMethod"] = s_State.SkinningMethod.ToString(),
            ["instancingMethod"] = s_State.InstancingMethod.ToString(),
            ["objectLighting"] = s_State.ObjectLighting.ToString(),
            ["colorScale"] = s_State.ColorScale.ToString(CultureInfo.InvariantCulture),
            ["technique"] = s_State.Technique.ToString(CultureInfo.InvariantCulture),
            ["boolPermutation"] = s_State.BoolPermutation.ToString(CultureInfo.InvariantCulture),
            ["heightfieldTessellation"] = s_State.HeightfieldTessellation.ToString(CultureInfo.InvariantCulture),
            ["outdoorLightEnable"] = s_State.OutdoorLightEnable.ToString(),
            ["outdoorLightShadowmapMethod"] = s_State.OutdoorLightShadowmapMethod.ToString(),
            ["outdoorLightShadowmapQuality"] = s_State.OutdoorLightShadowmapQuality.ToString(),
            ["outdoorLightTransparencyShadowmapEnable"] = s_State.OutdoorLightTransparencyShadowmapEnable.ToString(),
            ["outdoorLightMultisampleCount"] = s_State.OutdoorLightMultisampleCount.ToString(CultureInfo.InvariantCulture),
        };

        if (s_State.GeometryDeclarationDesc is { } s_Declaration)
            s_Fields["geometryDeclaration"] = string.Join(", ", s_Declaration.Elements.Select(p_Element =>
                $"{p_Element.Usage.ToString().Replace("VertexElementUsage_", "")}:{p_Element.Format.ToString().Replace("VertexElementFormat_", "")}@{p_Element.StreamIndex}+{p_Element.Offset}"));
        return s_Fields;
    }

    StageModel Stage(string p_Stage, int p_Permutation, ShaderPermutation p_Program, int p_SolutionBlock, ShaderConstant? p_SolutionConstants,
        Dictionary<string, ShaderProgram?> p_Interfaces, string p_Variant, List<InspectionDiagnostic> p_Diagnostics)
    {
        var s_Id = Convert.ToHexString(SHA256.HashData(p_Program.ShaderBytecode)).ToLowerInvariant();
        if (!p_Interfaces.TryGetValue(s_Id, out var s_Interface))
        {
            try
            {
                s_Interface = ShaderProgram.Read(p_Program.ShaderBytecode);
            }
            catch (Exception s_Error) when (s_Error is InvalidOperationException or InvalidDataException)
            {
                p_Diagnostics.Add(new InspectionDiagnostic("no_interface", $"The program's interface could not be read: {s_Error.Message}", p_Variant, s_Id));
            }

            p_Interfaces[s_Id] = s_Interface;
        }

        var s_Blocks = new List<(string Block, int Index, ShaderConstant Constants)> { ("permutation", p_Program.ConstantIndex, p_Program.Constant) };
        if (p_SolutionConstants != null)
            s_Blocks.Add(("solution", p_SolutionBlock, p_SolutionConstants));

        var s_Bindings = new List<ShaderBinding>();
        foreach (var (s_Block, s_Index, s_Constants) in s_Blocks)
            s_Bindings.AddRange(s_Constants.Samplers.Select((p_Sampler, i) => Binding("sampler", s_Block, s_Index, i, (int)p_Sampler.Index, null,
                Sampler(p_Sampler.Desc), Declared(s_Interface, ShaderResourceKind.Sampler, "s", (int)p_Sampler.Index))));
        foreach (var (s_Block, s_Index, s_Constants) in s_Blocks)
            s_Bindings.AddRange(s_Constants.Textures.Select((p_Texture, i) => Binding("texture", s_Block, s_Index, i, p_Texture.Index, p_Texture.Name,
                new Dictionary<string, string> { ["type"] = p_Texture.TextureType.ToString(), ["nameHash"] = $"0x{p_Texture.NameHash:x8}" },
                Declared(s_Interface, ShaderResourceKind.Texture, "t", p_Texture.Index))));
        foreach (var (s_Block, s_Index, s_Constants) in s_Blocks)
            s_Bindings.AddRange(s_Constants.ExternalTextures.Select((p_Texture, i) => Binding("externalTexture", s_Block, s_Index, i, p_Texture.Index,
                p_Texture.Name, new Dictionary<string, string>
                {
                    ["handle"] = $"0x{p_Texture.Handle:x8}",
                    ["type"] = p_Texture.TextureType.ToString(),
                    ["required"] = p_Texture.Required.ToString(),
                }, NamedTexture(s_Interface, p_Texture.Name, p_Texture.Index))));
        foreach (var (s_Block, s_Index, s_Constants) in s_Blocks)
        {
            s_Bindings.AddRange(s_Constants.ExternalValues.Select((p_Value, i) =>
            {
                var s_Default = new[] { p_Value.DefaultValue.x, p_Value.DefaultValue.y, p_Value.DefaultValue.z, p_Value.DefaultValue.w };
                return Binding("externalValue", s_Block, s_Index, i, p_Value.Index, p_Value.Name, new Dictionary<string, string>
                {
                    ["handle"] = $"0x{p_Value.Handle:x8}",
                    ["arraySize"] = p_Value.ArraySize.ToString(CultureInfo.InvariantCulture),
                    ["size"] = p_Value.Size.ToString(CultureInfo.InvariantCulture),
                    ["required"] = p_Value.Required.ToString(),
                    ["reserved"] = $"0x{p_Value.Reserved:x4}",
                }, NamedValue(s_Interface, p_Value.Name), s_Default);
            }));

            var s_Values = s_Constants.ValueConstants.SelectMany(p_Value => new[] { p_Value.x, p_Value.y, p_Value.z, p_Value.w }).ToArray();
            if (s_Values.Length > 0 || s_Constants.ConstantCount > 0)
                s_Bindings.Add(Binding("values", s_Block, s_Index, 0, s_Constants.ValueConstantsStart, null, new Dictionary<string, string>
                {
                    ["constantCount"] = s_Constants.ConstantCount.ToString(CultureInfo.InvariantCulture),
                    ["valueConstantsStart"] = s_Constants.ValueConstantsStart.ToString(CultureInfo.InvariantCulture),
                }, (null, "unresolved"), s_Values));
        }

        s_Bindings.AddRange(p_Program.ConstantFunction.Constants.Select((p_Constant, i) => Binding("constantFunction", "permutation",
            p_Program.ConstantFunctionIndex, i, p_Constant.Index, p_Constant.Function.ToString().Replace("ShaderConstantFunction_", ""), new Dictionary<string, string>
            {
                ["parameter"] = p_Constant.Parameter.ToString(CultureInfo.InvariantCulture),
                ["arraySize"] = p_Constant.ArraySize.ToString(CultureInfo.InvariantCulture),
                ["vectorCount"] = p_Constant.VectorCount.ToString(CultureInfo.InvariantCulture),
            }, (null, "unresolved"))));
        s_Bindings.AddRange(p_Program.TextureFunction.Textures.Select((p_Texture, i) => Binding("textureFunction", "permutation",
            p_Program.TextureFunctionIndex, i, p_Texture.Index, p_Texture.Function.ToString().Replace("ShaderConstantFunction_", ""), new Dictionary<string, string>
            {
                ["valueType"] = p_Texture.ValueType.ToString(),
                ["parameter"] = p_Texture.Parameter.ToString(CultureInfo.InvariantCulture),
            }, Declared(s_Interface, ShaderResourceKind.Texture, "t", p_Texture.Index))));

        return new StageModel(p_Stage, p_Permutation, p_Program.Guid.ToString(), p_Program.InstructionCount, s_Id, s_Bindings)
        {
            Bytecode = p_Program.ShaderBytecode,
        };
    }

    static Dictionary<string, string> Sampler(SamplerStateDescription p_Desc) => new()
    {
        ["filter"] = p_Desc.Filter.ToString(),
        ["addressU"] = p_Desc.AddressU.ToString(),
        ["addressV"] = p_Desc.AddressV.ToString(),
        ["addressW"] = p_Desc.AddressW.ToString(),
        ["mipLodBias"] = p_Desc.MipLodBias.ToString("R", CultureInfo.InvariantCulture),
        ["maximumAnisotropy"] = p_Desc.MaximumAnisotropy.ToString(CultureInfo.InvariantCulture),
        ["comparison"] = p_Desc.ComparisonFunction.ToString(),
        ["borderColor"] = string.Join(",", new[] { p_Desc.BorderColor.R, p_Desc.BorderColor.G, p_Desc.BorderColor.B, p_Desc.BorderColor.A }
            .Select(p_Value => p_Value.ToString("R", CultureInfo.InvariantCulture))),
        ["minimumLod"] = p_Desc.MinimumLod.ToString("R", CultureInfo.InvariantCulture),
        ["maximumLod"] = p_Desc.MaximumLod.ToString("R", CultureInfo.InvariantCulture),
    };

    /// <summary>A binding with its target. Values keep their raw words; a non-finite value has no number.</summary>
    static ShaderBinding Binding(string p_Kind, string p_Block, int p_BlockIndex, int p_Entry, int p_Slot, string? p_Name,
        Dictionary<string, string>? p_Fields, (string? Register, string Evidence) p_Target, float[]? p_Values = null) =>
        new(p_Kind, p_Block, p_BlockIndex, p_Entry, p_Slot, p_Name, p_Fields,
            p_Values?.Select(BitConverter.SingleToUInt32Bits).ToArray(),
            p_Values?.Select(p_Value => float.IsFinite(p_Value) ? (double?)p_Value : null).ToArray(),
            p_Target.Register, p_Target.Evidence);

    /// <summary>The register a record's slot names, where the program declares it.</summary>
    static (string? Register, string Evidence) Declared(ShaderProgram? p_Interface, ShaderResourceKind p_Kind, string p_Prefix, int p_Slot)
    {
        if (p_Interface == null)
            return (null, "no-interface");

        return p_Interface.Resources.Any(p_Resource => p_Resource.Kind == p_Kind && p_Resource.Register == p_Slot)
            ? ($"{p_Prefix}{p_Slot}", "slot-declared")
            : (null, "slot-not-declared");
    }

    /// <summary>
    /// The register of an external texture. The compiler names the resource of external texture X texture_X, so a declared
    /// resource of that name at the record's slot proves the binding.
    /// </summary>
    static (string? Register, string Evidence) NamedTexture(ShaderProgram? p_Interface, string p_Name, int p_Slot)
    {
        if (p_Interface == null)
            return (null, "no-interface");

        var s_Named = p_Interface.Resources.FirstOrDefault(p_Resource => p_Resource.Kind == ShaderResourceKind.Texture && p_Resource.Name == "texture_" + p_Name);
        if (s_Named == null)
            return Declared(p_Interface, ShaderResourceKind.Texture, "t", p_Slot);

        return s_Named.Register == p_Slot ? ($"t{p_Slot}", "named") : ($"t{s_Named.Register}", "named-other-slot");
    }

    /// <summary>
    /// The constant buffer lanes of an external value. The compiler names the variable of external value X external_X, so
    /// its buffer's register and the variable's offset and size give the lanes.
    /// </summary>
    static (string? Register, string Evidence) NamedValue(ShaderProgram? p_Interface, string p_Name)
    {
        if (p_Interface == null)
            return (null, "no-interface");

        foreach (var s_Buffer in p_Interface.ConstantBuffers)
        {
            var s_Variable = s_Buffer.Variables.FirstOrDefault(p_Variable => p_Variable.Name == "external_" + p_Name);
            if (s_Variable == null)
                continue;

            var s_Resource = p_Interface.Resources.FirstOrDefault(p_Resource => p_Resource.Kind == ShaderResourceKind.ConstantBuffer && p_Resource.Name == s_Buffer.Name);
            if (s_Resource == null)
                return (null, "named-buffer-not-declared");

            var s_First = s_Variable.Offset / 16;
            var s_Last = (s_Variable.Offset + s_Variable.Size - 1) / 16;
            if (s_First != s_Last)
                return ($"cb{s_Resource.Register}[{s_First}..{s_Last}]", "named");

            var s_Lanes = "xyzw".Substring(s_Variable.Offset % 16 / 4, (s_Variable.Size + 3) / 4);
            return ($"cb{s_Resource.Register}[{s_First}].{s_Lanes}", "named");
        }

        return (null, "not-named");
    }
}

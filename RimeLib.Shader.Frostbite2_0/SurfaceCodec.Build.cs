using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text.Json;
using Rime.Serialization.Types;
using RimeLib.Content.Mounting;
using RimeLib.Shader.Authoring;
using RimeLib.Shader.Compilation;
using RimeLib.Shader.Generation;
using RimeLib.Shader.Frostbite2_0.Frostbite;
using RimeLib.Shader.Frostbite2_0.Frostbite.Functions;
using RimeLib.Shader.Frostbite2_0.Frostbite.Solutions;
using RimeLib.Shader.Inspection;
using ShaderProgram = RimeLib.Shader.Compilation.ShaderProgram;
using ShaderConstantFunction = Rime.Serialization.Frostbite2_0.ShaderConstantFunction;
using ShaderInstancingMethod = Rime.Serialization.Frostbite2_0.ShaderInstancingMethod;
using ShaderRenderMode = Rime.Serialization.Frostbite2_0.ShaderRenderMode;
using ShaderRenderPath = Rime.Serialization.Frostbite2_0.ShaderRenderPath;
using SurfaceShaderType = Rime.Serialization.Frostbite2_0.SurfaceShaderType;

namespace RimeLib.Shader.Frostbite2_0;

/// <summary>
/// Builds private surfaces from a template surface of the target: each state of the template that the requested
/// declarations draw with is copied. In each color pass pixel program the surface's expression, times its color
/// parameter, takes the place of the color the template samples from its diffuse texture, and the template's other
/// material textures read a fixed texel. Every pixel program is then regenerated (<see cref="Encode(ShaderDatabaseContainer, IReadOnlyList{SurfaceModel})"/>).
/// </summary>
public partial class SurfaceCodec
{
    /// <summary>The template database: the bundle and resource name it was found under, and its contents.</summary>
    sealed record TemplateSource(string Bundle, string Name, ShaderDatabaseContainer Container);

    const byte c_GammaCorrection = 2;

    // BF3 profile: private surfaces reuse the vertex and depth stages of a target surface whose vertex program writes
    // the world normal and the texture coordinates the private pixel program reads, for each kind of mesh. The skinned
    // and composite templates were verified on MP_Subway and MP_001 for their declarations and skinning methods.
    const string c_RigidTemplate = "weapons/shaders/weaponpresetnocamo3p";
    const string c_SkinnedTemplate = "shaders/root/characterroot";
    const string c_CompositeTemplate = "objects/shaders/proppreset_metal";

    // Every multiplayer level has this one with the programs of moving parts.
    const string c_MovablePartsTemplate = "objects/shaders/proppreset";

    /// <summary>The one texture of the skinned template that is no material parameter.</summary>
    const string c_ClothDetail = "Characters/Shared/Detail/ClothDetails_01_D";

    // Its last lane is above zero in a thermal view.
    const string c_ThermalParameter = "FLIRData";

    // How far a track has run, from 0 to 1 and again from 0. All of its lanes are the same.
    const string c_TrackParameter = "trackOffset";

    /// <summary>The template surface for subsets of a skinning, and why.</summary>
    static (string Name, string Reason) Template(SubsetSkinning p_Skinning) => p_Skinning switch
    {
        SubsetSkinning.None => (c_RigidTemplate, "BF3 profile: rigid mesh, verified normal and texture coordinate vertex outputs"),
        SubsetSkinning.StaticParts => (c_CompositeTemplate, "BF3 profile: composite mesh with parts that do not move, verified Null skinning vertex outputs"),
        SubsetSkinning.MovableParts => (c_MovablePartsTemplate, "BF3 profile: composite mesh with parts that move, verified Linear1Bone vertex outputs"),
        _ => (c_SkinnedTemplate, "BF3 profile: skinned mesh, verified Linear1Bone and Linear4Bone vertex outputs")
    };

    /// <summary>
    /// The texel a template color program reads for a texture the asset does not have: a flat normal for the normal map,
    /// none for the specular map, and white for any other. The templates read the X of a normal as red times alpha. The
    /// skinned template multiplies the color by twice the camouflage, and by the product of the cloth detail's channels
    /// plus a half. Its texels leave the color as it is.
    /// </summary>
    static float[] FixedTexel(string p_Parameter) => p_Parameter switch
    {
        "Normal" => [0.5f, 0.5f, 1, 1],
        "Specular" => [0, 0, 0, 0],
        "CamoTile" => [0.5f, 0.5f, 0.5f, 1],
        c_ClothDetail => [0.5f, 1, 1, 1],
        _ => [1, 1, 1, 1]
    };

    public SurfaceDatabase Build(IEngineMounter p_Mounter, SurfaceDatabaseRequest p_Request)
    {
        if (!HlslCompiler.IsAvailable(out var s_Problem))
            throw new BuildException(BuildError.ShaderCompilerUnavailable, s_Problem);

        if (p_Request.IsReticle)
            return BuildReticle(p_Mounter, p_Request);

        var s_Declarations = p_Request.Declarations.Distinct().ToList();
        foreach (var s_Declaration in s_Declarations.Where(p_D => Draw(p_D.Skinning) == null))
            throw new BuildException(BuildError.Unsupported,
                $"Declaration 0x{s_Declaration.Hash:x8} is drawn with skinning {s_Declaration.Skinning}, which private surfaces do not support.");

        var s_Choices = s_Declarations.Select(p_D => Template(p_D.Skinning)).Distinct().ToList();
        if (s_Choices.Count != 1)
            throw new BuildException(BuildError.InvalidInput,
                $"The declarations {string.Join(", ", s_Declarations.Select(p_D => $"0x{p_D.Hash:x8} {p_D.Skinning}"))} come from more than one kind of mesh. " +
                "Build the surfaces for one mesh.", Field: "declarations");

        var (s_TemplateName, s_Reason) = s_Choices[0];
        var s_Template = FindTemplate(p_Mounter, p_Request, s_TemplateName);
        CheckDeclarations(s_Template.Container, s_Declarations);

        var s_TemplateKey = GetSurfaceKey(s_TemplateName);
        var s_Problems = CheckTemplate(s_Template.Container, s_TemplateKey, s_Declarations).ToList();
        if (s_Problems.Count > 0)
            throw new BuildException(BuildError.TemplateInvalid,
                $"Template surface {s_TemplateName} in {s_Template.Bundle} cannot draw the mesh: {string.Join("; ", s_Problems)}.");

        var s_Drawn = new Dictionary<(int Path, int Solution), ShaderSolution>();
        foreach (var s_Path in DrawPaths)
        {
            var s_Database = s_Template.Container.Databases[s_Path];
            var s_Info = s_Database.ShaderInfos.Single(p_I => p_I.Key == s_TemplateKey);
            foreach (var s_Row in s_Declarations.SelectMany(p_D => DrawRows(s_Info, p_D)))
                s_Drawn.TryAdd(((int)s_Path, s_Info.SolutionIndices[Array.IndexOf(s_Info.Solutions, s_Row)]), s_Row);
        }

        var s_Model = Decode(s_Template.Name, s_Template.Container, s_TemplateKey, [])!;
        var s_Variants = s_Model.Variants.Where(p_V => s_Drawn.ContainsKey((p_V.Source.RenderPath, p_V.Source.Solution))).ToList();
        var s_Lowered = new Dictionary<(string Program, string Expression), StageModel>();
        var s_Surfaces = p_Request.Surfaces.Select(p_S => new SurfaceEdit(GetSurfaceKey(p_S.Name), s_Variants.Select(p_V =>
        {
            var s_Row = s_Drawn[(p_V.Source.RenderPath, p_V.Source.Solution)];
            if (!IsColorPass(s_Row) || p_V.Stages.FirstOrDefault(p_St => p_St.Stage == "Pixel") is not { } s_Pixel)
                return new VariantEdit(p_V.Source);

            var s_Stage = Lower((ShaderRenderPath)p_V.Source.RenderPath, s_Row, s_Pixel, p_S, s_Lowered);
            return new VariantEdit(p_V.Source, s_Stage.Bytecode, s_Stage.Bindings);
        }).ToList())).ToList();

        Encode(s_Template.Container, s_Surfaces).Serialize(out var s_Data);
        ReadBack(s_Data!, p_Request);

        var s_Report = new SurfaceTemplate("solutions", s_TemplateName, s_Template.Name, s_Template.Bundle,
            $"{s_Reason}; its vertex programs, depth pass and color pass draw the private surfaces in every state the declarations draw with. " +
            $"Its color pixel programs gave {s_Lowered.Count} programs with each surface's expression in place of their {c_DiffuseParameter} color, " +
            $"and every pixel program was regenerated with {HlslCompiler.Version}." +
            string.Concat(Capacities(s_Template.Container, s_TemplateKey, s_Declarations).Select(p_C => " " + p_C)));
        return new SurfaceDatabase(s_Data!, [s_Report], []);
    }

    /// <summary>
    /// A template color pixel stage with a surface's expression: the expression times the color parameter replaces the
    /// color channels of the program's diffuse sample, and every other material texture sample reads its fixed texel.
    /// The color parameter is a new element after the last of the constant buffer that holds the stage's other
    /// parameters, and those of the thermal view and of a track come after it. Stages of the same template program and the
    /// same surface are lowered once.
    /// </summary>
    static StageModel Lower(ShaderRenderPath p_Path, ShaderSolution p_Row, StageModel p_Stage, PrivateSurface p_Surface, Dictionary<(string, string), StageModel> p_Lowered)
    {
        var s_Key = (p_Stage.Program, JsonSerializer.Serialize(p_Surface with { Name = "" }));
        if (p_Lowered.TryGetValue(s_Key, out var s_Done))
            return s_Done;

        var s_State = $"{PathName(p_Path)} {p_Row.State.Mode} {p_Row.State.ObjectLighting} {p_Row.State.InstancingMethod} {p_Row.State.SkinningMethod} 0x{p_Row.State.GeometryDeclarationHash:x8}";
        BuildException Invalid(string p_Message) => new(BuildError.TemplateInvalid, $"The template's {s_State} color pass {p_Message}.", Surface: p_Surface.Name, State: s_State);

        var s_Interface = ShaderProgram.Read(p_Stage.Bytecode);
        var s_Graph = ShaderGraphRecovery.Recover(DxbcInstructions.Read(p_Stage.Bytecode));
        var s_Textures = p_Stage.Bindings.Where(p_B => p_B is { Kind: "externalTexture", Block: "solution" }).ToDictionary(p_B => p_B.Name!, p_B => $"t{p_B.Slot}");
        if (!s_Textures.Remove(c_DiffuseParameter, out var s_DiffuseRegister))
            throw Invalid($"binds no {c_DiffuseParameter} texture");

        var s_Samples = s_Graph.Nodes.Where(p_N => p_N.Kind == "resource" && p_N.Opcode!.StartsWith("sample", StringComparison.Ordinal)).ToList();
        string? Texture(GraphNode p_Node) => p_Node.Arguments.FirstOrDefault(p_A => p_A.Pin == "texture")?.Register;
        var s_Diffuse = s_Samples.Where(p_N => Texture(p_N) == s_DiffuseRegister).ToList();
        if (s_Diffuse.Count != 1)
            throw Invalid($"samples its {c_DiffuseParameter} texture {s_Diffuse.Count} times, not once");
        if (p_Surface.Expression?.Nodes.Any(p_N => p_N.Op == "Sample") == true && (p_Row.Flags & c_GammaCorrection) == 0)
            throw Invalid("reads textures without gamma correction, and the textures of private surfaces are color textures");

        // The buffer of the stage's other parameters, or b1 where it has none.
        var s_Values = p_Stage.Bindings.Where(p_B => p_B is { Kind: "externalValue", Block: "solution" }).ToList();
        var s_Buffer = s_Values.Select(p_B => p_B.Register).OfType<string>().Select(p_R => int.Parse(p_R[2..p_R.IndexOf('[')], CultureInfo.InvariantCulture))
            .DefaultIfEmpty(1).First();
        // The engine writes the values one after another, whatever their index.
        var s_Element = s_Values.Sum(p_B => int.Parse(p_B.Fields!["arraySize"], CultureInfo.InvariantCulture));
        var s_Index = s_Values.Select(p_B => p_B.Slot + 1).DefaultIfEmpty(0).Max();
        var s_Added = new List<ShaderBinding>();

        // Adds a parameter of one element and returns its four lanes.
        List<string> Add(string p_Name, float p_Default)
        {
            var s_Register = $"cb{s_Buffer}[{s_Element + s_Added.Count}]";
            var s_Value = BitConverter.SingleToUInt32Bits(p_Default);
            s_Added.Add(new ShaderBinding("externalValue", "solution", -1, s_Values.Count + s_Added.Count, s_Index + s_Added.Count, p_Name,
                new Dictionary<string, string> { ["arraySize"] = "1", ["size"] = "4", ["required"] = "False" },
                [s_Value, s_Value, s_Value, s_Value], [p_Default, p_Default, p_Default, p_Default], s_Register, "added"));
            return "xyzw".Select(p_L => $"{s_Register}:{p_L}").ToList();
        }

        var s_Color = Add(c_ColorParameter, 1);
        ColorLayer? s_Layer = null;
        if (p_Surface.Heat is { } s_Heat)
        {
            // The thermal view shows a gray surface like the ground, and red with blue as hot. More than 0.9 of both looks the same.
            string Channel(float p_Cold, float p_Hot) => $"#{BitConverter.SingleToUInt32Bits(float.Lerp(p_Cold, p_Hot, s_Heat)):x8}";
            var s_Hot = Channel(0.2f, 0.9f);
            s_Layer = new ColorLayer([s_Hot, Channel(0.2f, 0), s_Hot], Add(c_ThermalParameter, 0)[3], 100);
        }

        var s_Shift = p_Surface.RunningAxis is { } s_Axis ? new TextureShift(s_Axis, Add(c_TrackParameter, 0)[0]) : null;
        var s_Lowering = MaterialExpressionLowering.Lower(s_Graph, p_Surface.Expression,
            new LoweringTarget(s_Diffuse[0].Id, c_DiffuseParameter, s_Textures, s_Color, s_Layer, s_Shift), p_Surface.Name);

        if (p_Stage.Bindings.FirstOrDefault(p_B => p_B is { Kind: "texture", Block: "solution", Name: c_ClothDetail }) is { } s_Cloth)
            s_Textures.Add(c_ClothDetail, $"t{s_Cloth.Slot}");

        var s_Replacements = new Dictionary<string, string>(s_Lowering.Replacements);
        foreach (var (s_Parameter, s_Register) in s_Textures)
        {
            var s_Texel = FixedTexel(s_Parameter);
            foreach (var s_Sample in s_Samples.Where(p_N => Texture(p_N) == s_Register))
                for (var i = 0; i < s_Sample.Lanes.Count; i++)
                    s_Replacements[$"{s_Sample.Id}:{s_Sample.Lanes[i]}"] =
                        $"#{BitConverter.SingleToUInt32Bits(s_Texel[s_Sample.Channels?[i] ?? "xyzw".IndexOf(s_Sample.Lanes[i][0])]):x8}";
        }

        var s_Program = new AnchoredProgram(p_Stage.Program, s_Interface, s_Graph, p_Stage.Bindings);
        var s_Anchors = ShaderGraphAnchors.Of(s_Program);
        var s_Changed = ShaderGraphChanges.Apply(s_Program, s_Anchors, s_Program, s_Anchors, ShaderGraphChanges.Relink(s_Graph, s_Replacements), s_Lowering.Additions,
            new ShaderDeclarationChange(ConstantBuffers: [new ConstantBufferDeclaration(s_Buffer, s_Element + s_Added.Count)]));
        if (s_Changed.Graph == null)
            throw new BuildException(BuildError.ShaderGeneration, $"The expression of {p_Surface.Name} does not apply to the template's {s_State} color program: " +
                string.Join(" ", s_Changed.Problems), Surface: p_Surface.Name, Profile: s_Graph.Declarations.Profile, State: s_State);

        var s_Result = GraphRegeneration.Regenerate(s_Changed.Interface, s_Changed.Graph, PixelRegeneration.Seeds);
        if (!s_Result.Succeeded)
            throw new BuildException(BuildError.ShaderGeneration, $"The {s_State} color program of {p_Surface.Name} does not compile back: {s_Result.Problem}.",
                Surface: p_Surface.Name, Profile: s_Graph.Declarations.Profile, State: s_State);

        var s_Lowered = p_Stage with { Program = PixelRegeneration.Id(s_Result.Bytecode!), Bindings = [..p_Stage.Bindings, ..s_Added], Bytecode = s_Result.Bytecode! };
        p_Lowered.Add(s_Key, s_Lowered);
        return s_Lowered;
    }

    /// <summary>
    /// Refuses a declaration whose bone elements do not fit its skinning, where the template database describes it.
    /// A declaration it does not describe has no solutions, which the template check reports.
    /// </summary>
    static void CheckDeclarations(ShaderDatabaseContainer p_Container, IReadOnlyList<SubsetDeclaration> p_Declarations)
    {
        foreach (var s_Database in DrawPaths.Select(p_P => p_Container.Databases.GetValueOrDefault(p_P)).OfType<ShaderDatabase>())
        foreach (var s_Declaration in p_Declarations.Where(p_D => s_Database.Declarations.Any(p_Description => p_Description.Hash == p_D.Hash)))
        {
            var s_Problems = CheckDeclaration(s_Database, s_Declaration).ToList();
            if (s_Problems.Count > 0)
                throw new BuildException(BuildError.Unsupported, $"{string.Join("; ", s_Problems)}.");
        }
    }

    /// <summary>
    /// The bone or part transforms a single draw of each skinning takes in the template's vertex programs: a skinned
    /// subset blends at most that many bones, and a composite part above it reads no visibility and stays hidden.
    /// </summary>
    static IEnumerable<string> Capacities(ShaderDatabaseContainer p_Container, uint p_Key, IReadOnlyList<SubsetDeclaration> p_Declarations)
    {
        foreach (var s_Declaration in p_Declarations.Where(p_D => p_D.Skinning != SubsetSkinning.None))
        {
            var s_Arrays = DrawPaths
                .Select(p_P => p_Container.Databases[p_P].ShaderInfos.Single(p_I => p_I.Key == p_Key))
                .SelectMany(p_I => DrawRows(p_I, s_Declaration))
                .Where(p_R => p_R.State.InstancingMethod == ShaderInstancingMethod.ShaderInstancingMethod_None)
                .Select(p_R => p_R.VertexPermutation!.ConstantFunction.Constants
                    .FirstOrDefault(p_C => p_C.Function == ShaderConstantFunction.ShaderConstantFunction_BoneVectors)?.ArraySize ?? 0)
                .Distinct().Order().ToList();
            var s_What = s_Declaration.Skinning is SubsetSkinning.StaticParts or SubsetSkinning.MovableParts ? "parts" : "bones";
            yield return $"Single draws of declaration 0x{s_Declaration.Hash:x8} with {s_Declaration.Skinning} take {string.Join(" or ", s_Arrays)} {s_What} per subset.";
        }
    }

    /// <summary>Prefer the active level when imported levels also carry the template.</summary>
    TemplateSource FindTemplate(IEngineMounter p_Mounter, SurfaceDatabaseRequest p_Request, string p_Template)
    {
        var s_Key = RimeLib.Frostbite.Utils.HashQuickLowerCase(p_Template);
        var s_Searched = new List<ShaderDatabaseContainer>();
        var s_Found = new List<TemplateSource>();

        foreach (var (s_Bundle, s_Name, s_Container) in BundleDatabases(p_Mounter, p_Request.Bundles))
        {
            s_Searched.Add(s_Container);
            if (s_Container.Databases.Values.Any(p_Db => p_Db.ShaderInfos.Any(p_I => p_I.Key == s_Key)))
                s_Found.Add(new TemplateSource(s_Bundle, s_Name, s_Container));
        }

        if (s_Found.Count == 1)
            return s_Found[0];

        if (s_Found.Count > 1)
        {
            var s_Level = s_Found.Where(p_Source => p_Source.Bundle.Equals(BundleNames.Engine(p_Request.Level), StringComparison.OrdinalIgnoreCase)).ToList();
            if (s_Level.Count == 1)
                return s_Level[0];

            throw new BuildException(BuildError.TemplateAmbiguous,
                $"Template surface {p_Template} is in several shader databases: {string.Join(", ", s_Found.Select(p_F => $"{p_F.Bundle}:{p_F.Name}"))}.");
        }

        var s_Declarations = p_Request.Declarations.Distinct().ToList();
        var s_Alternatives = s_Searched.SelectMany(p_C => CompatibleSurfaces(p_Mounter, p_C, s_Declarations)).Distinct().Order().ToList();
        throw new BuildException(BuildError.TemplateMissing,
            $"No shader database in {string.Join(", ", p_Request.Bundles)} holds template surface {p_Template}. " +
            $"Surfaces with vertex outputs of the same layout, not verified for this pass: {(s_Alternatives.Count == 0 ? "none" : string.Join(", ", s_Alternatives))}.");
    }

    /// <summary>The names of the surfaces in a database that pass the template checks, for an error message.</summary>
    static IEnumerable<string> CompatibleSurfaces(IEngineMounter p_Mounter, ShaderDatabaseContainer p_Container, IReadOnlyList<SubsetDeclaration> p_Declarations)
    {
        var s_Keys = p_Container.Databases.Values.SelectMany(p_Db => p_Db.ShaderInfos).Select(p_I => p_I.Key).Distinct();
        foreach (var s_Key in s_Keys)
        {
            if (!CheckTemplate(p_Container, s_Key, p_Declarations).Any())
                yield return p_Mounter.TryGetPartitionByHashLower(s_Key, out var s_Partition) ? s_Partition.OriginalName : $"0x{s_Key:x8}";
        }
    }

    /// <summary>The template's solutions for the states a declaration draws with.</summary>
    static IEnumerable<ShaderSolution> DrawRows(SurfaceShaderInfo p_Info, SubsetDeclaration p_Declaration)
    {
        var s_Method = Draw(p_Declaration.Skinning)!.Method;
        return p_Info.Solutions.Where(p_S => p_S.State.GeometryDeclarationHash == p_Declaration.Hash && p_S.State.SkinningMethod == s_Method &&
            DrawStates.Contains((p_S.State.Mode, p_S.State.ObjectLighting, p_S.State.InstancingMethod)));
    }

    static bool IsColorPass(ShaderSolution p_Row) => p_Row.State.Mode == ShaderRenderMode.ShaderRenderMode_DeferredShadingGBufferLayout0;

    /// <summary>Why a surface cannot serve as the template for the declarations on the render paths a mesh draws on; none when it can.</summary>
    static IEnumerable<string> CheckTemplate(ShaderDatabaseContainer p_Container, uint p_Key, IReadOnlyList<SubsetDeclaration> p_Declarations)
    {
        foreach (var s_Path in DrawPaths)
        {
            var s_Info = p_Container.Databases.GetValueOrDefault(s_Path)?.ShaderInfos.FirstOrDefault(p_I => p_I.Key == p_Key);
            if (s_Info == null)
            {
                yield return $"no {s_Path} entry";
                continue;
            }

            if (s_Info.BoolParameterRequiredMask != 0)
                yield return $"{s_Path} requires bool parameters";

            foreach (var s_Declaration in p_Declarations)
            {
                var s_Draw = Draw(s_Declaration.Skinning)!;
                var s_Rows = DrawRows(s_Info, s_Declaration).ToList();
                foreach (var (s_Mode, s_Lighting, s_Instancing) in DrawStates)
                {
                    if (!s_Rows.Any(p_S => p_S.State.Mode == s_Mode && p_S.State.ObjectLighting == s_Lighting && p_S.State.InstancingMethod == s_Instancing))
                        yield return $"no {s_Path} solution for {s_Mode} {s_Lighting} {s_Instancing} {s_Draw.Method} declaration 0x{s_Declaration.Hash:x8}";
                }

                foreach (var s_Row in s_Rows)
                foreach (var s_Problem in CheckRow(s_Row))
                    yield return $"{s_Path} {StateName(s_Row)}: {s_Problem}";
            }
        }
    }

    static string StateName(ShaderSolution p_Row) =>
        $"{p_Row.State.Mode} {p_Row.State.ObjectLighting} {p_Row.State.InstancingMethod} {p_Row.State.SkinningMethod} declaration 0x{p_Row.State.GeometryDeclarationHash:x8}";

    /// <summary>Why a template solution's stages cannot be reused: a depth row must not depend on surface parameters.</summary>
    static IEnumerable<string> CheckRow(ShaderSolution p_Row)
    {
        if (p_Row.StateHash != p_Row.State.Hash)
            yield return "state hash mismatch";

        if (p_Row.GeometryPermutation != null || p_Row.VertexPermutation == null || p_Row.PixelPermutation == null)
        {
            yield return "not a vertex and pixel program pair";
            yield break;
        }

        if (p_Row.SurfaceType != SurfaceShaderType.SurfaceShaderType_Opaque)
            yield return $"surface type {p_Row.SurfaceType}";

        var s_Vertex = ShaderProgram.Read(p_Row.VertexPermutation.ShaderBytecode);
        if (!IsColorPass(p_Row))
        {
            if (s_Vertex.Outputs.Any(p_O => p_O.SemanticName != "SV_Position"))
                yield return "depth vertex program passes data to its pixel program";
            if (ShaderProgram.Read(p_Row.PixelPermutation.ShaderBytecode).Resources.Any(p_R => p_R.Kind != ShaderResourceKind.ConstantBuffer))
                yield return "depth pixel program reads a texture";
            if (p_Row.PixelConstants is { } s_Constants && (s_Constants.ExternalValues.Length > 0 || s_Constants.ExternalTextures.Length > 0))
                yield return "depth pass reads surface parameters";
            yield break;
        }
    }


    /// <summary>
    /// Reopens the written database and checks it holds exactly the private surfaces, each with exactly one solution
    /// for every state the declarations draw with, and each passing the checks an existing surface must pass.
    /// </summary>
    void ReadBack(byte[] p_Data, SurfaceDatabaseRequest p_Request)
    {
        var s_Container = Read(p_Data);
        var s_Keys = p_Request.Surfaces.Select(p_S => GetSurfaceKey(p_S.Name)).Order().ToList();
        var s_Problems = new List<string>();
        foreach (var (s_Path, s_Database) in s_Container.Databases)
        {
            if (!s_Database.ShaderInfos.Select(p_I => p_I.Key).Order().SequenceEqual(s_Keys))
                s_Problems.Add($"{s_Path} does not hold exactly the private surfaces");
        }

        var s_Solutions = p_Request.Declarations.Distinct().Count() * DrawStates.Length;
        foreach (var s_Surface in p_Request.Surfaces)
        {
            var s_Key = GetSurfaceKey(s_Surface.Name);
            var s_Request = new SurfaceRequest(s_Surface.Name, p_Request.Declarations, p_Request.Bundles);
            s_Problems.AddRange(CheckDatabase(s_Container, s_Key, s_Request).Select(p_P => $"{s_Surface.Name}: {p_P}"));
            foreach (var s_Database in s_Container.Databases.Values)
            {
                var s_Count = s_Database.ShaderInfos.FirstOrDefault(p_I => p_I.Key == s_Key)?.Solutions.Length ?? 0;
                if (s_Count != s_Solutions)
                    s_Problems.Add($"{s_Surface.Name} {s_Database.RenderPath}: {s_Count} solutions, the declarations draw with {s_Solutions} states");
            }
        }

        if (s_Problems.Count > 0)
            throw new BuildException(BuildError.ReadbackFailed, $"The written shader database does not read back: {string.Join("; ", s_Problems)}.");
    }
}

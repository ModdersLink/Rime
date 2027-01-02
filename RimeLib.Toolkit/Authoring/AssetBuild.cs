using System.Numerics;
using RimeLib.Animation.Authoring;
using RimeLib.Content.Building;
using RimeLib.Content.Frostbite;
using RimeLib.Content.Mounting;
using RimeLib.Frostbite;
using RimeLib.Havok;
using RimeLib.Havok.Authoring;
using RimeLib.Mesh.Authoring;
using RimeLib.Mesh.Sets;
using RimeLib.Shader.Authoring;
using RimeLib.Toolkit.Building;

namespace RimeLib.Toolkit.Authoring;

/// <summary>
/// Runs the build steps of an authored asset and links their outputs into one bundle. The steps pass their results
/// in memory.
/// </summary>
public static partial class AssetBuild
{
    sealed record MeshResult(MeshSetPayload Payload, MeshSummary Summary);

    sealed record MaterialsResult(IReadOnlyList<MaterialBinding> Bindings, IReadOnlyList<PartitionData> Partitions,
        IReadOnlyList<ResourceData> Resources, IReadOnlyList<ChunkData> Chunks, IReadOnlyList<SurfaceTemplate> Templates,
        IReadOnlyList<ReportDependency> Kept);

    sealed record PhysicsResult(ResourceData Resource, PhysicsSummary Summary);

    /// <summary>
    /// A rigid mesh, a composite mesh when the physics has the parts of the asset, or a skinned mesh on the native joints of the
    /// asset's bones.
    /// </summary>
    static MeshInput MeshInput(AssetDocument p_Asset, JointMap? p_Joints)
    {
        var s_Slots = p_Asset.Materials.Select(p_M => p_M.Name).ToArray();
        if (p_Asset.Breakable && p_Asset.Bones.Length > 0)
            throw new BuildException(BuildError.Unsupported,
                "The asset has bones and support connections. A connected breakable model cannot be skinned yet. Remove the connections or the bones.",
                Field: "connections");

        if (p_Asset.Bones.Length == 0)
            return new MeshInput(p_Asset.MeshName, p_Asset.Parts, s_Slots,
                p_Asset.Breakable || p_Asset.HasPhysicsParts ? MeshKind.Composite : MeshKind.Rigid, IsReticle: p_Asset.IsReticle);

        return new MeshInput(p_Asset.MeshName, p_Asset.Parts, s_Slots, MeshKind.Skinned, p_Joints);
    }

    /// <summary>
    /// The connected breakable model of the asset: its parts in document order with their effective support flags, all
    /// its colliders and its support connections. The bone count lets Prepare refuse a skinned one.
    /// </summary>
    static BreakableInput BreakableInput(AssetDocument p_Asset, uint[] p_Materials) =>
        new(p_Asset.Name, p_Asset.Parts.Select((p_P, i) => new BreakablePart(p_P.Id, p_Asset.Fixed[i], p_P.Positions, p_P.Indices, p_Materials[i])).ToArray(),
            p_Asset.Colliders, p_Asset.Connections, p_Asset.Bones.Length);

    static MeshResult Mesh(MeshInput p_Input, EngineType p_Engine)
    {
        var s_Codec = EngineInterfaceRegistry.Create<IMeshSetCodec>(p_Engine);
        if (s_Codec.AuthoredFormat(p_Input.Kind, p_Input.IsReticle) is null)
            throw new BuildException(BuildError.Unsupported, $"This engine has no mesh writer. Build for {EngineType.Frostbite2_0}.", Field: "parts");

        MeshSetModel s_Model;
        MeshSetPayload s_Payload;
        try
        {
            s_Model = MeshBuilder.Build(p_Input, s_Codec);
            s_Payload = s_Codec.Encode(s_Model);
        }
        catch (InvalidDataException s_Error)
        {
            throw new BuildException(BuildError.InvalidInput, s_Error.Message, Field: "parts");
        }

        var s_Summary = MeshSummary.Of(s_Model, s_Codec);
        if (!MeshSummary.Of(s_Codec.Decode(s_Payload), s_Codec).Same(s_Summary))
            throw new BuildException(BuildError.ReadbackFailed, $"Mesh {s_Model.Name} reads back with other declarations or skinning.");

        return new MeshResult(s_Payload, s_Summary);
    }

    /// <summary>
    /// The connected breakable collision of an asset with support connections. Otherwise the ordinary collision of the
    /// asset, or none when it has no colliders without a bone.
    /// </summary>
    static PhysicsResult? Physics(AssetDocument p_Asset, EngineType p_Engine)
    {
        for (var i = 0; i < p_Asset.Colliders.Length; i++)
        {
            var s_Collider = p_Asset.Colliders[i];
            if (s_Collider.Bone == null && (s_Collider.Ragdoll != null || s_Collider.LocalMin != null || s_Collider.LocalMax != null || !s_Collider.BoneCollision))
                throw new BuildException(BuildError.InvalidInput,
                    $"The collider on part {s_Collider.Part} has bone collision or ragdoll settings but no bone. Choose its bone or remove the settings.",
                    Field: $"colliders/{i}/bone");
        }

        CheckLoose(p_Asset);

        // Ordinary collision is every collider without a bone under one root. It is one part, or the parts of the asset when they
        // are of several materials or can be thrown.
        var s_Colliders = p_Asset.Colliders.Where(p_C => p_C.Bone == null).ToList();
        if (p_Asset.Loose != null)
            s_Colliders.AddRange(p_Asset.Parts.Where(p_P => s_Colliders.All(p_C => p_C.Part != p_P.Id)).Select(p_P => Collider.Fit(p_P.Id, p_P.Positions, p_P.Indices)).ToList());

        if (!p_Asset.Breakable && s_Colliders.Count == 0)
            return null;

        var s_PartMaterials = p_Asset.Parts.Select((p_P, i) => PhysicalMaterial(p_Asset, i)).ToArray();
        if (p_Asset.Breakable)
            return BreakablePhysics(p_Asset, s_PartMaterials, p_Engine);

        var s_Missing = s_Colliders.FirstOrDefault(p_C => p_Asset.Parts.All(p_P => p_P.Id != p_C.Part));
        if (s_Missing != null)
            throw new BuildException(BuildError.InvalidInput, $"A collision shape refers to missing part {s_Missing.Part}.", Field: "colliders");

        const int c_MaxParts = 126;
        var s_HasParts = p_Asset.HasPhysicsParts;
        if (s_HasParts && p_Asset.Loose == null && p_Asset.Parts.Length > c_MaxParts)
            throw new BuildException(BuildError.InvalidInput, $"An asset of several materials can have {c_MaxParts} parts.", Field: "parts");

        var s_PartMap = p_Asset.Parts.Index().ToDictionary(p_P => p_P.Item.Id, p_P => s_HasParts ? p_P.Index : 0);
        var s_Materials = s_HasParts ? s_PartMaterials : [s_PartMaterials[Array.FindIndex(p_Asset.Parts, p_P => p_P.Id == s_Colliders[0].Part)]];

        var s_Model = EngineInterfaceRegistry.Create<IHavokObjectModel>(p_Engine);
        List<hkpCollisionShape> s_Shapes;
        List<(Vector3 Min, Vector3 Max)> s_Bounds;
        byte[] s_Data;
        try
        {
            s_Shapes = s_Colliders.Select(p_C =>
            {
                var s_Shape = Collider.Shape(p_C);
                s_Shape.UserData = s_Shape.Material = (uint)s_PartMap[p_C.Part];
                return s_Shape;
            }).ToList();
            // A part without a collider has an empty box.
            s_Bounds = s_Materials.Select((_, i) => s_Colliders.Where(p_C => s_PartMap[p_C.Part] == i).Select(Collider.Box)
                .DefaultIfEmpty().Aggregate((p_A, p_B) => p_A.Union(p_B))).Select(p_Box => (p_Box.Min, p_Box.Max)).ToList();
            s_Data = s_Model.Write(s_Shapes, s_Bounds, s_Materials);
        }
        catch (InvalidDataException s_Error)
        {
            throw new BuildException(BuildError.InvalidInput, s_Error.Message, Field: "colliders");
        }

        var s_Leaves = CheckCollision(s_Model, s_Data, s_Shapes);
        var s_Name = s_Model.ResourceName(p_Asset.Name);
        var s_Summary = new PhysicsSummary(s_Name, nameof(ResourceType.HavokPhysicsData), s_Materials.Length, 1, s_PartMap,
            new CollisionSummary(CollisionSummary.Bounds(s_Bounds), s_Leaves.Select(CollisionLeafSummary.Of).ToArray()), Mass: p_Asset.Loose?.Mass);
        return new PhysicsResult(new ResourceData(s_Name, ResourceType.HavokPhysicsData, s_Data, s_Model.Meta(s_Data)), s_Summary);
    }

    /// <summary>A loose model is one body of convex shapes, and every part that breaks has another one in its place or none.</summary>
    static void CheckLoose(AssetDocument p_Asset)
    {
        static BuildException Invalid(string p_Message, string p_Field) => new(BuildError.InvalidInput, p_Message, Field: p_Field);

        if (p_Asset.Loose is not { } s_Loose)
        {
            var s_Breaking = p_Asset.Parts.Zip(p_Asset.Breaks).FirstOrDefault(p_P => p_P.Second != null).First;
            if (s_Breaking != null)
                throw Invalid($"Part {s_Breaking.Label} has a health, but the model is not loose.", $"parts/{s_Breaking.Id}/health");

            return;
        }

        if (!(s_Loose.Mass > 0) || float.IsInfinity(s_Loose.Mass))
            throw Invalid("Give the loose model a weight of more than 0 kg.", "loose/mass");

        if (p_Asset.Breakable)
            throw Invalid("A loose model cannot have support connections. Remove the connections.", "connections");

        if (p_Asset.Bones.Length > 0)
            throw new BuildException(BuildError.Unsupported, "A loose model cannot have bones.", Field: "bones");

        string Label(string p_Id) => p_Asset.Parts.FirstOrDefault(p_P => p_P.Id == p_Id)?.Label ?? p_Id;

        if (p_Asset.Colliders.FirstOrDefault(p_C => p_C.Kind == "mesh") is { } s_Mesh)
            throw Invalid($"The collider on part {Label(s_Mesh.Part)} is a triangle mesh, which a loose model cannot have. Choose another shape.", "colliders");

        var s_Shown = new HashSet<string>();
        foreach (var (s_Part, s_Break) in p_Asset.Parts.Zip(p_Asset.Breaks))
        {
            if (s_Break == null)
                continue;

            if (!(s_Break.Health >= 0) || float.IsInfinity(s_Break.Health))
                throw Invalid($"The health of part {s_Part.Label} must be 0 or more.", $"parts/{s_Part.Id}/health");

            if (s_Break.Broken is not { } s_Broken)
                continue;

            var s_Index = Array.FindIndex(p_Asset.Parts, p_P => p_P.Id == s_Broken);
            if (s_Index < 0)
                throw Invalid($"The broken model of part {s_Part.Label} is not in the asset.", $"parts/{s_Part.Id}/broken");

            if (s_Broken == s_Part.Id || p_Asset.Breaks[s_Index] != null)
                throw Invalid($"{Label(s_Broken)} is the broken model of part {s_Part.Label}, so it cannot break itself.", $"parts/{s_Part.Id}/broken");

            if (!s_Shown.Add(s_Broken))
                throw Invalid($"{Label(s_Broken)} is the broken model of two parts. Give each one its own.", $"parts/{s_Part.Id}/broken");
        }
    }

    /// <summary>The written collision reads back with every convex leaf and every triangle of the shapes.</summary>
    static IReadOnlyList<hkpCollisionShape> CheckCollision(IHavokObjectModel p_Model, byte[] p_Data, IReadOnlyList<hkpCollisionShape> p_Shapes)
    {
        IReadOnlyList<hkpCollisionShape> s_Leaves;
        try
        {
            s_Leaves = p_Model.Leaves(p_Data);
        }
        catch (Exception s_Error) when (s_Error is InvalidDataException or NotSupportedException)
        {
            throw new BuildException(BuildError.ReadbackFailed, s_Error.Message, Field: "colliders");
        }

        var s_Convex = s_Leaves.Count(p_L => p_L.Kind != "mesh");
        var s_Triangles = s_Leaves.Where(p_L => p_L.Kind == "mesh").Sum(p_L => p_L.Indices.Count);
        if (s_Convex != p_Shapes.Count(p_S => p_S.Kind != "mesh") || s_Triangles != p_Shapes.Where(p_S => p_S.Kind == "mesh").Sum(p_S => p_S.Indices.Count))
            throw new BuildException(BuildError.ReadbackFailed, "The collision read back with a different number of shapes or triangles.", Field: "colliders");

        return s_Leaves;
    }

    static uint PhysicalMaterial(AssetDocument p_Asset, int p_Part)
    {
        var s_Part = p_Asset.Parts[p_Part];
        if (p_Asset.MadeOf[p_Part] is not { } s_Name || !p_Asset.PhysicalMaterials.TryGetValue(s_Name, out var s_Material))
            throw new BuildException(BuildError.InvalidInput,
                $"Part {s_Part.Label} is made of {p_Asset.MadeOf[p_Part] ?? "nothing"}. Choose {string.Join(", ", p_Asset.PhysicalMaterials.Keys)}.",
                Field: $"parts/{s_Part.Id}/madeOf");

        return p_Asset.Breakable && !p_Asset.Fixed[p_Part] || p_Asset.Breaks[p_Part] != null ? s_Material.Breaks : s_Material.Stays;
    }

    /// <summary>One main body with a child per part, in document order, and the asset's support connections.</summary>
    static PhysicsResult BreakablePhysics(AssetDocument p_Asset, uint[] p_Materials, EngineType p_Engine)
    {
        // The writer's messages name the part, collider or connection.
        BreakableBuild s_Build;
        try
        {
            s_Build = EngineInterfaceRegistry.Create<IBreakableBuilder>(p_Engine).Build(BreakableInput(p_Asset, p_Materials).Prepare());
        }
        catch (InvalidDataException s_Error)
        {
            throw new BuildException(BuildError.InvalidInput, s_Error.Message);
        }
        catch (NotSupportedException s_Error)
        {
            throw new BuildException(BuildError.Unsupported, s_Error.Message);
        }

        var s_PartMap = new Dictionary<string, int>();
        for (var i = 0; i < s_Build.Parts.Count; i++)
            s_PartMap.Add(s_Build.Parts[i], i);

        var s_Summary = new PhysicsSummary(s_Build.ResourceName, s_Build.Type.ToString(), s_Build.Readback.PartCount, 1, s_PartMap, null,
            BreakableSummary.Of(s_Build.Parts, s_Build.Readback));
        return new PhysicsResult(new ResourceData(s_Build.ResourceName, s_Build.Type, s_Build.Data, s_Build.Meta), s_Summary);
    }

    /// <summary>The binding of every material slot, in slot order, and the outputs of the private surfaces.</summary>
    static MaterialsResult Materials(AssetDocument p_Asset, IEngineMounter p_Mounter, AssetTarget p_Target, IAssetPartitions p_Partitions,
        Task<MeshResult> p_Mesh, KeptParts? p_Kept = null, LensEdge? p_Edge = null)
    {
        var s_Codec = EngineInterfaceRegistry.Create<ISurfaceCodec>(p_Mounter.GetEngineType());
        var s_Private = p_Asset.Materials.Where(p_M => p_Target.Override("surface/" + p_M.Id) == null).ToList();

        // The images, the mesh and the shader database take most of the time, so they are made side by side, each image once.
        var s_TextureTasks = s_Private.Where(p_M => p_M.Texture != null)
            .DistinctBy(p_M => p_M.Texture).ToDictionary(p_M => p_M.Texture!, p_M => Task.Run(() => Texture(p_Asset, p_Partitions, p_M)));
        // The subsets of kept parts are the last ones, and the game has their surfaces.
        var s_Declarations = p_Mesh.GetAwaiter().GetResult().Summary.Declarations[..^(p_Kept?.Subsets.Count ?? 0)];
        var s_SurfacesTask = s_Private.Count > 0 ? Task.Run(() => BuildPrivateSurfaces(p_Asset, p_Mounter, p_Target, s_Private, s_Declarations, p_Edge)) : null;

        var s_Bindings = new List<MaterialBinding>();
        var s_Textures = new Dictionary<Guid, TextureData>();
        foreach (var s_Material in p_Asset.Materials)
        {
            var s_Key = "surface/" + s_Material.Id;
            var s_Name = p_Target.Override(s_Key);
            if (s_Name == null)
            {
                CheckTextureBinding(s_Material, s_Codec.DiffuseParameter);
                var s_Binding = PrivateBinding(p_Asset, s_Material);
                if (s_Material.Texture != null)
                {
                    var s_Texture = s_TextureTasks[s_Material.Texture].GetAwaiter().GetResult();
                    s_Textures[s_Texture.Summary.Partition] = s_Texture;
                    s_Binding = s_Binding with { Texture = s_Texture.Summary };
                }

                s_Bindings.Add(s_Binding);
                continue;
            }

            var s_Field = "target.overrides." + s_Key;
            if (s_Material.Expression != null)
                throw new BuildException(BuildError.Unsupported,
                    $"Material {s_Material.Name} has an expression, which an existing surface cannot draw. Remove the override \"{s_Key}\" " +
                    "to build a private surface, or remove the expression.", Slot: s_Material.Id, Field: s_Field);

            if (s_Material.Texture != null)
                throw new BuildException(BuildError.Unsupported,
                    $"Material {s_Material.Name} has a texture, and an existing surface cannot be checked for its texture binding yet. " +
                    $"Remove the override \"{s_Key}\" to build a private surface, or remove the texture.", Slot: s_Material.Id, Field: s_Field);

            var s_Surface = p_Partitions.Surface(p_Mounter, p_Target, s_Material.Id, s_Name);
            var s_Check = s_Codec.Check(p_Mounter, new SurfaceRequest(s_Surface.Selected, s_Declarations, p_Target.Bundles));
            if (s_Check.Problems.Count > 0)
                throw new BuildException(BuildError.OverrideInvalid,
                    $"Surface {s_Name} cannot draw material {s_Material.Name}: {string.Join("; ", s_Check.Problems)}.",
                    Slot: s_Material.Id, Field: s_Field);

            s_Bindings.Add(new MaterialBinding(s_Material.Id, s_Material.Name, Color(s_Material), s_Surface, s_Check.Databases));
        }

        var s_Resources = s_Textures.Values.Select(p_T => p_T.Resource).ToList();
        var s_Templates = new List<SurfaceTemplate>();
        if (s_SurfacesTask != null)
        {
            var s_Surfaces = s_SurfacesTask.GetAwaiter().GetResult();
            s_Resources.Add(p_Partitions.ShaderDatabase(p_Asset, s_Surfaces.Data));
            s_Templates.AddRange(s_Surfaces.Templates);
        }

        List<PartitionData> s_MaterialPartitions = [..p_Partitions.Materials(p_Asset, s_Bindings, p_Kept), ..s_Textures.Values.Select(p_T => p_T.Partition)];
        return new MaterialsResult(s_Bindings, s_MaterialPartitions, s_Resources, s_Textures.Values.Select(p_T => p_T.Chunk).ToList(), s_Templates, p_Kept?.Dependencies ?? []);
    }

    /// <summary>The effective color of a slot with four values.</summary>
    static float[] Color(AssetMaterial p_Material)
    {
        if (p_Material.Color is not { Length: 3 or 4 } || p_Material.Color.Any(p_C => !float.IsFinite(p_C)))
            throw new BuildException(BuildError.InvalidInput, $"Material {p_Material.Name} needs a color with 3 or 4 finite values.",
                Slot: p_Material.Id, Field: "color");

        return p_Material.Color.Length == 4 ? p_Material.Color : [..p_Material.Color, 1];
    }

    /// <summary>A slot drawn by a surface generated into the asset's own bundle.</summary>
    static MaterialBinding PrivateBinding(AssetDocument p_Asset, AssetMaterial p_Material)
    {
        var s_Bundle = AssetIds.Bundle(p_Asset);
        var s_Surface = new ReportDependency("surface/" + p_Material.Id, null, PrivateSurfaceName(p_Asset, p_Material), s_Bundle, s_Bundle,
            AssetIds.For(p_Asset.Id, "shader/" + p_Material.Id), AssetIds.For(p_Asset.Id, "shader/" + p_Material.Id + "/root"),
            "private surface", Copied: true);
        // An expression gives the whole color, so the instance multiplier is white and the tint is applied once.
        float[] s_Color = p_Material.Expression != null ? [1, 1, 1, 1] : Color(p_Material);
        return new MaterialBinding(p_Material.Id, p_Material.Name, s_Color, s_Surface, [s_Bundle + "/shaderdb"], Private: true);
    }

    static TextureData Texture(AssetDocument p_Asset, IAssetPartitions p_Partitions, AssetMaterial p_Material)
    {
        const string c_Prefix = "data:image/png;base64,";
        if (!p_Material.Texture!.StartsWith(c_Prefix, StringComparison.Ordinal))
            throw new BuildException(BuildError.InvalidInput, $"The texture of material {p_Material.Name} must be an embedded PNG ({c_Prefix}...).",
                Slot: p_Material.Id, Field: "texture");

        try
        {
            return p_Partitions.Texture(p_Asset, Convert.FromBase64String(p_Material.Texture[c_Prefix.Length..]));
        }
        catch (Exception s_Error) when (s_Error is FormatException or InvalidDataException)
        {
            throw new BuildException(BuildError.InvalidInput, $"The texture of material {p_Material.Name} cannot be used. {s_Error.Message}",
                Slot: p_Material.Id, Field: "texture");
        }
    }

    /// <summary>The surface asset name of a slot's private surface, as the existing writer named it.</summary>
    static string PrivateSurfaceName(AssetDocument p_Asset, AssetMaterial p_Material) =>
        $"{p_Asset.Name}/materials/{AssetIds.For(p_Asset.Id, "material/" + p_Material.Id)}".ToLowerInvariant();

    /// <summary>
    /// The complete shader database of the asset's private surfaces, the slots without a surface override in slot order.
    /// The texture a surface samples is named by its parameter, so the database needs no image.
    /// </summary>
    static SurfaceDatabase BuildPrivateSurfaces(AssetDocument p_Asset, IEngineMounter p_Mounter, AssetTarget p_Target,
        IReadOnlyList<AssetMaterial> p_Materials, IReadOnlyList<SubsetDeclaration> p_Declarations, LensEdge? p_Edge = null)
    {
        var s_First = p_Materials[0];
        if (!EngineInterfaceRegistry.IsSupported<ISurfaceCodec>(p_Mounter.GetEngineType()))
            throw new BuildException(BuildError.ShaderCompilerUnavailable,
                $"Material {s_First.Name} needs a private surface, and this engine has no surface database builder. " +
                $"Name an existing surface with the target override \"surface/{s_First.Id}\".", Slot: s_First.Id,
                Field: "target.overrides.surface/" + s_First.Id);

        var s_Codec = EngineInterfaceRegistry.Create<ISurfaceCodec>(p_Mounter.GetEngineType());
        var s_Request = new SurfaceDatabaseRequest(p_Materials.Select(p_M => PrivateSurface(p_Asset, p_M, s_Codec.DiffuseParameter)).ToList(), p_Declarations.ToList(),
            p_Target.Bundles, p_Target.Level, p_Asset.IsReticle, p_Edge);
        try
        {
            return s_Codec.Build(p_Mounter, s_Request);
        }
        catch (BuildException s_Error)
        {
            var s_Slot = p_Materials.FirstOrDefault(p_M => PrivateSurfaceName(p_Asset, p_M) == s_Error.Error.Surface)?.Id;
            throw new BuildException(s_Error.Error with { Slot = s_Slot, Field = s_Error.Error.Node != null ? "expression" : s_Error.Error.Field });
        }
    }

    /// <summary>
    /// The private surface of a slot. A texture without an expression is sampled as the diffuse color. An expression
    /// may sample only the slot's own texture, the parameter p_Diffuse, and a slot's texture must be sampled.
    /// </summary>
    static PrivateSurface PrivateSurface(AssetDocument p_Asset, AssetMaterial p_Material, string p_Diffuse)
    {
        var s_Name = PrivateSurfaceName(p_Asset, p_Material);
        var s_Expression = p_Material.Expression;
        if (s_Expression == null)
        {
            if (p_Material.Texture == null)
                return new PrivateSurface(s_Name, Heat: p_Material.Heat);

            s_Expression = new MaterialExpression(
                [new ExpressionNode("texture", "Sample", Texture: p_Diffuse), new ExpressionNode("surface", "Surface")],
                [new ExpressionLink("texture", "rgba", "surface", "diffuse")], "surface");
            return new PrivateSurface(s_Name, s_Expression, p_Material.Heat, p_Asset.RunningAxis);
        }

        var s_Other = SampleNodes(p_Material).FirstOrDefault(p_N => !string.Equals(p_N.Texture, p_Diffuse, StringComparison.OrdinalIgnoreCase));
        if (s_Other != null)
            throw new BuildException(BuildError.InvalidInput,
                $"Sample node {s_Other.Id} of material {p_Material.Name} reads {s_Other.Texture}. A material has one texture, {p_Diffuse}.",
                Slot: p_Material.Id, Field: "expression", Node: s_Other.Id);

        return new PrivateSurface(s_Name, s_Expression, p_Material.Heat, p_Asset.RunningAxis);
    }

    static IEnumerable<ExpressionNode> SampleNodes(AssetMaterial p_Material) =>
        (p_Material.Expression?.Nodes ?? []).Where(p_N => p_N.Op == "Sample");

    /// <summary>
    /// The texture an expression samples is the slot's own image, and an image is sampled. A shader-only build names the
    /// binding by its Sample node alone and needs no image.
    /// </summary>
    static void CheckTextureBinding(AssetMaterial p_Material, string p_Diffuse)
    {
        if (p_Material.Expression == null)
            return;

        var s_Sample = SampleNodes(p_Material).FirstOrDefault();
        if (s_Sample != null && p_Material.Texture == null)
            throw new BuildException(BuildError.InvalidInput, $"Sample node {s_Sample.Id} of material {p_Material.Name} reads a texture, and the material has none.",
                Slot: p_Material.Id, Field: "expression", Node: s_Sample.Id);

        if (s_Sample == null && p_Material.Texture != null)
            throw new BuildException(BuildError.InvalidInput,
                $"Material {p_Material.Name} has a texture that its expression does not sample. Add a Sample node of {p_Diffuse} or remove the texture.",
                Slot: p_Material.Id, Field: "expression");
    }

    /// <summary>
    /// Builds the complete shader database of the asset's private surfaces and nothing else. The input is a shader
    /// request that names the asset document and the mesh declarations.
    /// </summary>
    public static BuildReport Shaders((AssetDocument Asset, IReadOnlyList<SubsetDeclaration> Declarations) p_Input, IEngineMounter p_Mounter, string p_Output)
    {
        var s_Engine = RequireAuthoring(p_Mounter);
        var (s_Asset, s_Declarations) = p_Input;
        s_Asset.RejectUnsupported("materials/", "build_shaders");
        var s_Partitions = EngineInterfaceRegistry.Create<IAssetPartitions>(s_Engine);
        var s_Target = RequireMountedTarget(s_Asset, p_Mounter, s_Partitions);

        var s_Private = s_Asset.Materials.Where(p_M => s_Target.Override("surface/" + p_M.Id) == null).ToList();
        if (s_Private.Count == 0)
            throw new BuildException(BuildError.InvalidInput, "Every material names an existing surface, so the asset has no private surface to build.",
                Field: "target.overrides");

        var s_Surfaces = BuildPrivateSurfaces(s_Asset, p_Mounter, s_Target, s_Private, s_Declarations);
        var s_Database = s_Partitions.ShaderDatabase(s_Asset, s_Surfaces.Data);

        Directory.CreateDirectory(p_Output);
        File.WriteAllBytes(Path.Join(p_Output, "shaderdb.data"), s_Database.Data);
        File.WriteAllBytes(Path.Join(p_Output, "shaderdb.meta"), s_Database.Meta);

        return new BuildReport("build_shaders", s_Asset.Id, s_Asset.Name, s_Asset.Target)
        {
            Declarations = s_Declarations.ToArray(),
            Materials = s_Private.Select(p_M => PrivateBinding(s_Asset, p_M)).ToList(),
            Templates = s_Surfaces.Templates.ToList(),
            Warnings = s_Surfaces.Warnings.ToList(),
            Entries = [new ReportEntry("resource", s_Database.Name, s_Database.Type.ToString(), "shaderdb.data", "shaderdb.meta")],
            Files = ["shaderdb.data", "shaderdb.meta"]
        };
    }

    /// <summary>Reads a shader request file and the asset document it names, relative to the request's folder.</summary>
    public static (AssetDocument Asset, IReadOnlyList<SubsetDeclaration> Declarations) ShaderInput(string p_Input)
    {
        var s_Request = AssetDocument.ReadRequest(p_Input);
        var s_Declarations = s_Request.Declarations;
        if (s_Declarations is not { Length: > 0 } || s_Declarations.Any(p_D => p_D == null || !Enum.IsDefined(p_D.Skinning)))
            throw new BuildException(BuildError.InvalidInput, "Name the mesh declarations the surfaces draw, each with its hash and skinning.", Field: "declarations");

        return (AssetDocument.Load(s_Request), s_Declarations);
    }

    public static BuildReport Asset(AssetDocument p_Asset, IEngineMounter p_Mounter, string p_Output)
    {
        p_Asset.RejectUnsupported("", "build_asset");
        var s_Engine = RequireAuthoring(p_Mounter);

        // A connected breakable model with bones is refused by the mesh step before its joints are checked.
        var s_Joints = p_Asset.Bones.Length > 0 && !p_Asset.Breakable ? Joints(p_Asset, s_Engine) : null;
        var s_Mesh = Mesh(MeshInput(p_Asset, s_Joints), s_Engine);
        var s_Physics = Physics(p_Asset, s_Engine);
        var s_Rig = RigPhysics(p_Asset, s_Engine, s_Joints);
        var s_Animation = Animation(p_Asset, s_Engine, s_Joints);

        var s_Partitions = EngineInterfaceRegistry.Create<IAssetPartitions>(s_Engine);
        var s_Target = RequireMountedTarget(p_Asset, p_Mounter, s_Partitions);
        var s_Materials = Materials(p_Asset, p_Mounter, s_Target, s_Partitions, Task.FromResult(s_Mesh));
        var (s_Effects, s_MissingEffects) = BreakEffects(p_Asset, p_Mounter, s_Target, s_Partitions);
        s_Materials = s_Materials with { Kept = [..s_Materials.Kept, ..s_Effects.Values] };

        var s_Report = Link(p_Asset, p_Mounter, s_Target, s_Partitions, s_Mesh, s_Physics, s_Rig, s_Animation, s_Materials, s_Effects, p_Output);
        s_Report.Warnings.AddRange(s_MissingEffects);
        return s_Report;
    }

    /// <summary>The effects of the parts that break by their names, and a warning for each that the level does not have.</summary>
    static (Dictionary<string, ReportDependency> Effects, List<string> Warnings) BreakEffects(AssetDocument p_Asset, IEngineMounter p_Mounter, AssetTarget p_Target,
        IAssetPartitions p_Partitions)
    {
        var s_Effects = new Dictionary<string, ReportDependency>();
        var s_Warnings = new List<string>();
        foreach (var s_Name in p_Asset.Breaks.Select(p_B => p_B?.Effect).OfType<string>().Distinct())
        {
            try
            {
                s_Effects.Add(s_Name, p_Partitions.Effect(p_Mounter, p_Target, s_Name));
            }
            catch (BuildException s_Error) when (s_Error.Error.Code == BuildError.DependencyMissing)
            {
                s_Warnings.Add($"The model is built without an effect that this level does not have: {s_Error.Message}");
            }
        }

        return (s_Effects, s_Warnings);
    }

    static BuildReport Link(AssetDocument p_Asset, IEngineMounter p_Mounter, AssetTarget p_Target, IAssetPartitions p_Partitions, MeshResult p_Mesh,
        PhysicsResult? p_Physics, RigPhysicsData? p_Rig, AnimationData? p_Animation, MaterialsResult p_Materials,
        IReadOnlyDictionary<string, ReportDependency> p_Effects, string p_Output)
    {
        var s_LodGroup = p_Partitions.LodGroup(p_Mounter, p_Target, p_Asset.LodGroup);

        if (p_Physics != null && !p_Physics.Summary.PartMap.Keys.Order().SequenceEqual(p_Asset.Parts.Select(p_P => p_P.Id).Order()))
            throw new BuildException(BuildError.IncompatibleReports, "The physics part mapping does not match the asset's parts.");

        CheckParts(p_Asset, p_Mesh.Summary, p_Physics?.Summary);

        if ((p_Animation != null) != (p_Mesh.Summary.Kind == nameof(MeshKind.Skinned)))
            throw new BuildException(BuildError.IncompatibleReports, $"A {p_Mesh.Summary.Kind} mesh cannot be linked {(p_Animation == null ? "without" : "with")} an animation.");

        var s_Skeleton = p_Animation?.Summary.Skeleton;
        if (p_Rig?.Summary.BoneCollision is { } s_BoneCollision &&
            (s_Skeleton == null || s_BoneCollision.SkeletonPartition != s_Skeleton.Partition || s_BoneCollision.SkeletonInstance != s_Skeleton.Instance))
            throw new BuildException(BuildError.IncompatibleReports, $"Bone collision {s_BoneCollision.Asset.Name} names another skeleton than the asset's.");

        List<ResourceData> s_Resources = [];
        if (p_Physics != null)
            s_Resources.Add(p_Physics.Resource);
        if (p_Animation != null)
            s_Resources.Add(p_Animation.Bank);
        if (p_Rig?.Ragdoll != null)
            s_Resources.Add(p_Rig.Ragdoll);

        List<PartitionData> s_Outputs = [..p_Partitions.Model(p_Asset, p_Mesh.Summary, p_Physics?.Summary, p_Animation?.Summary, p_Materials.Bindings, s_LodGroup, p_Effects)];
        if (p_Animation != null)
            s_Outputs.AddRange([p_Animation.Skeleton, p_Animation.Set]);
        if (p_Rig != null)
            s_Outputs.AddRange(p_Rig.Partitions);

        var s_Report = new BuildReport("build_asset", p_Asset.Id, p_Asset.Name, p_Target)
        {
            Physics = p_Physics?.Summary,
            RigPhysics = p_Rig?.Summary,
            Animation = p_Animation?.Summary
        };
        Write(s_Report, p_Asset, p_Mounter, p_Partitions, p_Mesh, p_Materials, s_LodGroup, s_Resources, s_Outputs, p_Output);

        var s_Blueprint = new AssetReference(p_Asset.Name.ToLowerInvariant(), AssetIds.For(p_Asset.Id, "model"), AssetIds.For(p_Asset.Id, "blueprint"));
        s_Report.Runtime = new RuntimeSummary(AssetIds.Bundle(p_Asset), s_Blueprint, p_Animation?.Runtime, p_Rig?.Summary.BoneCollision?.Asset,
            p_Rig?.Summary.Ragdoll?.Asset);
        s_Report.Warnings.AddRange(RigWarnings(p_Rig?.Summary));
        return s_Report;
    }

    /// <summary>
    /// Writes the asset's bundle with its mesh, its materials and the given resources and partitions, reads it back and
    /// adds its contents to the report. The report already holds the physics and animation the partitions refer to.
    /// </summary>
    static void Write(BuildReport p_Report, AssetDocument p_Asset, IEngineMounter p_Mounter, IAssetPartitions p_Partitions, MeshResult p_Mesh,
        MaterialsResult p_Materials, OwnLodGroup p_LodGroup, IReadOnlyList<ResourceData> p_Resources, IReadOnlyList<PartitionData> p_Outputs,
        string p_Output)
    {
        var s_BundleName = AssetIds.Bundle(p_Asset);
        var s_Bundle = BundleBuilder.Create(s_BundleName);
        var s_Payload = p_Mesh.Payload;
        s_Bundle.WithResource(p_Mesh.Summary.Name, new MemoryResource(p_Mesh.Summary.Name, s_Payload.Data, ResourceType.MeshSet, s_Payload.Meta));

        foreach (var s_Resource in p_Resources.Concat(p_Materials.Resources))
        {
            if (s_Bundle.GetResources().ContainsKey(s_Resource.Name))
                throw new BuildException(BuildError.IncompatibleReports, $"Two outputs are named {s_Resource.Name}.");

            s_Bundle.WithResource(s_Resource);
        }

        foreach (var s_Chunk in p_Materials.Chunks)
        {
            if (s_Bundle.GetChunks().ContainsKey(AssetIds.Reference(s_Chunk.Id)))
                throw new BuildException(BuildError.IncompatibleReports, $"Two chunks have the id {s_Chunk.Id}.");

            s_Bundle.WithChunk(s_Chunk);
        }

        foreach (var s_Partition in p_Outputs.Concat(p_Materials.Partitions))
        {
            if (s_Bundle.GetPartitions().ContainsKey(s_Partition.Name))
                throw new BuildException(BuildError.IncompatibleReports, $"Two outputs are named {s_Partition.Name}.");

            s_Bundle.WithPartition(s_Partition);
        }

        p_Report.Mesh = p_Mesh.Summary;
        p_Report.Materials.AddRange(p_Materials.Bindings);
        p_Report.Templates.AddRange(p_Materials.Templates);
        p_Report.Dependencies.AddRange([p_LodGroup.Source, ..p_Materials.Bindings.Where(p_B => !p_B.Private).Select(p_B => p_B.Surface), ..p_Materials.Kept]);

        var (s_File, s_Warnings) = WriteVerified(p_Mounter, s_Bundle, s_BundleName, p_Output, p_Path =>
            p_Partitions.Verify(p_Mounter, p_Path, s_Bundle, p_Report.Physics, p_Report.RigPhysics, p_Report.Animation,
                p_Materials.Bindings.Where(p_B => p_B.Texture != null).Select(p_B => p_B.Texture!).ToList(),
                [..p_Materials.Bindings.Select(p_B => p_B.Surface), ..p_Materials.Kept]));
        p_Report.Warnings.AddRange(s_Warnings);
        p_Report.Warnings.AddRange(LargeTextures(p_Materials.Bindings));
        p_Report.Files.AddRange([s_File + ".sb", s_File + ".toc"]);

        foreach (var (s_Name, s_Resource) in s_Bundle.GetResources())
            p_Report.Entries.Add(new ReportEntry("resource", s_Name, s_Resource.GetResourceType().ToString(), s_File + ".sb", null));
        foreach (var s_Name in s_Bundle.GetPartitions().Keys)
            p_Report.Entries.Add(new ReportEntry("partition", s_Name, null, s_File + ".sb", null));
        foreach (var (s_Id, s_Chunk) in s_Bundle.GetChunks())
            p_Report.Entries.Add(new ReportEntry("chunk", s_Id.ToString(), null, s_File + ".sb", null, NameHash: s_Chunk.GetAssetNameHash()));
    }

    /// <summary>A warning for each large image that could not be compressed.</summary>
    static IEnumerable<string> LargeTextures(IReadOnlyList<MaterialBinding> p_Bindings) =>
        from s_Binding in p_Bindings
        where s_Binding.Texture is { Width: var s_Width, Height: var s_Height } && (s_Width % 4 != 0 || s_Height % 4 != 0) && s_Width * s_Height >= 256 * 256
        select $"The image of material {s_Binding.Name} is {s_Binding.Texture!.Width}x{s_Binding.Texture.Height}. It takes 4 to 8 times more space than needed, " +
            "because the game compresses only images whose width and height are multiples of 4.";

    /// <summary>
    /// Writes a bundle into a superbundle of its name under the output directory and checks the files with p_Verify, which
    /// takes their path without extension. Files that fail are deleted. Returns that path relative to the output directory.
    /// </summary>
    static (string File, IReadOnlyList<string> Warnings) WriteVerified(IEngineMounter p_Mounter, BundleBuilder p_Bundle, string p_Name, string p_Output,
        Action<string> p_Verify) =>
        WriteVerified(SuperbundleBuilder.Create(p_Mounter.GetEngineType(), p_Name).WithBundle(p_Bundle.Build()), p_Mounter, p_Name, p_Output, p_Verify);

    static (string File, IReadOnlyList<string> Warnings) WriteVerified(SuperbundleBuilder p_Superbundle, IEngineMounter p_Mounter, string p_Name, string p_Output,
        Action<string> p_Verify)
    {
        var s_File = "sb/Win32/" + p_Name["win32/".Length..];
        var s_Warnings = SuperbundleOutput.Write(p_Superbundle, p_Output, s_File, p_Mounter);
        var s_Path = Path.Join(p_Output, s_File);
        try
        {
            p_Verify(s_Path);
        }
        catch (Exception s_Error)
        {
            File.Delete(s_Path + ".sb");
            File.Delete(s_Path + ".toc");
            throw s_Error as BuildException ?? new BuildException(BuildError.ReadbackFailed, s_Error.Message);
        }

        return (s_File, s_Warnings);
    }

    /// <summary>
    /// Physics with several parts has those of the asset: asset part i is physics part i and, without a skin, composite mesh
    /// part i. The subsets of that mesh draw exactly the parts that have triangles. Any other model has no composite mesh.
    /// </summary>
    static void CheckParts(AssetDocument p_Asset, MeshSummary p_Mesh, PhysicsSummary? p_Physics)
    {
        var s_HasParts = p_Physics?.PartCount > 1;
        if (s_HasParts && !p_Asset.Parts.Select((p_P, i) => p_Physics!.PartMap[p_P.Id] == i).All(p_Same => p_Same))
            throw new BuildException(BuildError.IncompatibleReports, "The parts of the physics are not those of the asset in order.");

        if (p_Mesh.Kind == nameof(MeshKind.Skinned))
            return;

        if (s_HasParts != (p_Mesh.Kind == nameof(MeshKind.Composite)))
            throw new BuildException(BuildError.IncompatibleReports, $"A {p_Mesh.Kind} mesh cannot be linked with {p_Physics?.PartCount ?? 0} physics parts.");

        if (!s_HasParts)
            return;

        if (p_Mesh.Parts != p_Asset.Parts.Length)
            throw new BuildException(BuildError.IncompatibleReports, $"The composite mesh has {p_Mesh.Parts} parts and the asset {p_Asset.Parts.Length}.");

        var s_Drawn = Enumerable.Range(0, p_Asset.Parts.Length).Where(i => p_Asset.Parts[i].Indices.Length > 0);
        if (!p_Mesh.SubsetParts!.SelectMany(p_S => p_S).Distinct().Order().SequenceEqual(s_Drawn))
            throw new BuildException(BuildError.IncompatibleReports, "The composite mesh's part masks do not draw exactly the parts with triangles.");
    }

    /// <summary>Checks the name that a request gives its build. It becomes part of game paths.</summary>
    static void RequireBuildId(string? p_Id, string p_What, string p_Field)
    {
        if (string.IsNullOrWhiteSpace(p_Id) || p_Id.Any(p_C => !char.IsAsciiLetterOrDigit(p_C) && p_C != '-'))
            throw new BuildException(BuildError.InvalidInput, $"Name the {p_What} build with letters, digits and dashes.", Field: p_Field);
    }

    /// <summary>The mounted engine, when it has an asset writer. Its builders and codecs then cover every build step.</summary>
    static EngineType RequireAuthoring(IEngineMounter p_Mounter)
    {
        var s_Engine = p_Mounter.GetEngineType();
        if (!EngineInterfaceRegistry.IsSupported<IAssetPartitions>(s_Engine))
            throw new BuildException(BuildError.Unsupported, $"This engine has no asset writer. Build for {EngineType.Frostbite2_0}.");

        return s_Engine;
    }

    static AssetTarget RequireMountedTarget(AssetDocument p_Asset, IEngineMounter p_Mounter, IAssetPartitions p_Partitions)
    {
        var s_Target = p_Asset.RequireTarget();
        if (s_Target.Bundles is not { Length: > 0 })
            throw new BuildException(BuildError.InvalidInput, "The target names no bundles.", Field: "target.bundles");

        var s_Missing = p_Partitions.MissingBundles(p_Mounter, s_Target);
        if (s_Missing.Count > 0)
            throw new BuildException(BuildError.TargetNotMounted, $"Mount the target bundles first: {string.Join(", ", s_Missing)}.", Field: "target.bundles");

        return s_Target;
    }
}

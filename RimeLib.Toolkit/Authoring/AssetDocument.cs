using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;
using RimeLib.Animation.Authoring;
using RimeLib.Havok.Authoring;
using RimeLib.Json;
using RimeLib.Mesh.Authoring;
using RimeLib.Shader.Authoring;

namespace RimeLib.Toolkit.Authoring;

/// <summary>
/// Texture is the slot's image as Blender sends it, an embedded PNG data URI. Expression is the slot's typed material
/// graph. Without one, the slot's color multiplies its texture, or is the color alone. A document can also have the
/// slot's material (the key of the Blender material, when Id is the slot's own), textureError in place of an image that
/// Blender could not export, and lastTexture. <see cref="AssetEditor"/> reads those. Heat is for build_vehicle_model.
/// </summary>
public sealed record AssetMaterial(string Id, string Name, float[] Color, string? Texture = null, MaterialExpression? Expression = null,
    float? Heat = null);

/// <summary>
/// The level, mode and bundles of the mounted game the asset is built for. Overrides gives
/// "surface/&lt;slot id&gt;" the name of a partition.
/// </summary>
public sealed record AssetTarget(string Level, string? Mode, string[] Bundles, Dictionary<string, string>? Overrides = null,
    string[]? Superbundles = null)
{
    public string? Override(string p_Key) => Overrides?.GetValueOrDefault(p_Key);
}

/// <summary>
/// The physical material of a part, which decides what breaks it and what a hit on it looks and sounds like: the number as a
/// physics resource stores it, for a part that stays and for one that weapons can break.
/// </summary>
public sealed record PartMaterial(uint Stays, uint Breaks);

/// <summary>A model that can be pushed and thrown. Mass is in kilograms.</summary>
public sealed record LooseModel(float Mass);

/// <summary>
/// How a part of a loose model breaks. Health is the damage that it takes. Broken is the id of the part that is then in its
/// place, or null when nothing is. Effect is the name of the effect that plays.
/// </summary>
public sealed record PartBreak(float Health, string? Broken = null, string? Effect = null);

/// <summary>
/// The effective asset document. Fields this build cannot write yet are kept in <see cref="Unsupported"/>
/// as paths such as "animation/states/&lt;id&gt;/x", so each step can refuse the data it would lose.
/// Bones, clips and the animation graph are the effective rig: the graph has no node layout. Connections are the
/// support links of a connected breakable model, written as [part id, part id] pairs, and Fixed[i] is the effective
/// support flag of part i.
/// </summary>
public sealed record AssetDocument(string Id, string Name, MeshPart[] Parts, AssetMaterial[] Materials, AssetTarget? Target,
    Collider[] Colliders, Joint[] Bones, Clip[] Clips, AnimationGraph? Animation)
{
    [JsonIgnore]
    public IReadOnlyList<string> Unsupported { get; init; } = [];

    [JsonIgnore]
    public IReadOnlyList<SupportConnection> Connections { get; init; } = [];

    [JsonIgnore]
    public IReadOnlyList<bool> Fixed { get; init; } = [];

    /// <summary>What each part is made of, a name of <see cref="PhysicalMaterials"/>, in the order of the parts.</summary>
    [JsonIgnore]
    public IReadOnlyList<string?> MadeOf { get; init; } = [];

    /// <summary>Null for a model that stays where it is placed.</summary>
    public LooseModel? Loose { get; init; }

    /// <summary>How each part of a loose model breaks, in the order of the parts. Null for a part that cannot break.</summary>
    [JsonIgnore]
    public IReadOnlyList<PartBreak?> Breaks { get; init; } = [];

    /// <summary>What a part can be made of.</summary>
    [JsonIgnore]
    public IReadOnlyDictionary<string, PartMaterial> PhysicalMaterials { get; init; } = new Dictionary<string, PartMaterial>();

    /// <summary>The partition with the level of detail group of the mesh.</summary>
    [JsonIgnore]
    public string? LodGroup { get; init; }

    /// <summary>The picture in a sight, see <see cref="WeaponModelUse.Reticle"/>.</summary>
    [JsonIgnore]
    public bool IsReticle { get; init; }

    /// <summary>A factor on the color of every material.</summary>
    [JsonIgnore]
    public float Brightness { get; init; } = 1;

    /// <summary>The axis of the textures that runs with a track, see <see cref="PrivateSurface"/>.</summary>
    [JsonIgnore]
    public TextureAxis? RunningAxis { get; init; }

    /// <summary>
    /// The game's bundles that each have what the asset refers to, when the level's own does not. The bundle of a game mode
    /// loads into a compartment of its own, and only what loads into the same one finds its partitions.
    /// </summary>
    [JsonIgnore]
    public IReadOnlyList<string> Beside { get; init; } = [];

    /// <summary>An asset with support connections is a connected breakable model.</summary>
    [JsonIgnore]
    public bool Breakable => Connections.Count > 0;

    /// <summary>
    /// If the collision that does not follow bones is made of more than one material. A part of the physics has one material,
    /// and a bullet leaves a hole only when the mesh has a part with the same number. So all three get the parts of the asset.
    /// </summary>
    [JsonIgnore]
    public bool HasMixedCollision => !Breakable &&
        Parts.Zip(MadeOf).Where(p_P => Colliders.Any(p_C => p_C.Bone == null && p_C.Part == p_P.First.Id)).DistinctBy(p_P => p_P.Second).Count() > 1;

    /// <summary>If each part of the asset is a part of its physics and of its mesh. Otherwise all of them are one part.</summary>
    [JsonIgnore]
    public bool HasPhysicsParts => HasMixedCollision || Loose != null && Parts.Length > 1;

    static readonly JsonSerializerOptions s_NumberOptions = new(JsonSerializerOptions.Web)
    {
        Converters = { new NumberArrayJsonConverter<float>(), new NumberArrayJsonConverter<int>() }
    };

    static readonly string[] s_PartFields = ["id", "name", "fixed", "madeOf", "health", "broken", "effect", "positions", "normals", "uv", "indices", "slots", "joints", "weights"];
    static readonly string[] s_LooseFields = ["mass"];
    static readonly string[] s_MaterialFields = ["id", "name", "color", "texture", "expression", "material", "textureError", "lastTexture", "heat"];
    static readonly string[] s_ExpressionFields = ["nodes", "links", "output"];
    static readonly string[] s_ExpressionNodeFields = ["id", "op", "value", "texture", "code", "components"];
    static readonly string[] s_ExpressionLinkFields = ["id", "from", "output", "to", "input"];

    // Edges only draw convex proxies in MapEditor.
    static readonly string[] s_ColliderFields =
        ["part", "min", "max", "kind", "vertices", "planes", "indices", "edges", "bone", "localMin", "localMax", "ragdoll", "boneCollision"];
    static readonly string[] s_RagdollFields = ["mass", "type", "twist", "cone", "plane"];
    static readonly string[] s_BoneFields = ["name", "parent", "bind"];
    static readonly string[] s_ClipFields = ["id", "name", "frames", "rate", "samples"];
    static readonly string[] s_GraphFields = ["initial", "states", "transitions"];
    static readonly string[] s_StateFields = ["id", "name", "clip"];
    static readonly string[] s_TransitionFields = ["from", "to", "input", "op", "value", "blend"];
    [JsonIgnore]
    public string MeshName => Name + "_Mesh";

    public AssetTarget RequireTarget() =>
        Target ?? throw new BuildException(BuildError.InvalidInput, "The asset document has no target.", Field: "target");

    /// <summary>The unsupported fields under a path prefix, all of them for an empty prefix.</summary>
    public IEnumerable<string> UnsupportedUnder(string p_Prefix) => Unsupported.Where(p_Path => p_Path.StartsWith(p_Prefix));

    public void RejectUnsupported(string p_Prefix, string p_Step)
    {
        var s_Fields = UnsupportedUnder(p_Prefix).ToArray();
        if (s_Fields.Length > 0)
            throw new BuildException(BuildError.Unsupported, $"{p_Step} cannot write {string.Join(", ", s_Fields)} yet.", Field: s_Fields[0]);
    }

    /// <summary>Reads a request file. Its asset path is made absolute.</summary>
    public static AssetRequest ReadRequest(string p_Path)
    {
        AssetRequest? s_Request;
        try
        {
            s_Request = JsonSerializer.Deserialize<AssetRequest>(File.ReadAllText(p_Path), CommandJson.Options);
        }
        catch (JsonException s_Error)
        {
            throw new BuildException(BuildError.InvalidInput, s_Error.Message, Field: s_Error.Path);
        }

        if (string.IsNullOrEmpty(s_Request?.Asset))
            throw new BuildException(BuildError.InvalidInput, "The request names no asset document.", Field: "asset");

        return s_Request with { Asset = Path.GetFullPath(Path.Combine(Path.GetDirectoryName(Path.GetFullPath(p_Path))!, s_Request.Asset)) };
    }

    /// <summary>The checked Blender document of a request, as it is saved.</summary>
    public static JsonObject ReadDocument(AssetRequest p_Request)
    {
        var s_Root = JsonNode.Parse(File.ReadAllText(p_Request.Asset!)) as JsonObject
            ?? throw new BuildException(BuildError.InvalidInput, "The asset document is not a JSON object.");

        Validate(s_Root);
        return s_Root;
    }

    /// <summary>The effective document of a request. The document's own editor member is Blender's, see <see cref="AssetEditor.MergeBlender"/>.</summary>
    public static AssetDocument Load(AssetRequest p_Request)
    {
        var s_Root = ReadDocument(p_Request);
        if (p_Request.Editor != null)
            AssetEditor.Apply(s_Root, p_Request);
        if (p_Request.Target != null)
            s_Root["target"] = p_Request.Target.DeepClone();

        return Load(s_Root) with
        {
            LodGroup = p_Request.LodGroup,
            PhysicalMaterials = p_Request.PhysicalMaterials ?? []
        };
    }

    public static AssetDocument Load(string p_Path) => Load(ReadRequest(p_Path));

    static AssetDocument Load(JsonObject s_Root)
    {
        var s_Unsupported = new List<string>();
        void CollectFields(string p_Path, JsonObject p_Object, string[] p_Known)
        {
            foreach (var (s_Key, s_Value) in p_Object)
            {
                if (!p_Known.Contains(s_Key) && s_Value != null)
                    s_Unsupported.Add($"{p_Path}/{s_Key}");
            }
        }

        void CollectExtra(string p_Section, JsonNode? p_Items, string[] p_Known)
        {
            var s_Items = p_Items as JsonArray ?? [];
            for (var i = 0; i < s_Items.Count; i++)
            {
                // Colliders, bones and transitions have no id, so they are named by their index.
                if (s_Items[i] is JsonObject s_Object)
                    CollectFields($"{p_Section}/{(s_Object["id"] as JsonValue)?.ToString() ?? i.ToString()}", s_Object, p_Known);
            }
        }

        CollectExtra("parts", s_Root["parts"], s_PartFields);
        CollectExtra("materials", s_Root["materials"], s_MaterialFields);
        var s_Materials = s_Root["materials"] as JsonArray ?? [];
        for (var i = 0; i < s_Materials.Count; i++)
        {
            if (s_Materials[i]?["expression"] is not JsonObject s_Expression)
                continue;

            var s_Path = $"materials/{(s_Materials[i]!["id"] as JsonValue)?.ToString() ?? i.ToString()}/expression";
            CollectFields(s_Path, s_Expression, s_ExpressionFields);
            CollectExtra($"{s_Path}/nodes", s_Expression["nodes"], s_ExpressionNodeFields);
            CollectExtra($"{s_Path}/links", s_Expression["links"], s_ExpressionLinkFields);
        }

        CollectExtra("colliders", s_Root["colliders"], s_ColliderFields);
        var s_Colliders = s_Root["colliders"] as JsonArray ?? [];
        for (var i = 0; i < s_Colliders.Count; i++)
        {
            if (s_Colliders[i]?["ragdoll"] is JsonObject s_Ragdoll)
                CollectFields($"colliders/{i}/ragdoll", s_Ragdoll, s_RagdollFields);
        }

        CollectExtra("bones", s_Root["bones"], s_BoneFields);
        CollectExtra("clips", s_Root["clips"], s_ClipFields);
        if (s_Root["animation"] is JsonObject s_Graph)
        {
            CollectFields("animation", s_Graph, s_GraphFields);
            CollectExtra("animation/states", s_Graph["states"], s_StateFields);
            CollectExtra("animation/transitions", s_Graph["transitions"], s_TransitionFields);
        }

        if (s_Root["loose"] is JsonObject s_Loose)
            CollectFields("loose", s_Loose, s_LooseFields);

        AssetDocument? s_Document;
        List<PartBreak?> s_Breaks;
        try
        {
            s_Document = s_Root.Deserialize<AssetDocument>(JsonSerializerOptions.Web);
            s_Breaks = ((JsonArray)s_Root["parts"]!).Select(p_Part => p_Part!["health"] == null ? null : p_Part.Deserialize<PartBreak>(JsonSerializerOptions.Web)).ToList();
        }
        catch (JsonException s_Error)
        {
            throw new BuildException(BuildError.InvalidInput, s_Error.Message, Field: s_Error.Path);
        }

        if (s_Document == null || string.IsNullOrWhiteSpace(s_Document.Id) || string.IsNullOrWhiteSpace(s_Document.Name) ||
            s_Document.Name.Split('/').Any(p_Part => p_Part is "" or "." or "..") || s_Document.Name.Contains('\\'))
            throw new BuildException(BuildError.InvalidInput, "Use an asset id and a relative game path with forward slashes.", Field: "name");

        if (s_Document.Materials == null)
            throw new BuildException(BuildError.InvalidInput, "The asset document needs materials.", Field: "materials");

        var s_Duplicate = s_Document.Parts.GroupBy(p_P => p_P.Id).FirstOrDefault(p_G => p_G.Count() > 1)?.Key;
        if (s_Duplicate != null)
            throw new BuildException(BuildError.InvalidInput, $"Two parts have the id {s_Duplicate}.", Field: "parts");

        s_Duplicate = s_Document.Materials.GroupBy(p_M => p_M.Id).FirstOrDefault(p_G => p_G.Count() > 1)?.Key;
        if (s_Duplicate != null)
            throw new BuildException(BuildError.InvalidInput, $"Two materials have the id {s_Duplicate}.", Slot: s_Duplicate, Field: "materials");

        return s_Document with
        {
            Colliders = s_Document.Colliders ?? [],
            Bones = s_Document.Bones ?? [],
            Clips = s_Document.Clips ?? [],
            Unsupported = s_Unsupported,
            Connections = LoadConnections(s_Root["connections"]),
            Fixed = LoadFixed((JsonArray)s_Root["parts"]!),
            MadeOf = ((JsonArray)s_Root["parts"]!).Select(p_Part => p_Part?["madeOf"]?.ToString()).ToList(),
            Breaks = s_Breaks
        };
    }

    /// <summary>A named asset with at least one part and material, whose parts have whole triangles on their own positions and slots.</summary>
    static void Validate(JsonObject p_Root)
    {
        static bool Blank(JsonNode? p_Value) => p_Value is not JsonValue s_Value || s_Value.GetValueKind() != JsonValueKind.String ||
                                                string.IsNullOrWhiteSpace(s_Value.GetValue<string>());
        static bool AreIndices(int[] p_Values, int p_Count) => p_Values.All(p_Index => p_Index >= 0 && p_Index < p_Count);

        if (Blank(p_Root["id"]) || Blank(p_Root["name"]) || p_Root["parts"] is not JsonArray { Count: > 0 } s_Parts ||
            p_Root["materials"] is not JsonArray { Count: > 0 } s_Materials)
            throw new BuildException(BuildError.InvalidInput, "Export a named asset with at least one render part and material.");

        if (s_Materials.Any(p_M => p_M?["id"] is not JsonValue s_Id || s_Id.GetValueKind() != JsonValueKind.String))
            throw new BuildException(BuildError.InvalidInput, "Give every material an id.");

        foreach (var s_Part in s_Parts)
        {
            var s_Id = (s_Part?["id"] as JsonValue)?.GetValueKind() == JsonValueKind.String ? s_Part!["id"]!.GetValue<string>() : "";
            if (s_Id == "")
                throw new BuildException(BuildError.InvalidInput, "Give every part an id.");

            var s_Name = Blank(s_Part!["name"]) ? s_Id : s_Part["name"]!.GetValue<string>();

            if (Numbers<float>(s_Part["positions"]) is not { Length: > 0 } s_Positions || s_Positions.Length % 3 != 0 || !s_Positions.All(float.IsFinite))
                throw new BuildException(BuildError.InvalidInput, "Invalid positions on " + s_Name);

            if (Numbers<int>(s_Part["indices"]) is not { Length: > 0 } s_Indices || s_Indices.Length % 3 != 0 || !AreIndices(s_Indices, s_Positions.Length / 3))
                throw new BuildException(BuildError.InvalidInput, "Invalid triangles on " + s_Name);

            if (Numbers<int>(s_Part["slots"]) is not { } s_Slots || s_Slots.Length != s_Indices.Length / 3 || !AreIndices(s_Slots, s_Materials.Count))
                throw new BuildException(BuildError.InvalidInput, "Check material slots on " + s_Name);
        }
    }

    /// <summary>The numbers of a part, as <see cref="NumberArrayJsonConverter{T}"/> reads them. Null when they are not valid.</summary>
    public static T[]? Numbers<T>(JsonNode? p_Value) where T : unmanaged
    {
        try
        {
            return p_Value?.Deserialize<T[]>(s_NumberOptions);
        }
        catch (JsonException)
        {
            return null;
        }
    }

    static List<SupportConnection> LoadConnections(JsonNode? p_Connections)
    {
        if (p_Connections == null)
            return [];

        if (p_Connections is not JsonArray s_Items)
            throw new BuildException(BuildError.InvalidInput, "Connections must be a list of part id pairs.", Field: "connections");

        var s_Connections = new List<SupportConnection>();
        for (var i = 0; i < s_Items.Count; i++)
        {
            if (s_Items[i] is not JsonArray { Count: 2 } s_Pair || s_Pair.Any(p_End => p_End?.GetValueKind() != JsonValueKind.String))
                throw new BuildException(BuildError.InvalidInput, $"Support connection {i} must be a pair of part ids.", Field: $"connections/{i}");

            s_Connections.Add(new SupportConnection(s_Pair[0]!.GetValue<string>(), s_Pair[1]!.GetValue<string>()));
        }

        return s_Connections;
    }

    static List<bool> LoadFixed(JsonArray p_Parts) => p_Parts.Select((p_Part, i) => p_Part?["fixed"] switch
    {
        null => false,
        JsonValue s_Value when s_Value.GetValueKind() is JsonValueKind.True or JsonValueKind.False => s_Value.GetValue<bool>(),
        _ => throw new BuildException(BuildError.InvalidInput, $"The fixed flag of part {p_Part["id"]} must be true or false.",
            Field: $"parts/{(p_Part["id"] as JsonValue)?.ToString() ?? i.ToString()}/fixed")
    }).ToList();
}

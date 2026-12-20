using System.Text.Json;
using System.Text.Json.Nodes;
using RimeLib.Json;
using RimeLib.Shader.Authoring;

namespace RimeLib.Toolkit.Authoring;

/// <summary>
/// A request to build or inspect a Blender document. Asset is the document's path, relative to the request file. Editor
/// is MapEditor's editor state of the asset and Library the slot edits shared by material id, see
/// <see cref="AssetEditor"/>. Preview is the revision of a preview build. Target, when given, replaces the document's.
/// Declarations are build_shaders' only: the mesh declarations of the loaded preview.
/// </summary>
public sealed record AssetRequest(string? Asset, JsonObject? Editor = null, JsonObject? Library = null, int? Preview = null,
    JsonObject? Target = null, SubsetDeclaration[]? Declarations = null, bool Import = false);

/// <summary>
/// MapEditor's editor state applied to a Blender document. Rime reads these members of the editor and leaves the rest to
/// MapEditor: colors and graphs (by material id), fixed (by part id), connections (part id pairs) and animation. A
/// graph with an output is the slot's typed expression, and its layout and the nodes the output does not depend on stay
/// in the editor. <see cref="Effective"/> applies the library.
/// </summary>
public static class AssetEditor
{
    /// <summary>
    /// Makes the document effective. With an editor, the connections are the editor's only. A preview is named after
    /// its revision, so that each revision has its own game paths, and every slot without a typed expression gets its
    /// color as one, so that every slot has a private surface that a shader update can replace.
    /// </summary>
    public static void Apply(JsonObject p_Document, AssetRequest p_Request)
    {
        var s_Editor = Effective(p_Document, p_Request.Editor!, p_Request.Library);
        var s_Graphs = s_Editor["graphs"] as JsonObject;
        var s_Colors = s_Editor["colors"] as JsonObject;
        if (p_Request.Preview is { } s_Revision)
        {
            p_Document["id"] = "preview/" + Text(p_Document["id"]);
            p_Document["name"] = $"preview/{s_Revision}/{Text(p_Document["name"])}";
        }

        foreach (var s_Material in Objects(p_Document["materials"]))
        {
            var s_Id = Text(s_Material["id"])!;
            s_Material["color"] = (s_Colors?[s_Id] ?? s_Material["color"])?.DeepClone();
            if (s_Graphs?[s_Id] is JsonObject s_Typed && s_Typed["output"] != null)
                s_Material["expression"] = Expression(s_Material, s_Typed);
            else if (p_Request.Preview != null)
                s_Material["expression"] = JsonSerializer.SerializeToNode(
                    MaterialExpression.SlotColor(Color(s_Material), s_Material["texture"] != null), CommandJson.Options);
        }

        var s_Parts = PartIds(p_Document);
        var s_Fixed = s_Editor["fixed"] as JsonObject;
        foreach (var s_Part in Objects(p_Document["parts"]))
        {
            if (s_Fixed?[Text(s_Part["id"])!] is JsonValue s_Value && s_Value.GetValueKind() is JsonValueKind.True or JsonValueKind.False)
                s_Part["fixed"] = s_Value.GetValue<bool>();
        }

        var s_Edges = Edges(s_Editor["connections"]).Where(p_E => s_Parts.Contains(p_E.A) && s_Parts.Contains(p_E.B)).ToList();
        s_Edges.Sort((p_X, p_Y) => p_X.A != p_Y.A ? string.CompareOrdinal(p_X.A, p_Y.A) : string.CompareOrdinal(p_X.B, p_Y.B));
        p_Document.Remove("connections");
        if (s_Edges.Count > 0)
            p_Document["connections"] = EdgeList(s_Edges);

        if (s_Editor["animation"] is JsonObject s_Animation && s_Animation["states"] is JsonArray { Count: > 0 })
        {
            var s_Graph = (JsonObject)s_Animation.DeepClone();
            foreach (var s_State in Objects(s_Graph["states"]))
            {
                s_State.Remove("x");
                s_State.Remove("y");
            }

            p_Document["animation"] = s_Graph;
        }
    }

    /// <summary>
    /// The saved editor with the support edits a Blender document carries in its own editor member: the fixed flags it
    /// changed, and the connections added or removed since its last send or sync (sentConnections). Without a saved list
    /// or a sent list, Blender's connections replace the saved ones. Entries for parts the document no longer has are
    /// dropped. Every other member of the saved editor is kept as it is.
    /// </summary>
    public static JsonObject MergeBlender(JsonObject p_Document, JsonObject p_Saved)
    {
        var s_Editor = (JsonObject)p_Saved.DeepClone();
        var s_Changes = p_Document["editor"] as JsonObject ?? [];
        var s_Parts = PartIds(p_Document);

        if (s_Editor["fixed"] is not JsonObject s_Fixed)
            s_Editor["fixed"] = s_Fixed = [];
        foreach (var (s_Part, s_Value) in s_Changes["fixed"] as JsonObject ?? [])
            s_Fixed[s_Part] = s_Value?.DeepClone();
        foreach (var s_Part in s_Fixed.Select(p_P => p_P.Key).Where(p_P => !s_Parts.Contains(p_P)).ToList())
            s_Fixed.Remove(s_Part);

        var s_Links = Edges(s_Editor["connections"]);
        if (s_Changes["connections"] != null)
        {
            var s_Incoming = Edges(s_Changes["connections"]);
            if (s_Changes["sentConnections"] != null && s_Editor["connections"] != null)
            {
                var s_Sent = Edges(s_Changes["sentConnections"]);
                s_Links.RemoveAll(p_E => s_Sent.Contains(p_E) && !s_Incoming.Contains(p_E));
                s_Links.AddRange(s_Incoming.Where(p_E => !s_Sent.Contains(p_E) && !s_Links.Contains(p_E)).ToList());
            }
            else
            {
                s_Links = s_Incoming;
            }
        }

        s_Editor["connections"] = EdgeList(s_Links.Where(p_E => s_Parts.Contains(p_E.A) && s_Parts.Contains(p_E.B)));
        return s_Editor;
    }

    /// <summary>
    /// What MapEditor shows of a Blender document: identity, the extremes of each axis over all positions, the original
    /// materials, colliders, parts and clips.
    /// </summary>
    public static JsonObject Summary(JsonObject p_Document)
    {
        var s_Min = new JsonNode?[3];
        var s_Max = new JsonNode?[3];
        foreach (var s_Part in Objects(p_Document["parts"]))
        {
            var s_Positions = (JsonArray)s_Part["positions"]!;
            for (var i = 0; i < s_Positions.Count; i++)
            {
                var s_Value = s_Positions[i]!.GetValue<double>();
                if (s_Min[i % 3] == null || s_Value < s_Min[i % 3]!.GetValue<double>())
                    s_Min[i % 3] = s_Positions[i];
                if (s_Max[i % 3] == null || s_Value > s_Max[i % 3]!.GetValue<double>())
                    s_Max[i % 3] = s_Positions[i];
            }
        }

        JsonArray Axes(JsonNode?[] p_Values) => new(p_Values.Select(p_V => p_V!.DeepClone()).ToArray());
        JsonArray PickAll(JsonNode? p_Items, params string[] p_Fields) => new(Objects(p_Items).Select(p_O => (JsonNode)Pick(p_O, p_Fields)).ToArray());

        var s_Materials = new JsonArray();
        foreach (var s_Material in Objects(p_Document["materials"]))
        {
            var s_Picked = new JsonObject();
            foreach (var s_Field in new[] { "id", "name", "color", "texture" })
                s_Picked[s_Field] = s_Material[s_Field]?.DeepClone();
            s_Materials.Add(s_Picked);
        }

        return new JsonObject
        {
            ["id"] = p_Document["id"]!.DeepClone(),
            ["name"] = p_Document["name"]!.DeepClone(),
            ["bounds"] = new JsonArray(Axes(s_Min), Axes(s_Max)),
            ["materials"] = s_Materials,
            ["colliders"] = PickAll(p_Document["colliders"], "part", "min", "max", "kind", "bone", "localMin", "localMax", "vertices", "edges"),
            ["parts"] = PickAll(p_Document["parts"], "id", "name", "fixed"),
            ["clips"] = PickAll(p_Document["clips"], "id", "name", "frames", "rate")
        };
    }

    /// <summary>
    /// The editor with the library, the slot edits shared with every use by material id, applied to the document's
    /// slots. A slot whose scope is unset, empty or "material" and whose material id is in the library takes the
    /// entry: an object gives its graph and color and the scope "material", and null leaves the slot unedited. Every
    /// other member of the editor is kept as it is.
    /// </summary>
    public static JsonObject Effective(JsonObject p_Document, JsonObject p_Editor, JsonObject? p_Library)
    {
        var s_Editor = (JsonObject)p_Editor.DeepClone();
        if (p_Library == null)
            return s_Editor;

        foreach (var s_Material in Objects(p_Document["materials"]))
        {
            var s_Id = Text(s_Material["id"])!;
            var s_Scopes = s_Editor["scopes"] as JsonObject;
            if (Text(s_Scopes?[s_Id]) is not (null or "" or "material") || !p_Library.TryGetPropertyValue(s_Id, out var s_Entry))
                continue;

            (s_Editor["graphs"] as JsonObject)?.Remove(s_Id);
            (s_Editor["colors"] as JsonObject)?.Remove(s_Id);
            s_Scopes?.Remove(s_Id);
            if (s_Entry is not JsonObject s_Shared)
                continue;

            Member(s_Editor, "scopes")[s_Id] = "material";
            if (s_Shared["graphs"] is { } s_Graph)
                Member(s_Editor, "graphs")[s_Id] = s_Graph.DeepClone();
            if (s_Shared["colors"] is { } s_Color)
                Member(s_Editor, "colors")[s_Id] = s_Color.DeepClone();
        }

        return s_Editor;
    }

    static JsonObject Member(JsonObject p_Object, string p_Name)
    {
        if (p_Object[p_Name] is not JsonObject s_Member)
            p_Object[p_Name] = s_Member = [];
        return s_Member;
    }

    /// <summary>
    /// A typed graph as the slot's expression: the nodes and links its output depends on, as saved, so that anything
    /// unsupported in them is still reported. Nodes the output does not depend on are not read.
    /// </summary>
    static JsonObject Expression(JsonObject p_Material, JsonObject p_Graph)
    {
        var s_Slot = Text(p_Material["id"])!;
        var s_Field = $"materials/{s_Slot}/expression";
        var s_Output = Text(p_Graph["output"]) ?? throw new BuildException(BuildError.InvalidInput,
            $"Give the material graph of {Text(p_Material["name"]) ?? s_Slot} the id of its Surface node as output.", Slot: s_Slot,
            Field: $"{s_Field}/output");

        var s_Links = p_Graph["links"] as JsonArray ?? [];
        var s_Typed = Typed<ExpressionLink[]>(s_Links, s_Slot, $"{s_Field}/links");
        var s_Missing = Array.FindIndex(s_Typed, p_L => p_L == null);
        if (s_Missing >= 0)
            throw new BuildException(BuildError.InvalidInput, "Every link of a material graph must be an object.", Slot: s_Slot,
                Field: $"{s_Field}/links[{s_Missing}]");

        var s_Reached = MaterialExpression.Reached(s_Typed, s_Output);

        var s_Nodes = Objects(p_Graph["nodes"]).Where(p_N => Text(p_N["id"]) is { } s_Id && s_Reached.Contains(s_Id)).ToList();
        foreach (var s_Node in s_Nodes)
            Typed<ExpressionNode>(s_Node, s_Slot, $"{s_Field}/nodes/{Text(s_Node["id"])}");

        return new JsonObject
        {
            ["nodes"] = new JsonArray(s_Nodes.Select(p_N => p_N.DeepClone()).ToArray()),
            ["links"] = new JsonArray(s_Links.Where((_, i) => s_Reached.Contains(s_Typed[i].To)).Select(p_L => p_L?.DeepClone()).ToArray()),
            ["output"] = s_Output
        };
    }

    static T Typed<T>(JsonNode p_Value, string p_Slot, string p_Field)
    {
        try
        {
            return p_Value.Deserialize<T>(CommandJson.Options)!;
        }
        catch (JsonException s_Error)
        {
            throw new BuildException(BuildError.InvalidInput, s_Error.Message, Slot: p_Slot, Field: p_Field + s_Error.Path?.TrimStart('$'));
        }
    }

    /// <summary>The slot's color with four values, for its default expression.</summary>
    static float[] Color(JsonObject p_Material)
    {
        float[]? s_Color = null;
        try
        {
            s_Color = p_Material["color"]?.Deserialize<float[]>(CommandJson.Options);
        }
        catch (JsonException)
        {
        }

        if (s_Color is not { Length: 3 or 4 })
            throw new BuildException(BuildError.InvalidInput, $"Material {Text(p_Material["name"])} needs a color with 3 or 4 values.",
                Slot: Text(p_Material["id"]), Field: "color");

        return s_Color.Length == 4 ? s_Color : [..s_Color, 1];
    }

    readonly record struct Edge(string A, string B);

    /// <summary>Undirected part pairs, each ordered by ordinal id, without repeats and in their first order.</summary>
    static List<Edge> Edges(JsonNode? p_List)
    {
        var s_Edges = new List<Edge>();
        if (p_List == null)
            return s_Edges;

        if (p_List is not JsonArray s_Pairs)
            throw new BuildException(BuildError.InvalidInput, "Connections must be a list of part pairs.", Field: "editor/connections");

        foreach (var s_Pair in s_Pairs)
        {
            if (s_Pair is not JsonArray { Count: >= 2 } s_Ends || Text(s_Ends[0]) is not { } a || Text(s_Ends[1]) is not { } b)
                throw new BuildException(BuildError.InvalidInput, "Connections must be a list of part pairs.", Field: "editor/connections");

            var s_Edge = string.CompareOrdinal(a, b) < 0 ? new Edge(a, b) : new Edge(b, a);
            if (!s_Edges.Contains(s_Edge))
                s_Edges.Add(s_Edge);
        }

        return s_Edges;
    }

    static JsonArray EdgeList(IEnumerable<Edge> p_Edges) => new(p_Edges.Select(p_E => (JsonNode)new JsonArray(p_E.A, p_E.B)).ToArray());

    static HashSet<string> PartIds(JsonObject p_Document) => Objects(p_Document["parts"]).Select(p_P => Text(p_P["id"])!).ToHashSet();

    static IEnumerable<JsonObject> Objects(JsonNode? p_Items) => (p_Items as JsonArray ?? []).OfType<JsonObject>();

    static JsonObject Pick(JsonObject p_Object, string[] p_Fields)
    {
        var s_Picked = new JsonObject();
        foreach (var s_Field in p_Fields)
        {
            if (p_Object[s_Field] is { } s_Value)
                s_Picked[s_Field] = s_Value.DeepClone();
        }

        return s_Picked;
    }

    /// <summary>The string, or null for anything else.</summary>
    static string? Text(JsonNode? p_Value) =>
        p_Value is JsonValue s_Value && s_Value.GetValueKind() == JsonValueKind.String ? s_Value.GetValue<string>() : null;
}

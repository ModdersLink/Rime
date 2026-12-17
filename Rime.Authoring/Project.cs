using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace Rime.Authoring;

// The server serializes requests and sets the working directory to this instance's project.
internal static class Project
{
    static readonly JsonSerializerOptions s_Json = JsonSerializerOptions.Web;

    static JsonObject Read(string p_File) =>
        File.Exists(p_File) ? JsonNode.Parse(File.ReadAllBytes(p_File))!.AsObject() : new JsonObject();

    static void Save(string p_File, object p_Value)
    {
        using (var s_Stream = File.Create(p_File + ".tmp"))
            JsonSerializer.Serialize(s_Stream, p_Value, s_Json);
        File.Move(p_File + ".tmp", p_File, true);
    }

    static int Reply(int p_Code, string p_Message, long? p_Revision = null)
    {
        Save("result.json", new { Message = p_Message, Revision = p_Revision });
        return p_Code;
    }

    internal static int Run(string p_Action)
    {
        try
        {
            var s_Request = Read("request.json");
            var s_Current = Read("current.json");
            var s_Revision = (long?)s_Current["revision"] ?? 0;
            var s_Import = p_Action == "asset" || (p_Action == "build" && s_Request.ContainsKey("parts"));
            var s_Build = p_Action is "build" or "package";
            if (!s_Import && (s_Current.Count == 0 || (string?)s_Request["id"] != (string?)s_Current["id"] ||
                (long?)s_Request["revision"] != s_Revision))
                return Reply(3, "The preview changed. Reload before editing.");

            var s_Document = s_Import ? s_Request : s_Current;
            var s_Asset = s_Document.Deserialize<Asset>(s_Json)!;
            Validate(s_Asset);
            if (s_Import || p_Action == "edit")
            {
                var s_Previous = s_Current["editor"]?.AsObject() ?? new JsonObject();
                var s_Editor = s_Import
                    ? Merge(s_Asset, s_Request["editor"]?.AsObject() ?? new JsonObject())
                    : s_Request["editor"]!.AsObject().DeepClone().AsObject();
                Share(s_Asset.Materials, s_Editor, s_Previous, !s_Import);
                s_Document["editor"] = s_Editor;
                s_Document["revision"] = ++s_Revision;
                s_Asset = s_Asset with { Editor = s_Editor.Deserialize<Editor>(s_Json), Revision = s_Revision };
                var s_Metadata = Metadata(s_Document, s_Asset);
                var s_Preview = Preview(s_Asset, s_Metadata);
                Save(EditorPath(s_Asset.Id), s_Editor);
                Save("current.json", s_Document);
                Save("metadata.json", s_Metadata);
                Save("preview.json", s_Preview);
                Save("revision", s_Revision);
            }

            if (!s_Build)
                return Reply(0, "Saved preview", s_Revision);

            var s_Output = Directory.CreateDirectory($"build-{Guid.NewGuid():N}").FullName;
            Save(Path.Combine(s_Output, "asset.json"), s_Document);
            var s_Mod = Path.Combine(s_Output, "mod");
            Compile(s_Asset, s_Mod);
            return Reply(0, $"Built revision {s_Revision} in {s_Mod}", s_Revision);
        }
        catch (Exception s_Error)
        {
            return Reply(2, s_Error.GetBaseException().Message);
        }
    }

    static void Validate(Asset p_Asset)
    {
        if (string.IsNullOrWhiteSpace(p_Asset.Id) || string.IsNullOrWhiteSpace(p_Asset.Name) ||
            p_Asset.Parts is not { Length: > 0 } || p_Asset.Materials is not { Length: > 0 })
            throw new InvalidDataException("Export a named asset with at least one render part and material.");

        foreach (var s_Part in p_Asset.Parts)
        {
            var s_Positions = s_Part.Positions;
            if (s_Positions.Length == 0 || s_Positions.Length % 3 != 0 || !s_Positions.All(float.IsFinite))
                throw new InvalidDataException("Invalid positions on " + s_Part.Id);
            if (s_Part.Indices.Length == 0 || s_Part.Indices.Length % 3 != 0 ||
                s_Part.Indices.Any(i => i < 0 || i >= s_Positions.Length / 3))
                throw new InvalidDataException("Invalid triangles on " + s_Part.Id);
            if (s_Part.Slots.Length != s_Part.Indices.Length / 3 ||
                s_Part.Slots.Any(i => i < 0 || i >= p_Asset.Materials.Length))
                throw new InvalidDataException("Check material slots on " + s_Part.Id);
        }
    }

    static HashSet<(string, string)> Edges(JsonNode? p_List)
    {
        var s_Edges = new HashSet<(string, string)>();
        foreach (var s_Pair in p_List?.AsArray() ?? new JsonArray())
        {
            var a = (string)s_Pair![0]!;
            var b = (string)s_Pair[1]!;
            s_Edges.Add(string.CompareOrdinal(a, b) < 0 ? (a, b) : (b, a));
        }
        return s_Edges;
    }

    static string EditorPath(string p_Id) =>
        Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(p_Id))) + ".json";

    static JsonObject Merge(Asset p_Asset, JsonObject p_Changes)
    {
        var s_Editor = Read(EditorPath(p_Asset.Id));
        var s_Parts = p_Asset.Parts.Select(p => p.Id).ToHashSet();
        var s_Fixed = s_Editor["fixed"]?.AsObject() ?? new JsonObject();
        foreach (var (s_Id, s_Value) in p_Changes["fixed"]?.AsObject() ?? new JsonObject())
            s_Fixed[s_Id] = s_Value?.DeepClone();
        foreach (var s_Id in s_Fixed.Select(x => x.Key).Except(s_Parts).ToArray())
            s_Fixed.Remove(s_Id);
        s_Editor["fixed"] = s_Fixed;

        // Apply only links changed in Blender since its last send or sync.
        var s_Links = Edges(s_Editor["connections"]);
        if (p_Changes["connections"] != null)
        {
            var s_Incoming = Edges(p_Changes["connections"]);
            if (p_Changes["sentConnections"] != null && s_Editor["connections"] != null)
            {
                var s_Sent = Edges(p_Changes["sentConnections"]);
                s_Links.ExceptWith(s_Sent.Except(s_Incoming));
                s_Links.UnionWith(s_Incoming.Except(s_Sent));
            }
            else
                s_Links = s_Incoming;
        }
        s_Editor["connections"] = JsonSerializer.SerializeToNode(s_Links
            .Where(e => s_Parts.Contains(e.Item1) && s_Parts.Contains(e.Item2))
            .Select(e => new[] { e.Item1, e.Item2 }));
        return s_Editor;
    }

    static void Share(Material[] p_Materials, JsonObject p_Editor, JsonObject p_Previous, bool p_Editing)
    {
        var s_Library = Read("materials.json");
        string[] s_Fields = ["graphs", "sources", "colors"];
        foreach (var s_Material in p_Materials)
        {
            var s_Id = s_Material.Id;
            var s_Scope = (string?)p_Editor["scopes"]?[s_Id];
            if (p_Editing)
            {
                if (s_Scope == "material")
                {
                    var s_Shared = new JsonObject();
                    foreach (var s_Field in s_Fields)
                        if (p_Editor[s_Field]?[s_Id] is { } s_Value)
                            s_Shared[s_Field] = s_Value.DeepClone();
                    s_Library[s_Id] = s_Shared;
                }
                else if (s_Scope == null && (string?)p_Previous["scopes"]?[s_Id] == "material")
                    s_Library[s_Id] = null;
            }
            else if ((s_Scope is null or "material") && s_Library.TryGetPropertyValue(s_Id, out var s_Entry))
            {
                foreach (var s_Field in s_Fields.Append("scopes"))
                    p_Editor[s_Field]?.AsObject().Remove(s_Id);
                if (s_Entry == null)
                    continue;
                (p_Editor["scopes"] ??= new JsonObject())[s_Id] = "material";
                foreach (var (s_Field, s_Value) in s_Entry.AsObject())
                    (p_Editor[s_Field] ??= new JsonObject())[s_Id] = s_Value?.DeepClone();
            }
        }
        if (p_Editing)
            Save("materials.json", s_Library);
    }

    static JsonObject Pick(JsonNode? p_Node, params string[] p_Fields)
    {
        var s_Result = new JsonObject();
        foreach (var s_Field in p_Fields)
            if (p_Node?[s_Field] is { } s_Value)
                s_Result[s_Field] = s_Value.DeepClone();
        return s_Result;
    }

    static object Metadata(JsonObject p_Document, Asset p_Asset)
    {
        var s_Min = new[] { float.MaxValue, float.MaxValue, float.MaxValue };
        var s_Max = new[] { float.MinValue, float.MinValue, float.MinValue };
        var s_Colliders = p_Document["colliders"]!.AsArray()
            .Select(c => Pick(c, "part", "min", "max", "kind", "bone", "localMin", "localMax", "vertices", "edges")).ToList();
        foreach (var s_Part in p_Asset.Parts)
        {
            var s_Xyz = s_Part.Positions;
            for (var i = 0; i < s_Xyz.Length; ++i)
            {
                s_Min[i % 3] = Math.Min(s_Min[i % 3], s_Xyz[i]);
                s_Max[i % 3] = Math.Max(s_Max[i % 3], s_Xyz[i]);
            }
            if (p_Asset.Bones is { Length: > 0 } || p_Asset.Parts.Length < 2 ||
                p_Asset.Editor?.Connections is not { Length: > 0 } || p_Asset.Colliders.Any(c => c.Part == s_Part.Id))
                continue;
            var s_Axes = Enumerable.Range(0, 3).Select(a => s_Part.Indices.Select(i => s_Xyz[i * 3 + a])).ToArray();
            s_Colliders.Add(new JsonObject
            {
                ["kind"] = "box", ["part"] = s_Part.Id,
                ["min"] = JsonSerializer.SerializeToNode(s_Axes.Select(a => a.Min())),
                ["max"] = JsonSerializer.SerializeToNode(s_Axes.Select(a => a.Max()))
            });
        }
        return new
        {
            p_Asset.Id, p_Asset.Name, p_Asset.Revision, Bounds = new[] { s_Min, s_Max },
            Editor = p_Document["editor"], p_Asset.Materials, Colliders = s_Colliders,
            Parts = p_Document["parts"]!.AsArray().Select(p => Pick(p, "id", "name", "fixed")),
            Clips = p_Document["clips"]?.AsArray().Select(c => Pick(c, "id", "name", "frames", "rate")) ?? []
        };
    }

    static void Compile(Asset p_Asset, string p_Mod)
    {
        var s_Game = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, ".."));
        Program.Build(p_Asset, p_Mod, s_Game, Path.Combine(AppContext.BaseDirectory, "shader-compiler.exe"));
    }

    static object Preview(Asset p_Asset, object p_Metadata)
    {
        var s_Metadata = JsonSerializer.Serialize(p_Metadata, s_Json);
        var s_Output = Directory.CreateTempSubdirectory("vu-preview-");
        try
        {
            Compile(p_Asset with { Name = $"preview/{p_Asset.Revision}/{p_Asset.Name}", Id = "preview/" + p_Asset.Id },
                s_Output.FullName);
            var s_Report = Read(Path.Combine(s_Output.FullName, "build.json"));
            var s_Native = Pick(s_Report, "bundle", "partitionGuid", "instanceGuid", "conditions");
            foreach (var s_Extension in new[] { "toc", "sb" })
            {
                var s_File = s_Report["files"]!.AsArray().Select(f => (string)f!).Single(f => f.EndsWith("." + s_Extension));
                s_Native[s_Extension] = Convert.ToBase64String(File.ReadAllBytes(Path.Combine(s_Output.FullName, s_File)));
            }
            return new { Metadata = s_Metadata, Native = s_Native };
        }
        catch (Exception s_Error)
        {
            return new { Metadata = s_Metadata, Error = s_Error.GetBaseException().Message };
        }
        finally
        {
            s_Output.Delete(true);
        }
    }
}

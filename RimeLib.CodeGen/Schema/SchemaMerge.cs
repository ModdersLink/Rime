using System.Text.Json.Nodes;

namespace RimeLib.CodeGen.Schema;

/// <summary>What <see cref="SchemaMerge.Merge"/> did.</summary>
public sealed class MergeResult
{
    public required GameSchema Schema { get; init; }
    public List<string> Added { get; } = [];
    public List<string> Updated { get; } = [];

    /// <summary>Types that had a reflected or executable (runtime) layout and now have EBX's file layout.</summary>
    public List<string> ToFileLayout { get; } = [];

    /// <summary>
    /// Types EBX doesn't have that keep a reflected or executable layout: no partition uses them, so the
    /// files say nothing about them.
    /// </summary>
    public List<string> RuntimeOnly { get; } = [];

    /// <summary>Defaults and overrides dropped because their field is gone or changed type: "Type.Field".</summary>
    public List<string> DroppedDefaults { get; } = [];
}

/// <summary>
/// Merges a schema freshly extracted from EBX into a game's existing schema. Every game's schema carries the
/// <b>file</b> layout, as the partitions describe it (see PLAN_MULTIGAME.md, "File layout vs runtime layout"):
/// EBX's layout replaces whatever layout a type had, from any source. What EBX can't know is carried over:
/// modules, defaults, overrides, <c>Abstract</c>, and the class a reference holds. The merge adds types and
/// never drops one.
/// </summary>
public static class SchemaMerge
{
    public static MergeResult Merge(GameSchema p_Existing, GameSchema p_Extracted)
    {
        if (p_Existing.Game != p_Extracted.Game || p_Existing.Engine != p_Extracted.Engine)
            throw new InvalidOperationException($"Can't merge {p_Extracted.Game} ({p_Extracted.Engine}) into {p_Existing.Game} ({p_Existing.Engine}).");

        var s_Result = new MergeResult { Schema = new GameSchema { Game = p_Existing.Game, Engine = p_Existing.Engine } };
        var s_Extracted = p_Extracted.Types.ToDictionary(p_T => p_T.Name, StringComparer.Ordinal);
        var s_Names = new HashSet<string>(StringComparer.Ordinal);

        foreach (var s_Type in p_Existing.Types)
        {
            s_Names.Add(s_Type.Name);

            if (!s_Extracted.TryGetValue(s_Type.Name, out var s_New))
            {
                if (s_Type.Source != SchemaSource.Ebx)
                    s_Result.RuntimeOnly.Add(s_Type.Name);
                s_Result.Schema.Types.Add(s_Type);
                continue;
            }

            var s_Merged = Update(s_Type, s_New);
            if (SchemaComparer.Compare(Single(p_Existing, s_Type), Single(p_Existing, s_Merged)).Changed.Count > 0)
                (s_Type.Source == SchemaSource.Ebx ? s_Result.Updated : s_Result.ToFileLayout).Add(s_Type.Name);
            s_Result.Schema.Types.Add(s_Merged);
        }

        foreach (var s_Type in p_Extracted.Types.Where(p_T => !s_Names.Contains(p_T.Name)))
        {
            s_Result.Schema.Types.Add(s_Type);
            s_Result.Added.Add(s_Type.Name);
        }

        s_Result.Schema.Types.Sort((p_A, p_B) => string.CompareOrdinal(p_A.Name, p_B.Name));
        DropStaleDefaults(s_Result.Schema, s_Result.DroppedDefaults);
        return s_Result;
    }

    /// <summary>EBX's layout, with what EBX can't know carried over from the existing type.</summary>
    private static TypeSchema Update(TypeSchema p_Old, TypeSchema p_New)
    {
        var s_OldFields = (p_Old.Fields ?? []).ToDictionary(p_F => p_F.Name, StringComparer.Ordinal);
        var s_Fields = p_New.Fields?.Select(p_F =>
        {
            if (!s_OldFields.TryGetValue(p_F.Name, out var s_Old))
                return p_F;

            // A type EBX didn't name (a reference's "DataContainer", an enum array's "?") keeps the one named
            // before, if that named one.
            var s_Type = Unnamed(p_F.Type) && !Unnamed(s_Old.Type) && s_Old.Array == p_F.Array ? s_Old.Type : p_F.Type;
            var s_SameType = s_Type == s_Old.Type && p_F.Array == s_Old.Array;
            return new FieldSchema
            {
                Name = p_F.Name, Type = s_Type, Array = p_F.Array, Offset = p_F.Offset, Order = s_Old.Order,
                Flags = p_F.Flags, Default = s_SameType ? s_Old.Default?.DeepClone() : null,
            };
        }).ToList();

        return new TypeSchema
        {
            Name = p_New.Name,
            Kind = p_New.Kind,
            Module = p_Old.Module is { } s_Module && s_Module != Extraction.EbxSchemaExtractor.FallbackModule ? s_Module : p_New.Module,
            Base = p_New.Base,
            Abstract = p_Old.Abstract,
            Alignment = p_New.Alignment,
            Size = p_New.Size,
            Flags = p_New.Flags,
            Fields = s_Fields,
            Overrides = p_Old.Overrides?.DeepClone().AsObject(),
            Members = p_New.Members,
            Source = SchemaSource.Ebx,
        };
    }

    /// <summary>
    /// Removes what the emitter could no longer write: overrides of a field the bases don't have, struct
    /// default entries naming a field the struct doesn't have, and enum defaults naming a member the enum
    /// doesn't have.
    /// </summary>
    private static void DropStaleDefaults(GameSchema p_Schema, List<string> p_Dropped)
    {
        var s_Types = p_Schema.Types.ToDictionary(p_T => p_T.Name, StringComparer.Ordinal);

        FieldSchema? FieldOf(TypeSchema? p_Type, string p_Name)
        {
            for (var s_Type = p_Type; s_Type != null; s_Type = s_Type.Base == null ? null : s_Types.GetValueOrDefault(s_Type.Base))
            {
                if (s_Type.Fields?.FirstOrDefault(p_F => p_F.Name == p_Name) is { } s_Field)
                    return s_Field;
            }

            return null;
        }

        // False when the value can't be written as this field's type; struct values are cleaned in place.
        bool Clean(FieldSchema p_Field, JsonNode p_Value, string p_Path)
        {
            if (!s_Types.TryGetValue(p_Field.Type, out var s_Type))
                return true;

            if (s_Type.Kind == TypeKind.Enum && p_Value is JsonValue s_Member && s_Member.TryGetValue<string>(out var s_Name))
                return s_Type.Members?.Any(p_M => p_M.Name == s_Name) == true;

            if (s_Type.Kind == TypeKind.Struct && p_Value is JsonObject s_Object)
            {
                foreach (var (s_Key, s_Value) in s_Object.ToList())
                {
                    var s_Inner = FieldOf(s_Type, s_Key);
                    if (s_Inner == null || s_Value == null || !Clean(s_Inner, s_Value, $"{p_Path}.{s_Key}"))
                    {
                        s_Object.Remove(s_Key);
                        p_Dropped.Add($"{p_Path}.{s_Key}");
                    }
                }
            }

            return true;
        }

        foreach (var s_Type in p_Schema.Types)
        {
            foreach (var s_Field in s_Type.Fields ?? [])
            {
                if (s_Field.Default != null && !Clean(s_Field, s_Field.Default, $"{s_Type.Name}.{s_Field.Name}"))
                {
                    s_Field.Default = null;
                    p_Dropped.Add($"{s_Type.Name}.{s_Field.Name}");
                }
            }

            if (s_Type.Overrides == null)
                continue;

            var s_Base = s_Type.Base == null ? null : s_Types.GetValueOrDefault(s_Type.Base);
            foreach (var (s_Key, s_Value) in s_Type.Overrides.ToList())
            {
                var s_Field = FieldOf(s_Base, s_Key);
                if (s_Field == null || s_Value == null || !Clean(s_Field, s_Value, $"{s_Type.Name}.{s_Key}"))
                {
                    s_Type.Overrides.Remove(s_Key);
                    p_Dropped.Add($"{s_Type.Name}.{s_Key} (override)");
                }
            }

            if (s_Type.Overrides.Count == 0)
                s_Type.Overrides = null;
        }
    }

    private static bool Unnamed(string p_Type) => p_Type is "DataContainer" or Extraction.EbxSchemaExtractor.UnnamedType;

    private static GameSchema Single(GameSchema p_Of, TypeSchema p_Type) =>
        new() { Game = p_Of.Game, Engine = p_Of.Engine, Types = [p_Type] };
}

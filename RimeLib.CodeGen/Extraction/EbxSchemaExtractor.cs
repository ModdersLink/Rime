using RimeLib.CodeGen.Schema;
using RimeLib.Content.Mounting;
using RimeLib.Frostbite.Core;
using RimeLib.Serialization;

namespace RimeLib.CodeGen.Extraction;

/// <summary>What <see cref="EbxSchemaExtractor.Extract"/> read, and what it couldn't settle.</summary>
public sealed class EbxExtraction
{
    public required GameSchema Schema { get; init; }
    public int Partitions { get; set; }
    public int Unreadable { get; set; }

    /// <summary>
    /// Types with layouts in different partitions where neither adds to the other: the first layout seen is
    /// kept. (A layout that only adds fields or members, as a patch's does, replaces the older one silently.)
    /// </summary>
    public List<string> Inconsistent { get; } = [];

    /// <summary>Field kinds the schema has no primitive for, as <c>Type.Field: Kind</c>.</summary>
    public List<string> Unsupported { get; } = [];

    /// <summary>
    /// Enum and struct fields whose descriptor names no type and no other schema knows it, as
    /// <c>Type.Field (Kind)</c>: typed <see cref="EbxSchemaExtractor.UnnamedType"/>.
    /// </summary>
    public List<string> Unnamed { get; } = [];
}

/// <summary>
/// Builds a schema from the type descriptors in a mounted game's partitions, without any <c>fb</c> types:
/// the mount and the engine's <see cref="IEbxSchemaReader"/> are all it needs. EBX has no defaults, no
/// modules, and mostly doesn't name the class a reference holds: a type's module is taken from another
/// game's schema with a type of the same name (else <see cref="FallbackModule"/>), and a reference's class
/// from the same type and field there (else <c>DataContainer</c>), as is an enum array's enum (else
/// <see cref="UnnamedType"/>). EBX offsets are the file layout, not the
/// runtime layout the executable reports.
/// </summary>
public static class EbxSchemaExtractor
{
    public const string FallbackModule = "Unsorted";

    /// <summary>The type of an enum or struct field whose type nothing names (see <see cref="EbxExtraction.Unnamed"/>).</summary>
    public const string UnnamedType = "?";

    private static readonly Dictionary<FieldType, string> s_Primitives = new()
    {
        [FieldType.Boolean] = Primitives.Boolean,
        [FieldType.Int8] = Primitives.Int8,
        [FieldType.UInt8] = Primitives.UInt8,
        [FieldType.Int16] = Primitives.Int16,
        [FieldType.UInt16] = Primitives.UInt16,
        [FieldType.Int32] = Primitives.Int32,
        [FieldType.UInt32] = Primitives.UInt32,
        [FieldType.Int64] = Primitives.Int64,
        [FieldType.UInt64] = Primitives.UInt64,
        [FieldType.Float32] = Primitives.Float32,
        [FieldType.Float64] = Primitives.Float64,
        [FieldType.CString] = Primitives.CString,
        [FieldType.Guid] = Primitives.Guid,
        [FieldType.ResourceRef] = Primitives.ResourceRef,
    };

    /// <param name="p_ModuleSources">Other games' schemas, to take modules and reference classes from (first match wins).</param>
    /// <param name="p_Progress">Called every 10,000 partitions with the count so far.</param>
    public static EbxExtraction Extract(
        IEngineMounter p_Mounter,
        IEbxSchemaReader p_Reader,
        string p_Game,
        IEnumerable<GameSchema> p_ModuleSources,
        Action<int>? p_Progress = null)
    {
        var s_Infos = new Dictionary<string, EbxTypeInfo>(StringComparer.Ordinal);
        var s_Inconsistent = new SortedDictionary<string, string>(StringComparer.Ordinal);
        var s_Result = new EbxExtraction
        {
            Schema = new GameSchema { Game = p_Game, Engine = p_Mounter.GetEngineType().ToString() },
        };

        foreach (var s_Partition in p_Mounter.GetPartitions().Values)
        {
            IReadOnlyList<EbxTypeInfo>? s_Types;
            try
            {
                using var s_Stream = s_Partition.FirstVariant.GetReader();
                s_Types = p_Reader.ReadTypes(s_Stream.ReadBytes((int)s_Stream.Length));
            }
            catch (Exception)
            {
                s_Types = null;
            }

            if (s_Types == null)
            {
                s_Result.Unreadable++;
                continue;
            }

            if (++s_Result.Partitions % 10000 == 0)
                p_Progress?.Invoke(s_Result.Partitions);

            foreach (var s_Type in s_Types)
            {
                if (s_Type.Kind is EbxTypeKind.Array or EbxTypeKind.Primitive || s_Type.Name.Length == 0)
                    continue;

                if (!s_Infos.TryGetValue(s_Type.Name, out var s_Known))
                    s_Infos[s_Type.Name] = s_Type;
                else if (!SameLayout(s_Known, s_Type))
                {
                    // A patch's partitions carry the newer layout, which adds fields or members: keep that one.
                    if (Extends(s_Type, s_Known))
                        s_Infos[s_Type.Name] = s_Type;
                    else if (!Extends(s_Known, s_Type))
                        s_Inconsistent.TryAdd(s_Type.Name, Describe(s_Known, s_Type));
                }
            }
        }

        s_Result.Inconsistent.AddRange(s_Inconsistent.Select(p_P => $"{p_P.Key} ({p_P.Value})"));

        // What EBX doesn't say, from other games' schemas: modules, and the type a field holds where its
        // descriptor names none (a reference's class, an enum array's enum), by type and field name.
        var s_Modules = new Dictionary<string, string>(StringComparer.Ordinal);
        var s_FieldTypes = new Dictionary<(string, string), string>();
        foreach (var s_Source in p_ModuleSources)
        {
            var s_Kinds = s_Source.Types.ToDictionary(p_T => p_T.Name, p_T => p_T.Kind, StringComparer.Ordinal);
            foreach (var s_Type in s_Source.Types)
            {
                if (s_Type.Module != null)
                    s_Modules.TryAdd(s_Type.Name, s_Type.Module);

                foreach (var s_Field in s_Type.Fields ?? [])
                    if (s_Kinds.ContainsKey(s_Field.Type))
                        s_FieldTypes.TryAdd((s_Type.Name, s_Field.Name), s_Field.Type);
            }
        }

        // The other schema's type counts only if this game has it, with the same kind.
        string? TypeOf(string p_Type, string p_Field, EbxTypeKind p_Kind) =>
            s_FieldTypes.TryGetValue((p_Type, p_Field), out var s_Name) && s_Infos.TryGetValue(s_Name, out var s_Info) && s_Info.Kind == p_Kind
                ? s_Name
                : null;

        var s_Engine2_0 = s_Result.Schema.Engine == "Frostbite2_0";

        foreach (var s_Info in s_Infos.Values.OrderBy(p_I => p_I.Name, StringComparer.Ordinal))
        {
            s_Result.Schema.Types.Add(new TypeSchema
            {
                Name = s_Info.Name,
                Kind = s_Info.Kind switch
                {
                    EbxTypeKind.Class => TypeKind.Class,
                    EbxTypeKind.Struct => TypeKind.Struct,
                    _ => TypeKind.Enum,
                },
                Module = s_Engine2_0 ? null : s_Modules.GetValueOrDefault(s_Info.Name, FallbackModule),
                Base = s_Info.Base,
                Alignment = s_Info.Alignment,
                Size = s_Info.Size,
                Fields = s_Info.Kind == EbxTypeKind.Enum ? null : Fields(s_Info, s_Result, TypeOf),
                Members = s_Info.Kind == EbxTypeKind.Enum
                    ? s_Info.Members.Select(p_M => new EnumMemberSchema { Name = p_M.Name, Value = p_M.Value }).ToList()
                    : null,
                Source = SchemaSource.Ebx,
            });
        }

        return s_Result;
    }

    private static List<FieldSchema>? Fields(EbxTypeInfo p_Type, EbxExtraction p_Result, Func<string, string, EbxTypeKind, string?> p_TypeOf)
    {
        if (p_Type.Fields.Count == 0)
            return null;

        var s_Fields = new List<FieldSchema>(p_Type.Fields.Count);
        foreach (var s_Field in p_Type.Fields)
        {
            var s_IsArray = s_Field.Type == FieldType.Array;
            var s_Kind = s_IsArray ? s_Field.ElementType : s_Field.Type;
            var s_Name = s_IsArray ? s_Field.ElementTypeName : s_Field.TypeName;

            string s_TypeName;
            if (s_Kind == FieldType.Class)
                s_TypeName = s_Name ?? p_TypeOf(p_Type.Name, s_Field.Name, EbxTypeKind.Class) ?? "DataContainer";
            else if (s_Kind is FieldType.ValueType or FieldType.Enum)
            {
                var s_Expected = s_Kind == FieldType.Enum ? EbxTypeKind.Enum : EbxTypeKind.Struct;
                s_TypeName = s_Name ?? p_TypeOf(p_Type.Name, s_Field.Name, s_Expected) ?? UnnamedType;
                if (s_TypeName == UnnamedType)
                    p_Result.Unnamed.Add($"{p_Type.Name}.{s_Field.Name} ({s_Kind})");
            }
            else if (s_Primitives.TryGetValue(s_Kind, out var s_Primitive))
                s_TypeName = s_Primitive;
            else
            {
                p_Result.Unsupported.Add($"{p_Type.Name}.{s_Field.Name}: {s_Kind}");
                s_TypeName = s_Kind.ToString();
            }

            List<string>? s_Flags = null;
            if (s_Field.Homogeneous || s_Field.LayoutImmutable || s_Field.Blittable)
            {
                s_Flags = [];
                if (s_Field.Homogeneous) s_Flags.Add("Homogeneous");
                if (s_Field.LayoutImmutable) s_Flags.Add("LayoutImmutable");
                if (s_Field.Blittable) s_Flags.Add("Blittable");
            }

            s_Fields.Add(new FieldSchema
            {
                Name = s_Field.Name,
                Type = s_TypeName,
                Array = s_IsArray,
                Offset = s_Field.Offset,
                Flags = s_Flags,
            });
        }

        return s_Fields;
    }

    /// <summary>Whether <paramref name="p_Newer"/> has every field (by name) or member of <paramref name="p_Older"/>, and more.</summary>
    private static bool Extends(EbxTypeInfo p_Newer, EbxTypeInfo p_Older)
    {
        if (p_Newer.Kind != p_Older.Kind || p_Newer.Base != p_Older.Base)
            return false;

        if (p_Newer.Kind == EbxTypeKind.Enum)
            return p_Newer.Members.Count > p_Older.Members.Count && p_Older.Members.All(p_M => p_Newer.Members.Contains(p_M));

        var s_Names = p_Newer.Fields.Select(p_F => p_F.Name).ToHashSet(StringComparer.Ordinal);
        return p_Newer.Fields.Count > p_Older.Fields.Count && p_Older.Fields.All(p_F => s_Names.Contains(p_F.Name));
    }

    /// <summary>The first difference between two layouts of a type, for the report.</summary>
    private static string Describe(EbxTypeInfo p_A, EbxTypeInfo p_B)
    {
        if (p_A.Size != p_B.Size)
            return $"size {p_A.Size} vs {p_B.Size}";
        if (p_A.Base != p_B.Base)
            return $"base {p_A.Base} vs {p_B.Base}";

        var s_OnlyA = p_A.Fields.Select(p_F => p_F.Name).Concat(p_A.Members.Select(p_M => $"{p_M.Name}={p_M.Value}")).ToHashSet();
        var s_OnlyB = p_B.Fields.Select(p_F => p_F.Name).Concat(p_B.Members.Select(p_M => $"{p_M.Name}={p_M.Value}")).ToHashSet();
        s_OnlyA.ExceptWith(p_B.Fields.Select(p_F => p_F.Name).Concat(p_B.Members.Select(p_M => $"{p_M.Name}={p_M.Value}")));
        s_OnlyB.ExceptWith(p_A.Fields.Select(p_F => p_F.Name).Concat(p_A.Members.Select(p_M => $"{p_M.Name}={p_M.Value}")));
        if (s_OnlyA.Count + s_OnlyB.Count > 0)
            return $"only first: {string.Join(" ", s_OnlyA.Take(4))}; only second: {string.Join(" ", s_OnlyB.Take(4))}";

        var s_Field = p_A.Fields.Zip(p_B.Fields).FirstOrDefault(p_P => p_P.First != p_P.Second);
        return s_Field.First != null ? $"field {s_Field.First.Name} differs" : "field order";
    }

    private static bool SameLayout(EbxTypeInfo p_A, EbxTypeInfo p_B) =>
        p_A.Kind == p_B.Kind && p_A.Size == p_B.Size && p_A.Alignment == p_B.Alignment && p_A.Base == p_B.Base &&
        p_A.Fields.SequenceEqual(p_B.Fields) && p_A.Members.SequenceEqual(p_B.Members);
}

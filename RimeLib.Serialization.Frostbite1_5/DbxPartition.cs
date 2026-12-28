using System.Numerics;

namespace RimeLib.Serialization.Frostbite1_5;

/// <summary>An instance of a DBX partition and its fields by their names.</summary>
public sealed class DbxInstance
{
    private readonly Dictionary<string, DbxNode> m_Fields;

    internal DbxInstance(DbxPartition p_Partition, DbxNode p_Node)
    {
        Partition = p_Partition;
        Id = p_Node["guid"]?.ToLowerInvariant() ?? "";
        FullType = p_Node["type"] ?? "";
        m_Fields = Named(p_Node);
    }

    public DbxPartition Partition { get; }
    public string Id { get; }

    /// <summary>The type with its module, e.g. Entity.ReferenceObjectData.</summary>
    public string FullType { get; }

    /// <summary>The type without its module.</summary>
    public string Type => FullType[(FullType.LastIndexOf('.') + 1)..];

    public IReadOnlyDictionary<string, DbxNode> Fields => m_Fields;
    public DbxNode? Field(string p_Name) => m_Fields.GetValueOrDefault(p_Name);

    public string Text(string p_Name) => Field(p_Name)?.Text ?? "";
    public float Float(string p_Name, float p_Default = 0) => Field(p_Name)?.Floats() is [var s_Value, ..] ? s_Value : p_Default;
    public int Integer(string p_Name, int p_Default = 0) => Field(p_Name)?.Integers() is [var s_Value, ..] ? s_Value : p_Default;
    public bool Bool(string p_Name, bool p_Default = false) => Field(p_Name)?.Integers() is [var s_Value, ..] ? s_Value != 0 : p_Default;
    public string? Reference(string p_Name) => Field(p_Name)?.Reference;
    public IEnumerable<DbxNode> Items(string p_Name) => Field(p_Name)?.Children ?? [];
    public IEnumerable<string> References(string p_Name) => Items(p_Name).Select(p_Item => p_Item.Reference).OfType<string>();

    /// <summary>A transform field: three axes and a place, each padded to four floats. Identity when the instance has none.</summary>
    public Matrix4x4 Transform(string p_Name = "Transform") => Field(p_Name) is { } s_Node ? Matrix(s_Node) : Matrix4x4.Identity;

    public static Matrix4x4 Matrix(DbxNode p_Node) => p_Node.Floats() is { Length: 16 } f
        ? new Matrix4x4(f[0], f[1], f[2], 0, f[4], f[5], f[6], 0, f[8], f[9], f[10], 0, f[12], f[13], f[14], 1)
        : Matrix4x4.Identity;

    /// <summary>The members of a structure by their names.</summary>
    public static Dictionary<string, DbxNode> Named(DbxNode p_Node)
    {
        var s_Members = new Dictionary<string, DbxNode>(StringComparer.Ordinal);
        foreach (var s_Child in p_Node.Children)
        {
            if (s_Child.Name is { } s_Name)
                s_Members[s_Name] = s_Child;
        }

        return s_Members;
    }
}

/// <summary>
/// A Frostbite 1.5 partition. A reference is the GUID of an instance of the same partition, or the name of another partition
/// and the GUID of its instance, separated by a slash.
/// </summary>
public sealed class DbxPartition
{
    private readonly Dictionary<string, DbxInstance> m_Instances = new(StringComparer.OrdinalIgnoreCase);

    public DbxPartition(string p_Name, byte[] p_Data)
    {
        Name = p_Name;
        var s_Root = DbxReader.Read(p_Data);
        Guid = s_Root["guid"] ?? "";
        PrimaryId = s_Root["primaryInstance"] ?? "";
        foreach (var s_Node in s_Root.Children.Where(p_Node => p_Node.Tag == "instance"))
        {
            var s_Instance = new DbxInstance(this, s_Node);
            m_Instances[s_Instance.Id] = s_Instance;
        }
    }

    public string Name { get; }
    public string Guid { get; }
    public string PrimaryId { get; }
    public DbxInstance? Primary => m_Instances.GetValueOrDefault(PrimaryId);
    public IReadOnlyCollection<DbxInstance> Instances => m_Instances.Values;
    public DbxInstance? Find(string p_Id) => m_Instances.GetValueOrDefault(p_Id);

    /// <summary>The name of the partition a reference leads to, none for this one, and the id of the instance.</summary>
    public static (string? Partition, string Id) Split(string p_Reference)
    {
        var s_Slash = p_Reference.LastIndexOf('/');
        return s_Slash < 0 ? (null, p_Reference) : (p_Reference[..s_Slash], p_Reference[(s_Slash + 1)..]);
    }
}

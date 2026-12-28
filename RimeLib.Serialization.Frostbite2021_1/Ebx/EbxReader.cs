using System.Buffers.Binary;
using System.Collections;
using System.Reflection;
using System.Text;
using RimeLib.Frostbite.Core;
using RimeLib.IO;
using RimeLib.Serialization.Attributes;
using RimeLib.Serialization.Shared;

namespace RimeLib.Serialization.Frostbite2021_1.Ebx;

/// <summary>
/// Reads a Frostbite 2021 partition: a RIFF file whose EBXD chunk is the memory image of the instances. The EFIX chunk lists what the
/// game fixes up in it when loading (types, instances, pointers, imports), the EBXX chunk the types of arrays and boxed values.
/// Pointers in the image are relative to themselves. Fields aren't described; their offsets come from the game's types.
/// </summary>
internal sealed class EbxReader
{
    /// <summary>Set in a type reference that holds a basic type's flags instead of an index.</summary>
    private const uint c_BasicType = 0x80000000;

    private readonly byte[] m_Data;
    private readonly IContainerTypeResolver m_Types;

    private int m_Image;
    private GUID m_PartitionGuid = GUID.Empty;
    private GUID[] m_TypeGuids = [];
    private (GUID Partition, GUID Instance)[] m_Imports = [];
    private HashSet<int> m_Pointers = [];
    private HashSet<int> m_ImportOffsets = [];
    private readonly HashSet<int> m_Read = [];
    private readonly Dictionary<int, DataContainerId> m_InstanceIds = new();
    private readonly Dictionary<int, int> m_ArrayCounts = new();
    private readonly Dictionary<int, (ushort Flags, ushort Type)> m_BoxedValues = new();
    private readonly DatabasePartition m_Partition = new();

    public EbxReader(byte[] p_Data, IContainerTypeResolver p_Types)
    {
        m_Data = p_Data;
        m_Types = p_Types;
    }

    public DatabasePartition Read(string p_Name)
    {
        if (!Tag(0, "RIFF") || !(Tag(8, "EBX\0") || Tag(8, "EBXS")))
            throw new InvalidDataException($"'{p_Name}' isn't a Frostbite 2021 partition.");

        var s_Chunks = new Dictionary<string, int>();

        for (var s_Position = 12; s_Position + 8 <= m_Data.Length;)
        {
            var s_Size = Int32(s_Position + 4);
            s_Chunks[Encoding.ASCII.GetString(m_Data, s_Position, 4)] = s_Position + 8;
            s_Position += 8 + s_Size + (s_Size & 1);
        }

        m_Image = (s_Chunks["EBXD"] + 15) & ~15;
        ReadExtra(s_Chunks["EBXX"]);
        var (s_Instances, s_Exported) = ReadFixups(s_Chunks["EFIX"]);

        m_Partition.Name = p_Name;
        m_Partition.PartitionGuid = m_PartitionGuid;

        for (var i = 0; i < s_Instances.Length; ++i)
        {
            // Exported instances have their guid in front
            m_InstanceIds[s_Instances[i]] = i < s_Exported ? new DataContainerId.Guid(Guid(m_Image + s_Instances[i] - 16)) : new DataContainerId.Index(i);
        }

        foreach (var s_Offset in s_Instances)
        {
            var s_Guid = m_TypeGuids[Int32(m_Image + s_Offset)];
            var s_Type = m_Types.FindType(s_Guid) ?? throw new InvalidDataException($"'{p_Name}' has an instance of the unknown type {s_Guid}.");
            var s_Instance = (DataContainerBase)Activator.CreateInstance(s_Type)!;
            s_Instance.InstanceId = m_InstanceIds[s_Offset];
            s_Instance.Partition = m_Partition;
            ReadFields(s_Instance, s_Offset);
            m_Partition.Append(s_Instance);
        }

        m_Partition.UnreadPointers = m_Pointers.Count(p_Offset => !m_Read.Contains(p_Offset)) + m_ImportOffsets.Count(p_Offset => !m_Read.Contains(p_Offset));
        return m_Partition;
    }

    private (int[] Instances, int Exported) ReadFixups(int p_Position)
    {
        m_PartitionGuid = Guid(p_Position);
        p_Position += 16;

        m_TypeGuids = List(ref p_Position, 16, Guid);
        List(ref p_Position, 4, Int32); // A signature per type, which changes with its layout

        var s_Exported = Int32(p_Position);
        p_Position += 4;

        var s_Instances = List(ref p_Position, 4, Int32);
        m_Pointers = List(ref p_Position, 4, Int32).ToHashSet();
        List(ref p_Position, 4, Int32); // Resource references
        m_Imports = List(ref p_Position, 32, p_Offset => (Guid(p_Offset), Guid(p_Offset + 16)));
        m_ImportOffsets = List(ref p_Position, 4, Int32).ToHashSet();
        return (s_Instances, s_Exported);
    }

    private void ReadExtra(int p_Position)
    {
        var s_Arrays = Int32(p_Position);
        var s_Boxed = Int32(p_Position + 4);

        for (var i = 0; i < s_Arrays; ++i)
            m_ArrayCounts[Int32(p_Position + 8 + i * 16)] = Int32(p_Position + 12 + i * 16);

        for (var i = s_Arrays; i < s_Arrays + s_Boxed; ++i)
        {
            var s_Entry = p_Position + 8 + i * 16;
            m_BoxedValues[Int32(s_Entry)] = (UInt16(s_Entry + 12), UInt16(s_Entry + 14));
        }
    }

    private void ReadFields(object p_Object, int p_Offset)
    {
        foreach (var s_Field in FieldLayout.Of(p_Object.GetType()))
        {
            var s_Offset = p_Offset + s_Field.Offset;

            if (s_Field.IsArray)
            {
                ReadArray((IList)s_Field.Property.GetValue(p_Object)!, s_Offset, s_Field.Value);
            }
            else if (s_Field.Value.Kind != ValueKind.Unknown)
            {
                s_Field.Property.SetValue(p_Object, ReadValue(s_Field.Value, s_Offset));
            }
        }
    }

    private void ReadArray(IList p_List, int p_Offset, ValueLayout p_Element)
    {
        if (!Follow(p_Offset, out var s_Start) || p_Element.Kind == ValueKind.Unknown)
            return;

        // Empty arrays point somewhere too, but aren't listed
        for (var i = 0; i < m_ArrayCounts.GetValueOrDefault(s_Start); ++i)
            p_List.Add(ReadValue(p_Element, s_Start + i * p_Element.Size));
    }

    private object ReadValue(ValueLayout p_Value, int p_Offset)
    {
        var s_Position = m_Image + p_Offset;

        switch (p_Value.Kind)
        {
            case ValueKind.Bool: return m_Data[s_Position] != 0;
            case ValueKind.Int8: return (sbyte)m_Data[s_Position];
            case ValueKind.UInt8: return m_Data[s_Position];
            case ValueKind.Int16: return (short)UInt16(s_Position);
            case ValueKind.UInt16: return UInt16(s_Position);
            case ValueKind.Int32: return Int32(s_Position);
            case ValueKind.UInt32: return (uint)Int32(s_Position);
            case ValueKind.Int64: return (long)UInt64(s_Position);
            case ValueKind.UInt64: return UInt64(s_Position);
            case ValueKind.Float32: return BinaryPrimitives.ReadSingleLittleEndian(m_Data.AsSpan(s_Position));
            case ValueKind.Float64: return BinaryPrimitives.ReadDoubleLittleEndian(m_Data.AsSpan(s_Position));
            case ValueKind.Enum: return Enum.ToObject(p_Value.Type, Int32(s_Position));
            case ValueKind.Guid: return Guid(s_Position);
            case ValueKind.Sha1: return new Sha1(m_Data.AsSpan(s_Position, 20).ToArray());
            case ValueKind.ResourceRef: return new ResourceRef(UInt64(s_Position));
            case ValueKind.String: return Follow(p_Offset, out var s_Text) ? Text(m_Image + s_Text) : string.Empty;
            case ValueKind.TypeRef: return ReadTypeRef(p_Offset);
            case ValueKind.BoxedValue: return ReadBoxedValue(p_Offset);

            case ValueKind.Reference:
                var s_Reference = (CtrRefBase)Activator.CreateInstance(p_Value.Type)!;
                ReadReference(s_Reference, p_Offset);
                return s_Reference;

            case ValueKind.Struct:
                var s_Struct = Activator.CreateInstance(p_Value.Type)!;
                ReadFields(s_Struct, p_Offset);
                return s_Struct;

            default:
                throw new InvalidOperationException($"Can't read a {p_Value.Kind}.");
        }
    }

    private void ReadReference(CtrRefBase p_Reference, int p_Offset)
    {
        if (m_ImportOffsets.Contains(p_Offset))
        {
            // The lowest bit tells an import's index from a pointer
            m_Read.Add(p_Offset);
            var (s_Partition, s_Instance) = m_Imports[Int32(m_Image + p_Offset) >> 1];
            p_Reference.SetValue(s_Partition, new DataContainerId.Guid(s_Instance));
        }
        else if (Follow(p_Offset, out var s_Target))
        {
            if (m_InstanceIds.TryGetValue(s_Target, out var s_Id))
                p_Reference.SetValue(m_PartitionGuid, s_Id);
            else
                ++m_Partition.UnlistedPointers;
        }
    }

    private TypeRef ReadTypeRef(int p_Offset)
    {
        var s_Value = (uint)Int32(m_Image + p_Offset);

        if (s_Value == 0)
            return new TypeRef();

        return (s_Value & c_BasicType) != 0
            ? new TypeRef { BasicType = BasicType((ushort)s_Value) }
            : new TypeRef { TypeGuid = m_TypeGuids[(int)(s_Value >> 2)] };
    }

    private BoxedValueRef ReadBoxedValue(int p_Offset)
    {
        var s_Result = new BoxedValueRef { Type = ReadTypeRef(p_Offset) };

        if (!Follow(p_Offset + 8, out var s_Target) || !m_BoxedValues.TryGetValue(s_Target, out var s_Boxed))
            return s_Result;

        var s_Type = BasicType(s_Boxed.Flags) switch
        {
            FieldType.Boolean => typeof(bool),
            FieldType.Int8 => typeof(sbyte),
            FieldType.UInt8 => typeof(byte),
            FieldType.Int16 => typeof(short),
            FieldType.UInt16 => typeof(ushort),
            FieldType.Int32 => typeof(int),
            FieldType.UInt32 => typeof(uint),
            FieldType.Int64 => typeof(long),
            FieldType.UInt64 => typeof(ulong),
            FieldType.Float32 => typeof(float),
            FieldType.Float64 => typeof(double),
            FieldType.Guid => typeof(GUID),
            FieldType.Sha1 => typeof(Sha1),
            FieldType.ResourceRef => typeof(ResourceRef),
            FieldType.CString => typeof(string),
            FieldType.Class => typeof(CtrRefBase),
            FieldType.ValueType or FieldType.Enum when s_Boxed.Type < m_TypeGuids.Length => m_Types.FindType(m_TypeGuids[s_Boxed.Type]),
            _ => null,
        };

        if (s_Type != null)
            s_Result.Value = ReadValue(ValueLayout.Of(s_Type), s_Target);

        return s_Result;
    }

    /// <summary>The kind of type in a type's flags.</summary>
    private static FieldType BasicType(ushort p_Flags) => (FieldType)((p_Flags >> 5) & 0x1F);

    /// <summary>Where the pointer at an offset leads; false for none, or when the file doesn't list one there.</summary>
    private bool Follow(int p_Offset, out int p_Target)
    {
        var s_Value = Int32(m_Image + p_Offset);
        p_Target = p_Offset + s_Value;

        if (m_Pointers.Contains(p_Offset))
        {
            m_Read.Add(p_Offset);
            return true;
        }

        if (s_Value != 0)
            ++m_Partition.UnlistedPointers;

        return false;
    }

    private T[] List<T>(ref int p_Position, int p_Size, Func<int, T> p_Read)
    {
        var s_Items = new T[Int32(p_Position)];
        p_Position += 4;

        for (var i = 0; i < s_Items.Length; ++i, p_Position += p_Size)
            s_Items[i] = p_Read(p_Position);

        return s_Items;
    }

    private bool Tag(int p_Position, string p_Tag) => m_Data.AsSpan(p_Position, 4).SequenceEqual(Encoding.ASCII.GetBytes(p_Tag));

    private ushort UInt16(int p_Position) => BinaryPrimitives.ReadUInt16LittleEndian(m_Data.AsSpan(p_Position));

    private int Int32(int p_Position) => BinaryPrimitives.ReadInt32LittleEndian(m_Data.AsSpan(p_Position));

    private ulong UInt64(int p_Position) => BinaryPrimitives.ReadUInt64LittleEndian(m_Data.AsSpan(p_Position));

    private GUID Guid(int p_Position)
    {
        using var s_Reader = new RimeReader(new MemoryStream(m_Data, p_Position, 16, false));
        return new GUID(s_Reader);
    }

    private string Text(int p_Position) => Encoding.UTF8.GetString(m_Data, p_Position, Array.IndexOf(m_Data, (byte)0, p_Position) - p_Position);
}

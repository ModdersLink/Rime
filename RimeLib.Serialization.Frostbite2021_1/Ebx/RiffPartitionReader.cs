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
internal sealed class RiffPartitionReader
{
    /// <summary>Set in a type reference that holds a basic type's flags instead of an index.</summary>
    private const uint c_BasicType = 0x80000000;

    private const int c_PointerSize = 8;

    private readonly byte[] m_Data;
    private readonly IContainerTypeResolver m_Types;

    private int m_Image;
    private int m_TextStart;
    private GUID m_PartitionGuid = GUID.Empty;
    private GUID[] m_TypeGuids = [];
    private (GUID Partition, GUID Instance)[] m_Imports = [];
    private HashSet<int> m_Pointers = [];
    private HashSet<int> m_ImportOffsets = [];
    private readonly HashSet<int> m_Read = [];
    private readonly Dictionary<int, DataContainerId> m_InstanceIds = new();
    private readonly Dictionary<int, int> m_InstanceEnds = new();
    private readonly Dictionary<int, int> m_ArrayCounts = new();
    private readonly Dictionary<int, (ushort Flags, ushort Type)> m_BoxedValues = new();
    private readonly RiffPartition m_Partition = new();

    public RiffPartitionReader(byte[] p_Data, IContainerTypeResolver p_Types)
    {
        m_Data = p_Data;
        m_Types = p_Types;
    }

    public RiffPartition Read(string p_Name)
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

        if (s_Exported == 0)
            throw new InvalidDataException($"'{p_Name}' has no primary instance.");

        for (var i = 0; i < s_Instances.Length; ++i)
        {
            // Exported instances have their guid in front
            m_InstanceIds[s_Instances[i]] = i < s_Exported ? new DataContainerId.Guid(Guid(m_Image + s_Instances[i] - 16)) : new DataContainerId.Index(i);
        }

        m_Partition.PrimaryInstanceGuid = ((DataContainerId.Guid)m_InstanceIds[s_Instances[0]]).Id;

        foreach (var s_Offset in s_Instances)
        {
            var s_Guid = m_TypeGuids[Int32(m_Image + s_Offset)];

            if (m_Types.FindType(s_Guid) is not { } s_Type)
            {
                if (s_Offset == s_Instances[0])
                    throw new InvalidDataException($"The game doesn't have the type {s_Guid} that '{p_Name}' is of.");

                m_Partition.Skip(m_InstanceIds[s_Offset], s_Guid);
                continue;
            }

            var s_Instance = (DataContainerBase)Activator.CreateInstance(s_Type)!;
            s_Instance.InstanceId = m_InstanceIds[s_Offset];
            s_Instance.Partition = m_Partition;
            ReadInstance(s_Instance, s_Offset);
            m_Partition.AddInstance(s_Instance);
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
        List(ref p_Position, 4, Int32); // Type references

        // The texts are behind everything else
        m_TextStart = Int32(p_Position + sizeof(int));

        // Each instance goes up to the next, or the guid in front of it; arrays come behind the last
        var s_InstancesEnd = Int32(p_Position);
        for (var i = 0; i < s_Instances.Length; ++i)
            m_InstanceEnds[s_Instances[i]] = i + 1 == s_Instances.Length ? s_InstancesEnd : s_Instances[i + 1] - (i + 1 < s_Exported ? GUID.SizeOf : 0);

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

    /// <summary>
    /// Reads an instance's fields. Files can have more fields than the game, which nothing describes. Mostly those are at the end; when
    /// they are at the end of a base, the fields of the types that inherit it are further back.
    /// </summary>
    private void ReadInstance(DataContainerBase p_Instance, int p_Offset)
    {
        var s_Layouts = TypeLayout.Of(p_Instance.GetType());
        var s_Room = m_InstanceEnds[p_Offset] - p_Offset - s_Layouts.Select(p_Layout => p_Layout.End).DefaultIfEmpty().Max();
        var s_Shifts = new int[s_Layouts.Length];

        if (!FindShifts(s_Layouts, s_Shifts, s_Layouts.Length - 1, 0, s_Room, p_Offset))
            Array.Clear(s_Shifts);

        for (var i = 0; i < s_Layouts.Length; ++i)
            ReadFields(p_Instance, s_Layouts[i], p_Offset + s_Shifts[i]);
    }

    /// <summary>Finds how much further back than in memory each layout is, the least that fits, from the first base on.</summary>
    /// <param name="p_Shift">That of the base, and so the least this layout can have.</param>
    private bool FindShifts(TypeLayout[] p_Layouts, int[] p_Shifts, int p_Index, int p_Shift, int p_Room, int p_Offset)
    {
        if (p_Index < 0)
            return true;

        for (var s_Shift = p_Shift; s_Shift == 0 || s_Shift <= p_Room; s_Shift += c_PointerSize)
        {
            p_Shifts[p_Index] = s_Shift;

            if (Fits(p_Layouts[p_Index], p_Offset + s_Shift) && FindShifts(p_Layouts, p_Shifts, p_Index - 1, s_Shift, p_Room, p_Offset))
                return true;
        }

        return false;
    }

    private void ReadFields(object p_Object, int p_Offset)
    {
        foreach (var s_Layout in TypeLayout.Of(p_Object.GetType()))
            ReadFields(p_Object, s_Layout, p_Offset);
    }

    private void ReadFields(object p_Object, TypeLayout p_Layout, int p_Offset)
    {
        foreach (var s_Field in FieldsIn(p_Layout, p_Offset))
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

    /// <summary>The fields where the file has them, which its pointers show.</summary>
    private FieldLayout[] FieldsIn(TypeLayout p_Layout, int p_Offset) =>
        p_Layout.Packed is { } s_Packed && !Fits(p_Layout, p_Layout.Fields, p_Offset) && Fits(p_Layout, s_Packed, p_Offset) ? s_Packed : p_Layout.Fields;

    private bool Fits(TypeLayout p_Layout, int p_Offset) =>
        Fits(p_Layout, p_Layout.Fields, p_Offset) || p_Layout.Packed is { } s_Packed && Fits(p_Layout, s_Packed, p_Offset);

    /// <summary>Whether every pointer in the type's part of an object is in a field, and what a field points with is a pointer.</summary>
    private bool Fits(TypeLayout p_Layout, FieldLayout[] p_Fields, int p_Offset)
    {
        for (var s_Offset = p_Layout.Start; s_Offset < p_Layout.End; s_Offset += c_PointerSize - s_Offset % c_PointerSize)
        {
            if (IsPointer(p_Offset + s_Offset) && !p_Fields.Any(p_Field => p_Field.Offset <= s_Offset && s_Offset < p_Field.Offset + p_Field.Size))
                return false;
        }

        return p_Fields.All(p_Field => !p_Field.IsPointer || LeadsWhereItShould(p_Field, p_Offset + p_Field.Offset));
    }

    /// <summary>Whether a field that is a pointer is none, or leads to an instance, a text or a list as its type says.</summary>
    private bool LeadsWhereItShould(FieldLayout p_Field, int p_Offset)
    {
        var s_IsReference = !p_Field.IsArray && p_Field.Value.Kind == ValueKind.Reference;

        if (m_ImportOffsets.Contains(p_Offset))
            return s_IsReference;

        if (!m_Pointers.Contains(p_Offset))
            return UInt64(m_Image + p_Offset) == 0;

        var s_Target = p_Offset + Int32(m_Image + p_Offset);
        return s_IsReference ? m_InstanceIds.ContainsKey(s_Target) : p_Field.IsArray == s_Target < m_TextStart;
    }

    private bool IsPointer(int p_Offset) => m_Pointers.Contains(p_Offset) || m_ImportOffsets.Contains(p_Offset);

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

        if ((s_Value & c_BasicType) != 0)
            return new TypeRef { BasicType = BasicType((ushort)s_Value) };

        if (s_Value >> 2 < m_TypeGuids.Length)
            return new TypeRef { TypeGuid = m_TypeGuids[(int)(s_Value >> 2)] };

        ++m_Partition.UnlistedPointers;
        return new TypeRef();
    }

    private BoxedValueRef ReadBoxedValue(int p_Offset)
    {
        var s_Result = new BoxedValueRef { Type = ReadTypeRef(p_Offset) };

        if (!Follow(p_Offset + 8, out var s_Target) || !m_BoxedValues.TryGetValue(s_Target, out var s_Boxed))
            return s_Result;

        var s_Kind = BasicType(s_Boxed.Flags);
        var s_Type = s_Kind switch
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

        if (s_Type == null)
            return s_Result;

        s_Result.Type.BasicType = s_Kind;
        if (s_Kind is FieldType.ValueType or FieldType.Enum)
            s_Result.Type.TypeName = s_Type.Name;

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

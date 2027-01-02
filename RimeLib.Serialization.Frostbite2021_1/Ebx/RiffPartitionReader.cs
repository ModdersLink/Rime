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
    private const int c_MaxAlignment = 16;

    /// <summary>What every instance starts with that isn't in a field.</summary>
    private const int c_HeaderSize = 24;

    private readonly byte[] m_Data;
    private readonly IContainerTypeResolver m_Types;

    private int m_Image;
    private int m_TextStart;
    private int m_ArraysEnd;
    private GUID m_PartitionGuid = GUID.Empty;
    private GUID[] m_TypeGuids = [];
    private (GUID Partition, GUID Instance)[] m_Imports = [];
    private HashSet<int> m_Pointers = [];
    private HashSet<int> m_ImportOffsets = [];
    private HashSet<int> m_OtherReferences = [];
    private readonly HashSet<int> m_Read = [];
    private readonly Dictionary<int, DataContainerId> m_InstanceIds = new();
    private readonly Dictionary<int, int> m_InstanceEnds = new();
    private readonly Dictionary<int, (int Offset, int GuidSize)> m_NextInstances = new();
    private uint[] m_Signatures = [];
    private readonly Dictionary<Type, uint> m_TypeSignatures = new();
    private HashSet<int> m_ListedValues = [];
    private readonly Dictionary<int, (int Count, uint Hash, ushort Type, int Next)> m_ArrayEntries = new();
    private readonly Dictionary<int, (uint Hash, ushort Flags, ushort Type)> m_BoxedValues = new();
    private GameKnowledge m_Game = null!;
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
        var (s_Instances, s_Exported) = ReadFixups(s_Chunks["EFIX"], s_Chunks["EFIX"] + Int32(s_Chunks["EFIX"] - sizeof(int)));
        ReadExtra(s_Chunks["EBXX"]);

        m_Partition.Name = p_Name;
        m_Partition.PartitionGuid = m_PartitionGuid;
        m_Partition.FileType = Encoding.ASCII.GetString(m_Data, 8, 4);

        if (s_Exported == 0)
            throw new InvalidDataException($"'{p_Name}' has no primary instance.");

        for (var i = 0; i < s_Instances.Length; ++i)
        {
            // Exported instances have their guid in front
            m_InstanceIds[s_Instances[i]] = i < s_Exported ? new DataContainerId.Guid(Guid(m_Image + s_Instances[i] - 16)) : new DataContainerId.Index(i);
        }

        m_Partition.PrimaryInstanceGuid = ((DataContainerId.Guid)m_InstanceIds[s_Instances[0]]).Id;

        if (m_Types.FindType(m_TypeGuids[Int32(m_Image + s_Instances[0])]) is { } s_Primary)
            Learn(GameKnowledge.Of(s_Primary.Assembly));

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
        m_Partition.IsIncomplete |= m_Partition.UnreadPointers > 0 || m_Partition.UnlistedPointers > 0 || m_Partition.SkippedInstances.Count > 0
            || !m_OtherReferences.IsSubsetOf(m_Read);
        return m_Partition;
    }

    private void Learn(GameKnowledge p_Game)
    {
        m_Game = p_Game;
        m_Game.ListsBoxedValues = m_Partition.ListsBoxedValues;

        for (var i = 0; i < m_Signatures.Length; ++i)
        {
            m_Game.AddSignature(m_TypeGuids[i], m_Signatures[i]);

            if (m_Types.FindType(m_TypeGuids[i]) is not { } s_Type || !s_Type.IsDefined(typeof(ContainerIdAttribute), false))
                continue;

            m_TypeSignatures[s_Type] = m_Signatures[i];
            if (m_Signatures[i] != GameKnowledge.SignatureInMemory(s_Type) || !TypeLayout.OfGame(s_Type).IsKnown)
                m_Partition.TypeVersions[s_Type.Name] = m_Signatures[i];
        }

        foreach (var s_Offset in m_ListedValues)
            m_Game.AddListedType(m_TypeGuids[Int32(m_Image + s_Offset) >> 2]);
    }

    private (int[] Instances, int Exported) ReadFixups(int p_Position, int p_End)
    {
        m_PartitionGuid = Guid(p_Position);
        p_Position += 16;

        m_TypeGuids = List(ref p_Position, 16, Guid);
        m_Signatures = List(ref p_Position, 4, p_Offset => (uint)Int32(p_Offset)); // Not of the types at the end, which are only named

        var s_Exported = Int32(p_Position);
        p_Position += 4;

        var s_Instances = List(ref p_Position, 4, Int32);
        m_Pointers = List(ref p_Position, 4, Int32).ToHashSet();
        m_OtherReferences = List(ref p_Position, 4, Int32).ToHashSet(); // To resources
        m_Imports = List(ref p_Position, 32, p_Offset => (Guid(p_Offset), Guid(p_Offset + 16)));
        m_ImportOffsets = List(ref p_Position, 4, Int32).ToHashSet();
        m_OtherReferences.UnionWith(List(ref p_Position, 4, Int32)); // To types

        // The starts of the arrays, of what is behind them, and in most games of the texts behind everything else
        m_ArraysEnd = Int32(p_Position + sizeof(int));
        m_TextStart = m_ArraysEnd;

        // Behind the starts of the arrays, boxed values and texts
        var s_ListedValues = p_Position + 3 * sizeof(int);
        if (s_ListedValues < p_End)
            m_ListedValues = List(ref s_ListedValues, 4, Int32).ToHashSet();
        m_Partition.ListsBoxedValues = s_ListedValues > p_Position + 3 * sizeof(int);

        // Each instance goes up to the next, or the guid in front of it; arrays come behind the last
        var s_InstancesEnd = Int32(p_Position);
        for (var i = 0; i < s_Instances.Length; ++i)
        {
            var s_GuidSize = i + 1 < s_Exported ? GUID.SizeOf : 0;
            m_NextInstances[s_Instances[i]] = i + 1 == s_Instances.Length ? (-1, 0) : (s_Instances[i + 1], s_GuidSize);
            m_InstanceEnds[s_Instances[i]] = i + 1 == s_Instances.Length ? s_InstancesEnd : s_Instances[i + 1] - s_GuidSize;
        }

        return (s_Instances, s_Exported);
    }

    private void ReadExtra(int p_Position)
    {
        var s_Arrays = Int32(p_Position);
        var s_Boxed = Int32(p_Position + 4);

        for (var i = 0; i < s_Arrays; ++i)
        {
            var s_Entry = p_Position + 8 + i * 16;
            var s_Start = Int32(s_Entry);
            var s_Next = i + 1 < s_Arrays ? Int32(s_Entry + 16) : m_ArraysEnd;
            m_ArrayEntries[s_Start] = (Int32(s_Entry + 4), (uint)Int32(s_Entry + 8), UInt16(s_Entry + 14), s_Next);
        }

        for (var i = s_Arrays; i < s_Arrays + s_Boxed; ++i)
        {
            var s_Entry = p_Position + 8 + i * 16;
            m_BoxedValues[Int32(s_Entry)] = ((uint)Int32(s_Entry + 8), UInt16(s_Entry + 12), UInt16(s_Entry + 14));
        }
    }

    /// <summary>
    /// Reads an instance's fields. Files can have more fields than the game, which nothing describes. Mostly those are at the end; when
    /// they are at the end of a base, the fields of the types that inherit it are further back. Files can also lack what the game keeps
    /// for itself in front of a type's first field; then the fields are further in front. With the game's own signature, a type
    /// has no fields the game doesn't, and some games' types tell where the others are.
    /// </summary>
    private void ReadInstance(DataContainerBase p_Instance, int p_Offset)
    {
        var s_Type = p_Instance.GetType();
        var s_OfGame = HasSignatureInMemory(s_Type, Int32(m_Image + p_Offset)) ? TypeLayout.OfGame(s_Type) : null;
        var s_Layouts = s_OfGame?.Layouts ?? TypeLayout.Of(s_Type);
        var s_Room = m_InstanceEnds[p_Offset] - p_Offset - s_Layouts.Select(p_Layout => p_Layout.End).DefaultIfEmpty().Max();
        var s_Shifts = new int[s_Layouts.Length];

        var s_Size = s_OfGame?.Size ?? TypeLayout.SizeInFile(s_Type);

        var s_IsAsExpected = s_Layouts.All(p_Layout => Fits(p_Layout, p_Layout.Fields, p_Offset)) && EndsWhereItShould(p_Offset, s_Size)
            && !HasMore(s_Type, p_Offset, c_HeaderSize, s_OfGame != null)
            && !m_Data.AsSpan(m_Image + p_Offset + s_Size, m_InstanceEnds[p_Offset] - p_Offset - s_Size).ContainsAnyExcept((byte)0);

        if (!s_IsAsExpected)
        {
            AddForeignLayout(s_Type);

            if (FieldOrder.WithUnnamed(s_Type).FirstOrDefault(p_Stored => FindFullShifts(p_Stored, s_Shifts, p_Stored.Length - 1, 0, s_Size, p_Offset)) is { } s_Stored)
            {
                s_Layouts = s_Stored;
            }
            else if (!FindFullShifts(s_Layouts, s_Shifts, s_Layouts.Length - 1, 0, s_Size, p_Offset) && !HasOnlyMoreBehind(s_Type, s_Layouts, s_Size, s_Shifts, p_Offset))
            {
                m_Partition.IsIncomplete = true;
                if (!FindShifts(s_Layouts, s_Shifts, s_Layouts.Length - 1, 0, s_Room, p_Offset))
                    Array.Clear(s_Shifts);
            }
        }

        for (var i = 0; i < s_Layouts.Length; ++i)
            ReadFields(p_Instance, s_Layouts[i], p_Offset + s_Shifts[i], FieldPath.Of(p_Instance.GetType()), 0);
    }

    private bool HasSignatureInMemory(Type p_Type, int p_Index) =>
        p_Index < m_Signatures.Length && GameKnowledge.SignatureInMemory(p_Type) is var s_Signature and not 0 && m_Signatures[p_Index] == s_Signature;

    /// <summary>Finds how far from its place in memory each layout is, from the first base on, so that nothing in the instance is left over.</summary>
    /// <param name="p_BaseShift">That of the base.</param>
    private bool FindFullShifts(TypeLayout[] p_Layouts, int[] p_Shifts, int p_Index, int p_BaseShift, int p_Size, int p_Offset)
    {
        if (p_Index < 0)
        {
            // What the game has behind the last field can be missing as well
            var s_LastField = p_Layouts.Length == 0 ? c_HeaderSize : p_Layouts[0].End - p_Layouts[0].Growth;
            for (var s_Size = p_Size; s_Size >= s_LastField; s_Size -= c_PointerSize)
            {
                if (EndsWhereItShould(p_Offset, s_Size + p_BaseShift))
                    return IsCovered(p_Layouts, p_Shifts, p_Offset);
            }

            return false;
        }

        var s_Layout = p_Layouts[p_Index];
        var s_Alignment = s_Layout.Fields.Max(p_Field => p_Field.Alignment);
        // With more than one type that lacks something, there would be several ways to read the same instance
        var s_Missing = p_BaseShift < 0 ? 0 : (s_Layout.Fields[0].Offset - s_Layout.Start) / c_PointerSize;
        var s_More = System.Math.Max(m_InstanceEnds[p_Offset] - p_Offset - s_Layout.End - p_BaseShift, 0) / c_PointerSize;

        // As far as the base, without all of what is between them, or behind something more
        foreach (var s_Step in new[] { 0, -s_Missing }.Distinct().Concat(Enumerable.Range(1, s_More)))
        {
            var s_Shift = p_BaseShift + s_Step * c_PointerSize;
            p_Shifts[p_Index] = s_Shift;

            if (s_Shift % s_Alignment == 0 && Fits(s_Layout, p_Offset + s_Shift) && FindFullShifts(p_Layouts, p_Shifts, p_Index - 1, s_Shift + s_Layout.Growth, p_Size, p_Offset))
                return true;
        }

        return false;
    }

    /// <summary>Whether all that an instance has is in a field.</summary>
    private bool IsCovered(TypeLayout[] p_Layouts, int[] p_Shifts, int p_Offset)
    {
        var s_Rest = m_Data.AsSpan(m_Image + p_Offset, m_InstanceEnds[p_Offset] - p_Offset).ToArray();
        s_Rest.AsSpan(0, System.Math.Min(c_HeaderSize, s_Rest.Length)).Clear();

        foreach (var (s_Index, s_Layout) in p_Layouts.Index())
        {
            foreach (var s_Field in FieldsIn(s_Layout, p_Offset + p_Shifts[s_Index]))
            {
                var s_Start = s_Field.Offset + p_Shifts[s_Index];
                if (s_Start < c_HeaderSize || s_Start + s_Field.Size > s_Rest.Length)
                    return false;
                s_Rest.AsSpan(s_Start, s_Field.Size).Clear();
            }
        }

        return !s_Rest.AsSpan().ContainsAnyExcept((byte)0);
    }

    /// <summary>
    /// Whether the fields are where they should be, and what the game doesn't know is behind them. That is only sure when no two fields
    /// of the last type take the same space, as with more fields those can be in another order.
    /// </summary>
    private bool HasOnlyMoreBehind(Type p_Type, TypeLayout[] p_Layouts, int p_Size, int[] p_Shifts, int p_Offset)
    {
        if (GameKnowledge.SignatureInMemory(p_Type) == 0 || p_Size % c_PointerSize != 0 || HasMore(p_Type, p_Offset, c_HeaderSize, false)
            || !p_Layouts.All(p_Layout => Fits(p_Layout, p_Layout.Fields, p_Offset)))
            return false;

        if (p_Layouts is [var s_Last, ..] && s_Last.Fields.DistinctBy(p_Field => (p_Field.Alignment, p_Field.Size)).Count() != s_Last.Fields.Length)
            return false;

        var s_Pointers = new List<int>();
        var s_HasValue = false;

        for (var s_Offset = p_Offset + p_Size; s_Offset + c_PointerSize <= m_InstanceEnds[p_Offset]; s_Offset += c_PointerSize)
        {
            if (!IsPointer(s_Offset))
            {
                // A number could as well be one of the fields, and what was read as that field the one the game doesn't know
                var s_IsSet = UInt64(m_Image + s_Offset) != 0;
                if (s_IsSet && p_Layouts.Length > 0)
                    return false;
                s_HasValue |= s_IsSet;
                continue;
            }

            s_Pointers.Add(s_Offset);
            var s_Target = m_Pointers.Contains(s_Offset) ? s_Offset + Int32(m_Image + s_Offset) : -1;

            // What the elements of a list are isn't known
            if (m_ArrayEntries.ContainsKey(s_Target))
                return false;
            s_HasValue |= s_Target < 0 || s_Target >= m_TextStart || m_InstanceIds.ContainsKey(s_Target);
        }

        m_Read.UnionWith(s_Pointers);
        if (s_HasValue)
            m_Partition.LeftOut.Add(p_Type.Name);
        Array.Clear(p_Shifts);
        return true;
    }

    /// <summary>Whether what follows an instance is where it is behind one of a size.</summary>
    private bool EndsWhereItShould(int p_Offset, int p_Size)
    {
        var s_End = p_Offset + p_Size;
        var (s_Next, s_Guid) = m_NextInstances[p_Offset];

        if (s_Next < 0)
            return ArrayLayout.AlignUp(s_End, c_MaxAlignment) == m_InstanceEnds[p_Offset];

        return m_Types.FindType(m_TypeGuids[Int32(m_Image + s_Next)])?.GetCustomAttribute<ContainerTypeAttribute>(false) is { } s_NextType
            ? ArrayLayout.AlignUp(s_End + s_Guid, (int)s_NextType.DataAlignment) == s_Next
            : m_InstanceEnds[p_Offset] - s_End is >= 0 and < c_MaxAlignment;
    }

    /// <summary>Whether there is something in an instance or struct where the game has no field.</summary>
    private bool HasMore(Type p_Type, int p_Offset, int p_Start, bool p_OfGame)
    {
        foreach (var s_Gap in TypeLayout.GapsOf(p_Type, p_Start, p_OfGame))
        {
            if (m_Data[m_Image + p_Offset + s_Gap] != 0)
                return true;
        }

        return false;
    }

    /// <summary>Notes that the file has a type with other fields than the game, so that it isn't written as if it had the game's.</summary>
    private void AddForeignLayout(Type p_Type)
    {
        m_Game.AddForeignLayout(p_Type, m_TypeSignatures.GetValueOrDefault(p_Type));
        m_Partition.TypeVersions.Remove(p_Type.Name);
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

    private void ReadFields(object p_Object, int p_Offset, FieldPath p_Path, int p_Base)
    {
        foreach (var s_Layout in TypeLayout.Of(p_Object.GetType()))
            ReadFields(p_Object, s_Layout, p_Offset, p_Path, p_Base);
    }

    /// <param name="p_Path">The place of the instance or element the object is part of, and <paramref name="p_Base"/> that of the object in it.</param>
    private void ReadFields(object p_Object, TypeLayout p_Layout, int p_Offset, FieldPath p_Path, int p_Base)
    {
        // The fields are told apart by where the game has them
        var s_Known = p_Layout.Fields;

        var s_Fields = FieldsIn(p_Layout, p_Offset);
        if (s_Fields != s_Known)
        {
            AddForeignLayout(p_Object.GetType());
            m_Partition.IsIncomplete = true;
        }

        foreach (var (s_Index, s_Field) in s_Fields.Index())
        {
            if (FieldOrder.IsUnnamed(s_Field))
            {
                // The game does without them, and can be given the type as it has it
                if (GameKnowledge.SignatureInMemory(p_Object.GetType()) == 0)
                {
                    m_Partition.IsIncomplete = true;
                    continue;
                }

                m_Read.Add(p_Offset + s_Field.Offset);
                if (m_Data.AsSpan(m_Image + p_Offset + s_Field.Offset, s_Field.Size).ContainsAnyExcept((byte)0))
                    m_Partition.LeftOut.Add(p_Object.GetType().Name);
                continue;
            }

            var s_Place = p_Base + s_Known[s_Index].Place;
            var s_Offset = p_Offset + s_Field.Offset;

            if (s_Field.IsArray)
            {
                ReadArray((IList)s_Field.Property.GetValue(p_Object)!, s_Offset, s_Field.Value, p_Path.At(s_Place));
            }
            else if (s_Field.Value.Kind != ValueKind.Unknown)
            {
                s_Field.Property.SetValue(p_Object, ReadValue(s_Field.Value, s_Offset, p_Path, s_Place, p_Object, s_Field.Property.Name));
            }
        }
    }

    /// <summary>The fields where the file has them, which its pointers show.</summary>
    private FieldLayout[] FieldsIn(TypeLayout p_Layout, int p_Offset) =>
        p_Layout.Packed is { } s_Packed && !Fits(p_Layout, p_Layout.Fields, p_Offset) && Fits(p_Layout, s_Packed, p_Offset) ? s_Packed : p_Layout.Fields;

    private bool Fits(TypeLayout p_Layout, int p_Offset) =>
        Fits(p_Layout, p_Layout.Fields, p_Offset) || p_Layout.Packed is { } s_Packed && Fits(p_Layout, s_Packed, p_Offset);

    /// <summary>Whether every pointer in the type's part of an object is in a field, and what a field points with is a pointer. A bool is 0 or 1.</summary>
    private bool Fits(TypeLayout p_Layout, FieldLayout[] p_Fields, int p_Offset)
    {
        for (var s_Offset = p_Layout.Start; s_Offset < p_Layout.End; s_Offset += c_PointerSize - s_Offset % c_PointerSize)
        {
            if (IsPointer(p_Offset + s_Offset) && !p_Fields.Any(p_Field => p_Field.Offset <= s_Offset && s_Offset < p_Field.Offset + p_Field.Size))
                return false;
        }

        return p_Fields.All(p_Field => p_Field.IsPointer ? LeadsWhereItShould(p_Field, p_Offset + p_Field.Offset)
            : p_Field.Value.Kind != ValueKind.Bool || m_Data[m_Image + p_Offset + p_Field.Offset] <= 1);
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

    private void ReadArray(IList p_List, int p_Offset, ValueLayout p_Element, FieldPath p_Path)
    {
        // Empty arrays point somewhere too, but aren't listed
        if (!Follow(p_Offset, out var s_Start) || !m_ArrayEntries.TryGetValue(s_Start, out var s_Entry))
            return;

        if (p_Element.Kind == ValueKind.Unknown)
        {
            m_Partition.IsIncomplete = true;
            return;
        }

        m_Game.AddPathHash(p_Path, s_Entry.Hash);
        if (p_Element.Kind == ValueKind.Struct)
        {
            // Elements of the right size end where the next array can start
            var s_End = s_Start + s_Entry.Count * p_Element.Size;
            if (s_Entry.Next == m_ArraysEnd ? ArrayLayout.AlignUp(s_End, c_MaxAlignment) != s_Entry.Next : !ArrayLayout.CanFollow(s_End, s_Entry.Next))
            {
                AddForeignLayout(p_Element.Type);
                m_Partition.IsIncomplete = true;
            }
        }

        if (s_Entry.Type < m_TypeGuids.Length)
            m_Game.AddGuid(p_Element.Type, m_TypeGuids[s_Entry.Type]);

        for (var i = 0; i < s_Entry.Count; ++i)
            p_List.Add(ReadValue(p_Element, s_Start + i * p_Element.Size, p_Path, 0, p_List, i.ToString()));
    }

    /// <param name="p_Owner">The object or list that has the value.</param>
    private object ReadValue(ValueLayout p_Value, int p_Offset, FieldPath p_Path, int p_Base, object p_Owner, string p_Field)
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
            case ValueKind.ResourceRef:
                m_Read.Add(p_Offset);
                return new ResourceRef(UInt64(s_Position));
            case ValueKind.String:
                if (!Follow(p_Offset, out var s_Start))
                    return string.Empty;

                var s_Text = Text(m_Image + s_Start);
                if (s_Text.Length == 0)
                    m_Partition.AddEmptyString(p_Owner, p_Field);
                return s_Text;

            case ValueKind.TypeRef: return ReadTypeRef(p_Offset);
            case ValueKind.BoxedValue: return ReadBoxedValue(p_Offset, p_Path.At(p_Base));

            case ValueKind.Reference:
                var s_Reference = (CtrRefBase)Activator.CreateInstance(p_Value.Type)!;
                ReadReference(s_Reference, p_Offset);
                return s_Reference;

            case ValueKind.Struct:
                var s_Struct = Activator.CreateInstance(p_Value.Type)!;
                ReadFields(s_Struct, p_Offset, p_Path, p_Base);
                // Can also be what was in the memory of the program that made the file, as with the last quarter of a Vec3
                m_Partition.IsIncomplete |= HasMore(p_Value.Type, p_Offset, 0, false);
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

        m_Read.Add(p_Offset);

        if (s_Value == 0)
            return new TypeRef();

        if ((s_Value & c_BasicType) != 0)
        {
            var s_IsArray = TypeFlags.IsArray((ushort)s_Value);
            if (!s_IsArray)
                m_Game.HasCategories ??= (s_Value & TypeFlags.CategoryBits) != 0;
            return new TypeRef { BasicType = TypeFlags.KindOf((ushort)s_Value), IsArray = s_IsArray };
        }

        if (s_Value >> 2 < m_TypeGuids.Length)
            return new TypeRef { TypeGuid = m_TypeGuids[(int)(s_Value >> 2)] };

        ++m_Partition.UnlistedPointers;
        return new TypeRef();
    }

    private BoxedValueRef ReadBoxedValue(int p_Offset, FieldPath p_Path)
    {
        var s_Result = new BoxedValueRef { Type = ReadTypeRef(p_Offset) };

        if (!Follow(p_Offset + 8, out var s_Target) || !m_BoxedValues.TryGetValue(s_Target, out var s_Boxed))
            return s_Result;

        var s_Kind = TypeFlags.KindOf(s_Boxed.Flags);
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
        {
            m_Partition.IsIncomplete = true;
            return s_Result;
        }

        s_Result.Type.BasicType = s_Kind;
        if (s_Kind is FieldType.ValueType or FieldType.Enum)
            s_Result.Type.TypeName = s_Type.Name;

        m_Game.AddPathHash(p_Path, s_Boxed.Hash);
        var s_Layout = ValueLayout.Of(s_Type);

        if (TypeFlags.IsArray(s_Boxed.Flags))
        {
            var s_List = (IList)Activator.CreateInstance(typeof(List<>).MakeGenericType(s_Type))!;
            ReadArray(s_List, s_Target, s_Layout, p_Path);
            s_Result.Type.IsArray = true;
            s_Result.Value = s_List;
        }
        else
        {
            m_Game.HasCategories ??= (s_Boxed.Flags & TypeFlags.CategoryBits) != 0;
            s_Result.Value = ReadValue(s_Layout, s_Target, p_Path, 0, s_Result, nameof(BoxedValueRef.Value));
        }

        return s_Result;
    }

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

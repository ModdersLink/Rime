using System.Buffers.Binary;
using System.Collections;
using System.Reflection;
using System.Text;
using Newtonsoft.Json;
using RimeLib.Frostbite.Core;
using RimeLib.IO;
using RimeLib.Serialization.Attributes;
using RimeLib.Serialization.Frostbite2_0.Ebx;
using RimeLib.Serialization.Frostbite2_0.Json;
using RimeLib.Serialization.Shared;

namespace RimeLib.Serialization.Frostbite2021_1.Ebx;

/// <summary>
/// Writes what <see cref="RiffPartitionReader"/> reads, the way the games' files have it: the image holds the instances, then the
/// arrays, the boxed values and the texts.
/// </summary>
internal sealed class RiffPartitionWriter
{
    private const int c_ImageAlignment = 16;
    private const int c_PointerSize = 8;
    private const uint c_BasicType = 0x80000000;

    /// <summary>What instances have at 16: how often they are used, and flags.</summary>
    private const ulong c_ExportedInstance = 0xB100_00000002;
    private const ulong c_OtherInstance = 0xA000_00000002;

    /// <summary>The arrays start with room for one without elements, which all empty ones lead to.</summary>
    private const int c_EmptyArrayRoom = 32;
    private const int c_EmptyArray = 16;

    private enum Area { Instances, Arrays, BoxedValues, Texts }

    private enum LinkKind { Pointer, Import, ResourceRef, TypeRef }

    /// <summary>A place in some data that has to be known when the image is loaded.</summary>
    private readonly record struct Link(int Offset, LinkKind Kind, Area Area = default, int Target = 0, bool IsListed = false);

    /// <summary>Data that moves until it is all there.</summary>
    private sealed class Block
    {
        public readonly List<Link> Links = [];
        private byte[] m_Data = [];

        public int Length { get; private set; }

        public Span<byte> At(int p_Offset, int p_Size)
        {
            Grow(p_Offset + p_Size);
            return m_Data.AsSpan(p_Offset, p_Size);
        }

        public void Grow(int p_Length)
        {
            if (p_Length > m_Data.Length)
                Array.Resize(ref m_Data, System.Math.Max(p_Length, m_Data.Length * 2));
            Length = System.Math.Max(Length, p_Length);
        }

        public void Align(int p_Alignment) => Grow(ArrayLayout.AlignUp(Length, p_Alignment));

        public int Append(Block p_Other)
        {
            var s_Start = Length;
            p_Other.m_Data.AsSpan(0, p_Other.Length).CopyTo(At(s_Start, p_Other.Length));
            Links.AddRange(p_Other.Links.Select(p_Link => p_Link with { Offset = p_Link.Offset + s_Start }));
            return s_Start;
        }

        public ReadOnlySpan<byte> Bytes => m_Data.AsSpan(0, Length);
    }

    private readonly record struct ExtraEntry(int Offset, int Count, uint Hash, ushort Flags, ushort Type);

    private readonly DatabasePartition m_Partition;
    private readonly GameKnowledge m_Game;

    private readonly Block m_Instances = new();
    private readonly Block m_Arrays = new();
    private readonly Block m_BoxedValues = new();
    private readonly Block m_Texts = new();

    private readonly List<ExtraEntry> m_ArrayEntries = [];
    private readonly List<ExtraEntry> m_BoxedEntries = [];
    private readonly List<GUID> m_Types = [];
    private readonly List<uint> m_Signatures = [];
    private readonly Dictionary<GUID, int> m_TypeIndices = new();
    private readonly Dictionary<Type, bool> m_AsInFiles = new();
    private readonly List<GUID> m_NamedTypes = [];
    private readonly List<(GUID Partition, GUID Instance)> m_Imports = [];
    private readonly Dictionary<(GUID, GUID), int> m_ImportIndices = new();
    private readonly Dictionary<string, int> m_TextOffsets = new();
    private readonly Dictionary<DataContainerId, int> m_InstanceOffsets = new();

    public RiffPartitionWriter(DatabasePartition p_Partition)
    {
        m_Partition = p_Partition;
        m_Game = GameKnowledge.Of(p_Partition.PrimaryInstance.GetType().Assembly);
    }

    public void Write(RimeWriter p_Writer)
    {
        if (m_Partition is RiffPartition { IsIncomplete: true })
            throw new NotSupportedException($"'{m_Partition.Name}' has data that the game's types don't account for, which would be lost.");

        // The primary first, then those with a guid, then the others
        var s_Primary = m_Partition.PrimaryInstance;
        var s_Instances = m_Partition.InstanceMap.Select(p_Entry => (Id: p_Entry.Key, Instance: p_Entry.Value))
            .OrderBy(p_Entry => ReferenceEquals(p_Entry.Instance, s_Primary) ? 0 : p_Entry.Id is DataContainerId.Guid ? 1 : 2).ToArray();

        var s_End = 0;
        foreach (var (s_Id, s_Instance) in s_Instances)
        {
            var s_Type = TypeOf(s_Instance.GetType());
            var s_Offset = ArrayLayout.AlignUp(s_End + (s_Id is DataContainerId.Guid ? GUID.SizeOf : 0), s_Type.DataAlignment);
            m_InstanceOffsets.Add(s_Id, s_Offset);
            s_End = s_Offset + (IsAsInFiles(s_Instance.GetType()) ? TypeLayout.SizeInFile(s_Instance.GetType()) : TypeLayout.OfGame(s_Instance.GetType()).Size);
        }

        m_Instances.Grow(s_End);
        foreach (var (s_Id, s_Instance) in s_Instances)
            AddType(s_Instance.GetType());

        m_Arrays.Grow(c_EmptyArrayRoom);

        foreach (var (s_Id, s_Instance) in s_Instances)
        {
            var s_Offset = m_InstanceOffsets[s_Id];
            if (s_Id is DataContainerId.Guid s_Guid)
                WriteGuid(m_Instances.At(s_Offset - GUID.SizeOf, GUID.SizeOf), s_Guid.Id);

            WriteInt32(m_Instances, s_Offset, AddType(s_Instance.GetType()));
            BinaryPrimitives.WriteUInt64LittleEndian(m_Instances.At(s_Offset + 16, sizeof(ulong)), s_Id is DataContainerId.Guid ? c_ExportedInstance : c_OtherInstance);
            WriteFields(m_Instances, s_Offset, s_Instance, FieldPath.Of(s_Instance.GetType()), 0);
        }

        // Every area but the texts starts at a multiple of 16
        var s_Image = new Block();
        var s_Starts = new int[4];
        foreach (var (s_Index, s_Area) in new[] { m_Instances, m_Arrays, m_BoxedValues, m_Texts }.Index())
        {
            if (s_Index != (int)Area.Texts)
                s_Image.Align(c_ImageAlignment);
            s_Starts[s_Index] = s_Image.Append(s_Area);
        }

        // Imports are sorted by their bytes
        var s_Imports = m_Imports.Select((p_Import, p_Index) => (Index: p_Index, Data: Bytes(p_Bytes =>
        {
            p_Import.Partition.Serialize(p_Bytes);
            p_Import.Instance.Serialize(p_Bytes);
        }))).OrderBy(p_Import => Convert.ToHexString(p_Import.Data), StringComparer.Ordinal).ToArray();

        var s_ImportOrder = new int[s_Imports.Length];
        foreach (var (s_New, s_Import) in s_Imports.Index())
            s_ImportOrder[s_Import.Index] = s_New;

        foreach (var s_Link in s_Image.Links)
        {
            // The lowest bit tells an import's index from a pointer
            if (s_Link.Kind == LinkKind.Import)
                WriteInt32(s_Image, s_Link.Offset, s_ImportOrder[s_Link.Target] << 1 | 1);

            if (s_Link.Kind == LinkKind.Pointer)
                WriteInt32(s_Image, s_Link.Offset, s_Starts[(int)s_Link.Area] + s_Link.Target - s_Link.Offset);
            else if (s_Link is { Kind: LinkKind.TypeRef, Target: < 0 })
                WriteTypeIndex(s_Image, s_Link.Offset, m_Types.Count + ~s_Link.Target);
        }

        WriteFile(p_Writer, s_Image, s_Starts, s_Instances, s_Imports.Select(p_Import => p_Import.Data).ToArray());
    }

    private void WriteFile(RimeWriter p_Writer, Block p_Image, int[] p_Starts, (DataContainerId Id, DataContainerBase Instance)[] p_Instances, byte[][] p_Imports)
    {
        const int c_ImageStart = 32;

        var s_Fixups = Bytes(p_Chunk =>
        {
            m_Partition.PartitionGuid.Serialize(p_Chunk);

            GUID[] s_Types = [.. m_Types, .. m_NamedTypes];
            p_Chunk.Write(s_Types.Length);
            foreach (var s_Type in s_Types)
                s_Type.Serialize(p_Chunk);

            WriteList(p_Chunk, m_Signatures.Select(p_Signature => (int)p_Signature));

            p_Chunk.Write(p_Instances.Count(p_Entry => p_Entry.Id is DataContainerId.Guid));
            WriteList(p_Chunk, p_Instances.Select(p_Entry => m_InstanceOffsets[p_Entry.Id]));
            WriteList(p_Chunk, OffsetsOf(LinkKind.Pointer));
            WriteList(p_Chunk, OffsetsOf(LinkKind.ResourceRef));

            p_Chunk.Write(p_Imports.Length);
            foreach (var s_Import in p_Imports)
                p_Chunk.Write(s_Import);

            WriteList(p_Chunk, OffsetsOf(LinkKind.Import));
            WriteList(p_Chunk, OffsetsOf(LinkKind.TypeRef));

            foreach (var s_Start in p_Starts.Skip(1))
                p_Chunk.Write(s_Start);

            if (m_Game.ListsBoxedValues ?? true)
                WriteList(p_Chunk, p_Image.Links.Where(p_Link => p_Link.IsListed).Select(p_Link => p_Link.Offset).Order());
        });

        var s_Extra = Bytes(p_Chunk =>
        {
            p_Chunk.Write(m_ArrayEntries.Count);
            p_Chunk.Write(m_BoxedEntries.Count);

            foreach (var (s_Start, s_Entry) in m_ArrayEntries.Select(p_Entry => (p_Starts[(int)Area.Arrays], p_Entry))
                         .Concat(m_BoxedEntries.Select(p_Entry => (p_Starts[(int)Area.BoxedValues], p_Entry))))
            {
                p_Chunk.Write(s_Start + s_Entry.Offset);
                p_Chunk.Write(s_Entry.Count);
                p_Chunk.Write(s_Entry.Hash);
                p_Chunk.Write(s_Entry.Flags);
                p_Chunk.Write(s_Entry.Type);
            }
        });

        var s_Body = Bytes(p_Body =>
        {
            p_Body.Write(Encoding.ASCII.GetBytes((m_Partition as RiffPartition)?.FileType ?? RiffPartition.c_FileType));

            // The image starts at a multiple of 16 in the file
            foreach (var (s_Tag, s_Data) in new[] { ("EBXD", [.. new byte[c_ImageStart - 20], .. p_Image.Bytes]), ("EFIX", s_Fixups), ("EBXX", s_Extra) })
            {
                p_Body.Write(Encoding.ASCII.GetBytes(s_Tag));
                p_Body.Write(s_Data.Length);
                p_Body.Write(s_Data);
                p_Body.WriteNullBytes((uint)(s_Data.Length & 1));
            }
        });

        p_Writer.Write("RIFF"u8.ToArray());
        p_Writer.Write(s_Body.Length);
        p_Writer.Write(s_Body);

        IEnumerable<int> OffsetsOf(LinkKind p_Kind) => p_Image.Links.Where(p_Link => p_Link.Kind == p_Kind).Select(p_Link => p_Link.Offset).Order();
    }

    /// <param name="p_Base">Where the object starts, seen from the instance or element it is part of.</param>
    private void WriteFields(Block p_Block, int p_Offset, object p_Object, FieldPath p_Path, int p_Base)
    {
        var s_Type = p_Object.GetType();

        // The first base's come first
        foreach (var s_Layout in (IsAsInFiles(s_Type) ? TypeLayout.Of(s_Type) : TypeLayout.OfGame(s_Type).Layouts).Reverse())
        {
            foreach (var s_Field in s_Layout.Fields)
            {
                var s_Value = s_Field.Property.GetValue(p_Object);
                var s_Offset = p_Offset + s_Field.Offset;

                if (s_Field.IsArray)
                    WriteArray(p_Block, s_Offset, (IList?)s_Value, s_Field.Value, p_Path.At(p_Base + s_Field.Place));
                else
                    WriteValue(p_Block, s_Offset, s_Value, s_Field.Value, p_Path, p_Base + s_Field.Place, p_Object, s_Field.Property.Name);
            }
        }
    }

    private void WriteArray(Block p_Block, int p_Offset, IList? p_List, ValueLayout p_Element, FieldPath p_Path)
    {
        if (p_List is not { Count: > 0 } || p_Element.Kind == ValueKind.Unknown)
        {
            p_Block.At(p_Offset, c_PointerSize).Clear();
            p_Block.Links.Add(new Link(p_Offset, LinkKind.Pointer, Area.Arrays, c_EmptyArray));
            return;
        }

        var s_Type = p_Element.Kind is ValueKind.Struct or ValueKind.Enum ? (ushort)AddType(p_Element.Type) : ushort.MaxValue;

        // Arrays in the elements come first
        var s_Elements = new Block();
        s_Elements.Grow(p_List.Count * p_Element.Size);
        for (var i = 0; i < p_List.Count; ++i)
            WriteValue(s_Elements, i * p_Element.Size, p_List[i], p_Element, p_Path, 0, p_List, i.ToString());

        m_Arrays.Grow(ArrayLayout.StartAfter(m_Arrays.Length, p_Element.Alignment));
        WriteInt32(m_Arrays, m_Arrays.Length - sizeof(int), p_List.Count);
        var s_Start = m_Arrays.Append(s_Elements);

        m_ArrayEntries.Add(new ExtraEntry(s_Start, p_List.Count, m_Game.GetPathHash(p_Path), TypeFlags.OfArray(BasicType(p_Element.Kind)), s_Type));
        p_Block.At(p_Offset, c_PointerSize).Clear();
        p_Block.Links.Add(new Link(p_Offset, LinkKind.Pointer, Area.Arrays, s_Start));
    }

    /// <param name="p_Base">Where the value is, seen from the instance or element it is part of.</param>
    /// <param name="p_Owner">The object or list that has the value.</param>
    private void WriteValue(Block p_Block, int p_Offset, object? p_Value, ValueLayout p_Layout, FieldPath p_Path, int p_Base, object p_Owner, string p_Field)
    {
        var s_Data = p_Block.At(p_Offset, p_Layout.Size);

        switch (p_Layout.Kind)
        {
            case ValueKind.Unknown: break;
            case ValueKind.Bool: s_Data[0] = p_Value is true ? (byte)1 : (byte)0; break;
            case ValueKind.Int8: s_Data[0] = (byte)(sbyte)p_Value!; break;
            case ValueKind.UInt8: s_Data[0] = (byte)p_Value!; break;
            case ValueKind.Int16: BinaryPrimitives.WriteInt16LittleEndian(s_Data, (short)p_Value!); break;
            case ValueKind.UInt16: BinaryPrimitives.WriteUInt16LittleEndian(s_Data, (ushort)p_Value!); break;
            case ValueKind.Int32: BinaryPrimitives.WriteInt32LittleEndian(s_Data, (int)p_Value!); break;
            case ValueKind.UInt32: BinaryPrimitives.WriteUInt32LittleEndian(s_Data, (uint)p_Value!); break;
            case ValueKind.Int64: BinaryPrimitives.WriteInt64LittleEndian(s_Data, (long)p_Value!); break;
            case ValueKind.UInt64: BinaryPrimitives.WriteUInt64LittleEndian(s_Data, (ulong)p_Value!); break;
            case ValueKind.Float32: BinaryPrimitives.WriteSingleLittleEndian(s_Data, (float)p_Value!); break;
            case ValueKind.Float64: BinaryPrimitives.WriteDoubleLittleEndian(s_Data, (double)p_Value!); break;
            case ValueKind.Enum: BinaryPrimitives.WriteInt32LittleEndian(s_Data, unchecked((int)Convert.ToInt64(p_Value))); break;
            case ValueKind.Guid: WriteGuid(s_Data, (GUID)p_Value!); break;
            case ValueKind.Sha1: Bytes(p_Writer => ((Sha1)p_Value!).Serialize(p_Writer)).CopyTo(s_Data); break;

            case ValueKind.ResourceRef:
                var s_Id = ((ResourceRef)p_Value!).Id;
                BinaryPrimitives.WriteUInt64LittleEndian(s_Data, s_Id);
                if (s_Id != 0)
                    p_Block.Links.Add(new Link(p_Offset, LinkKind.ResourceRef));
                break;

            case ValueKind.String:
                var s_Text = (string?)p_Value;
                if (!string.IsNullOrEmpty(s_Text) || m_Partition.HasEmptyString(p_Owner, p_Field))
                    p_Block.Links.Add(new Link(p_Offset, LinkKind.Pointer, Area.Texts, AddText(s_Text ?? "")));
                break;

            case ValueKind.TypeRef: WriteTypeRef(p_Block, p_Offset, (TypeRef?)p_Value); break;
            case ValueKind.BoxedValue: WriteBoxedValue(p_Block, p_Offset, (BoxedValueRef?)p_Value, p_Path.At(p_Base)); break;
            case ValueKind.Reference: WriteReference(p_Block, p_Offset, (CtrRefBase?)p_Value); break;

            case ValueKind.Struct:
                if (p_Value == null)
                    break;

                // A struct in an object is named if it has arrays with elements or boxed values, behind the types of those
                var s_Entries = m_ArrayEntries.Count + m_BoxedEntries.Count;
                WriteFields(p_Block, p_Offset, p_Value, p_Path, p_Base);
                if (m_ArrayEntries.Count + m_BoxedEntries.Count != s_Entries)
                    AddType(p_Layout.Type);
                break;

            default: throw new InvalidOperationException($"Can't write a {p_Layout.Kind}.");
        }
    }

    private void WriteReference(Block p_Block, int p_Offset, CtrRefBase? p_Reference)
    {
        if (p_Reference == null || p_Reference.IsNull())
            return;

        if (p_Reference.PartitionGuid == m_Partition.PartitionGuid && m_InstanceOffsets.TryGetValue(p_Reference.InstanceId, out var s_Target))
        {
            p_Block.Links.Add(new Link(p_Offset, LinkKind.Pointer, Area.Instances, s_Target));
            return;
        }

        if (p_Reference.InstanceId is not DataContainerId.Guid s_Instance)
            throw new InvalidDataException($"'{m_Partition.Name}' refers to instance {p_Reference.InstanceId} of partition {p_Reference.PartitionGuid}, which has no guid.");

        var s_Import = (p_Reference.PartitionGuid, s_Instance.Id);
        if (!m_ImportIndices.TryGetValue(s_Import, out var s_Index))
        {
            m_ImportIndices.Add(s_Import, s_Index = m_Imports.Count);
            m_Imports.Add(s_Import);
        }

        p_Block.Links.Add(new Link(p_Offset, LinkKind.Import, Target: s_Index));
    }

    private void WriteTypeRef(Block p_Block, int p_Offset, TypeRef? p_Type)
    {
        if (p_Type == null)
            return;

        if (p_Type.TypeGuid != GUID.Empty)
        {
            if (!m_TypeIndices.TryGetValue(p_Type.TypeGuid, out var s_Index))
            {
                // Types only named come behind all others
                s_Index = m_NamedTypes.IndexOf(p_Type.TypeGuid);
                if (s_Index < 0)
                {
                    s_Index = m_NamedTypes.Count;
                    m_NamedTypes.Add(p_Type.TypeGuid);
                }
                s_Index = ~s_Index;
            }
            else
            {
                WriteTypeIndex(p_Block, p_Offset, s_Index);
            }

            p_Block.Links.Add(new Link(p_Offset, LinkKind.TypeRef, Target: s_Index, IsListed: m_Game.IsListedType(p_Type.TypeGuid)));
        }
        else if (p_Type.BasicType is { } s_Kind)
        {
            WriteBasicType(p_Block, p_Offset, s_Kind, p_Type.IsArray);
        }
    }

    private void WriteBoxedValue(Block p_Block, int p_Offset, BoxedValueRef? p_Value, FieldPath p_Path)
    {
        if (p_Value == null)
            return;

        if (p_Value.Value is not { } s_Value || p_Value.Type.BasicType is not { } s_Kind)
        {
            WriteTypeRef(p_Block, p_Offset, p_Value.Type);
            return;
        }

        var s_Layout = ValueLayout.Of(p_Value.Type.IsArray ? s_Value.GetType().GetGenericArguments()[0] : s_Value.GetType());
        var s_Flags = p_Value.Type.IsArray ? TypeFlags.OfArray(s_Kind) : TypeFlags.Of(s_Kind, HasCategories);
        var s_Type = s_Layout.Kind is ValueKind.Struct or ValueKind.Enum ? (ushort)AddType(s_Layout.Type) : ushort.MaxValue;

        if (p_Value.Type.TypeGuid != GUID.Empty)
            WriteTypeRef(p_Block, p_Offset, p_Value.Type);
        else if (s_Type != ushort.MaxValue && !p_Value.Type.IsArray)
            WriteTypeRef(p_Block, p_Offset, new TypeRef { TypeGuid = m_Types[s_Type] });
        else
            WriteBasicType(p_Block, p_Offset, s_Kind, p_Value.Type.IsArray);

        var s_Data = new Block();
        if (p_Value.Type.IsArray)
        {
            s_Data.Grow(c_PointerSize);
            WriteArray(s_Data, 0, (IList)s_Value, s_Layout, p_Path);
        }
        else
        {
            s_Data.Grow(s_Layout.Size);
            WriteValue(s_Data, 0, s_Value, s_Layout, p_Path, 0, p_Value, nameof(BoxedValueRef.Value));
        }

        m_BoxedValues.Align(System.Math.Max(p_Value.Type.IsArray ? c_PointerSize : s_Layout.Alignment, sizeof(int)));
        var s_Start = m_BoxedValues.Append(s_Data);
        m_BoxedEntries.Add(new ExtraEntry(s_Start, 1, m_Game.GetPathHash(p_Path), s_Flags, s_Type));
        p_Block.Links.Add(new Link(p_Offset + 8, LinkKind.Pointer, Area.BoxedValues, s_Start));
    }

    private bool HasCategories => m_Game.HasCategories
        ?? throw new InvalidOperationException($"No partition of the game read so far refers to a basic type, so it isn't known how '{m_Partition.Name}' has to do it.");

    private void WriteBasicType(Block p_Block, int p_Offset, FieldType p_Kind, bool p_IsArray)
    {
        // Flags with a category are followed by something that isn't used
        WriteInt32(p_Block, p_Offset, (int)(c_BasicType | (p_IsArray ? TypeFlags.OfArrayReference(p_Kind, HasCategories) : TypeFlags.Of(p_Kind, HasCategories))));
        if (HasCategories)
            WriteInt32(p_Block, p_Offset + sizeof(int), -1);
        p_Block.Links.Add(new Link(p_Offset, LinkKind.TypeRef));
    }

    private static void WriteTypeIndex(Block p_Block, int p_Offset, int p_Index) => WriteInt32(p_Block, p_Offset, p_Index << 2 | 2);

    private int AddType(Type p_Type)
    {
        if (!HasKnownLayout(p_Type))
            throw new NotSupportedException($"The game's partitions have the type {p_Type.Name} with another layout than its program, or can have, so '{m_Partition.Name}' can't be written.");

        var s_Guid = p_Type.GetCustomAttribute<ContainerIdAttribute>(false)?.Guid ?? (m_Game.TryGetGuid(p_Type, out var s_Learned)
            ? s_Learned
            : throw new InvalidOperationException($"No partition of the game read so far has the type {p_Type.Name}, so its guid isn't known, which '{m_Partition.Name}' needs."));

        if (!m_TypeIndices.TryGetValue(s_Guid, out var s_Index))
        {
            m_TypeIndices.Add(s_Guid, s_Index = m_Types.Count);
            m_Types.Add(s_Guid);
            m_Signatures.Add(SignatureOf(p_Type, s_Guid));
        }

        return s_Index;
    }

    /// <summary>The signature the partition's file had a type with, if that says more of its layout than the game's types.</summary>
    private uint? VersionOf(Type p_Type) => m_Partition is RiffPartition s_Partition && s_Partition.TypeVersions.TryGetValue(p_Type.Name, out var s_Version) ? s_Version : null;

    /// <summary>Whether a type is written with all that a file has of it, rather than what the game has in memory.</summary>
    private bool IsAsInFiles(Type p_Type)
    {
        if (!m_AsInFiles.TryGetValue(p_Type, out var s_Result))
            m_AsInFiles.Add(p_Type, s_Result = GameKnowledge.SignatureInMemory(p_Type) is var s_InMemory && (s_InMemory == 0 || (VersionOf(p_Type) ?? s_InMemory) != s_InMemory));

        return s_Result;
    }

    /// <summary>
    /// Whether it's known how to write a type: as the partition's file had it, or as the game's types tell. For some, they leave open
    /// whether files have room for what the game keeps between the fields, which another partition with the type tells.
    /// </summary>
    private bool HasKnownLayout(Type p_Type)
    {
        if (VersionOf(p_Type) != null)
            return true;

        var s_Guid = p_Type.GetCustomAttribute<ContainerIdAttribute>(false)?.Guid;
        var s_InMemory = GameKnowledge.SignatureInMemory(p_Type);
        if (s_InMemory == 0)
            return !m_Game.HasForeignLayout(p_Type, s_Guid is { } s_Id && m_Game.TryGetSignature(s_Id, out var s_InFiles) ? s_InFiles : 0);

        var s_OfGame = TypeLayout.OfGame(p_Type);
        return s_OfGame.IsCertain || !m_Game.HasForeignLayout(p_Type, s_InMemory) && (s_OfGame.IsKnown || m_Game.HasVersion(s_Guid!, s_InMemory));
    }

    private uint SignatureOf(Type p_Type, GUID p_Guid) => VersionOf(p_Type) ?? (GameKnowledge.SignatureInMemory(p_Type) is var s_InMemory and not 0 ? s_InMemory
        : m_Game.TryGetSignature(p_Guid, out var s_Signature) ? s_Signature
        : throw new InvalidOperationException($"No partition of the game read so far has the type {p_Guid}, so its signature isn't known, which '{m_Partition.Name}' needs."));

    /// <summary>What the partition or its file has that isn't written, as the game has no field for it.</summary>
    public IEnumerable<string> GetLeftOut()
    {
        var s_Result = m_Partition is RiffPartition s_Partition ? s_Partition.LeftOut.Select(p_Type => $"{p_Type}: a value the game's types don't name") : [];

        return s_Result.Concat(m_Partition.Instances.GroupBy(p_Instance => p_Instance.GetType()).SelectMany(p_Instances =>
        {
            var s_Written = (IsAsInFiles(p_Instances.Key) ? TypeLayout.Of(p_Instances.Key) : [])
                .SelectMany(p_Layout => p_Layout.Fields).Select(p_Field => (p_Field.Property.DeclaringType, p_Field.Property.Name)).ToHashSet();
            var s_Empty = new Lazy<object>(() => Activator.CreateInstance(p_Instances.Key)!);

            return TypeLayout.FieldsNotInMemory(p_Instances.Key)
                .Where(p_Field => !s_Written.Contains((p_Field.DeclaringType, p_Field.Name)) && p_Instances.Any(p_Instance => !IsSame(p_Field.GetValue(p_Instance), p_Field.GetValue(s_Empty.Value))))
                .Select(p_Field => $"{p_Instances.Key.Name}: {p_Field.Name}");
        }));
    }

    private static bool IsSame(object? p_Value, object? p_Other) => Equals(p_Value, p_Other)
        || JsonConvert.SerializeObject(p_Value, new CtrRefJsonConverter()) == JsonConvert.SerializeObject(p_Other, new CtrRefJsonConverter());

    private int AddText(string p_Text)
    {
        if (m_TextOffsets.TryGetValue(p_Text, out var s_Offset))
            return s_Offset;

        m_TextOffsets.Add(p_Text, s_Offset = m_Texts.Length);
        var s_Bytes = Encoding.UTF8.GetBytes(p_Text);
        s_Bytes.CopyTo(m_Texts.At(s_Offset, s_Bytes.Length + 1));
        return s_Offset;
    }

    private static ContainerTypeAttribute TypeOf(Type p_Type) => p_Type.GetCustomAttribute<ContainerTypeAttribute>(false)
        ?? throw new InvalidOperationException($"The layout of {p_Type.Name} isn't known.");

    private static FieldType BasicType(ValueKind p_Kind) => p_Kind switch
    {
        ValueKind.Bool => FieldType.Boolean,
        ValueKind.Int8 => FieldType.Int8,
        ValueKind.UInt8 => FieldType.UInt8,
        ValueKind.Int16 => FieldType.Int16,
        ValueKind.UInt16 => FieldType.UInt16,
        ValueKind.Int32 => FieldType.Int32,
        ValueKind.UInt32 => FieldType.UInt32,
        ValueKind.Int64 => FieldType.Int64,
        ValueKind.UInt64 => FieldType.UInt64,
        ValueKind.Float32 => FieldType.Float32,
        ValueKind.Float64 => FieldType.Float64,
        ValueKind.Enum => FieldType.Enum,
        ValueKind.Guid => FieldType.Guid,
        ValueKind.Sha1 => FieldType.Sha1,
        ValueKind.ResourceRef => FieldType.ResourceRef,
        ValueKind.String => FieldType.CString,
        ValueKind.TypeRef => FieldType.TypeRef,
        ValueKind.BoxedValue => FieldType.BoxedValueRef,
        ValueKind.Reference => FieldType.Class,
        ValueKind.Struct => FieldType.ValueType,
        _ => throw new InvalidOperationException($"There is no type for a {p_Kind}."),
    };

    private static void WriteInt32(Block p_Block, int p_Offset, int p_Value) => BinaryPrimitives.WriteInt32LittleEndian(p_Block.At(p_Offset, sizeof(int)), p_Value);

    private static void WriteGuid(Span<byte> p_Data, GUID p_Guid) => Bytes(p_Writer => p_Guid.Serialize(p_Writer)).CopyTo(p_Data);

    private static byte[] Bytes(Action<RimeWriter> p_Write)
    {
        var s_Stream = new MemoryStream();
        using (var s_Writer = new RimeWriter(s_Stream))
            p_Write(s_Writer);
        return s_Stream.ToArray();
    }

    private static void WriteList(RimeWriter p_Writer, IEnumerable<int> p_Items)
    {
        var s_Items = p_Items.ToArray();
        p_Writer.Write(s_Items.Length);
        foreach (var s_Item in s_Items)
            p_Writer.Write(s_Item);
    }
}

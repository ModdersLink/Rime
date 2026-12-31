using RimeLib.Content.Frostbite2016_4.Frostbite.Cas;
using RimeLib.IO;

namespace RimeLib.Content.Frostbite2016_4.Frostbite.Sb;

/// <summary>What a load plan's header has behind the eight values all of them have.</summary>
public enum LoadPlanHeader
{
    /// <summary>Nothing: 32 bytes.</summary>
    Short,

    /// <summary>A zero, as in FC 25 and Madden 25: 36 bytes.</summary>
    Zero,

    /// <summary>The number of entries once more, as in Veilguard and everything from FC 26 on: 36 bytes.</summary>
    EntryCount,
}

/// <summary>What there is to do to load an entry of a load plan or a chunk of a toc, which says what is stored for it.</summary>
[Flags]
public enum LoadOperation : byte
{
    /// <summary>It is in the same cas file as the entry before.</summary>
    None = 0,

    /// <summary>It names its cas file, in 32 bits.</summary>
    File = 1 << 0,

    Crypto = 1 << 1,

    /// <summary>Since skate the first entry, the manifest, has it, but no place of a delta.</summary>
    Delta = 1 << 2,

    DeltaFile = 1 << 3,
    DeltaCrypto = 1 << 4,

    /// <summary>It names its cas file, in 64 bits.</summary>
    DetailedFile = 1 << 7,
}

public readonly record struct LoadPlanEntry(LoadOperation Operation, CasFileId File, uint Offset, uint Size);

/// <summary>
/// Says where the entries of a bundle's manifest are stored, in their order. It is in the sb file or, since 2021.1, in the toc:
/// a header, the manifest if it is part of it, the entries and their operations. Otherwise the first entry is the manifest.
/// </summary>
public sealed class LoadPlan
{
    private const int c_ShortHeaderSize = 8 * sizeof(uint);
    private const int c_HeaderSize = 9 * sizeof(uint);

    public LoadPlanHeader Header { get; init; }
    public byte[]? Manifest { get; init; }
    public LoadPlanEntry[] Entries { get; init; } = [];

    public LoadPlan()
    {
    }

    /// <param name="p_Reader">A big endian reader at the start of the plan, which its offsets count from.</param>
    public LoadPlan(RimeReader p_Reader)
    {
        var s_Start = p_Reader.Position;
        var s_ManifestOffset = p_Reader.ReadUInt32();
        var s_ManifestSize = p_Reader.ReadInt32();
        var s_OperationsOffset = p_Reader.ReadUInt32();
        var s_Count = p_Reader.ReadInt32();
        var s_EntriesOffset = p_Reader.ReadUInt32();
        p_Reader.ReadUInt32(); // Offset of the crypto keys
        p_Reader.ReadUInt32(); // Offset of the crypto data

        if (p_Reader.ReadUInt32() is var s_CryptoCount && s_CryptoCount != 0)
            throw new NotSupportedException($"A load plan has {s_CryptoCount} encrypted entries.");

        // The manifest or else the entries follow the header
        Header = (s_ManifestSize != 0 ? s_ManifestOffset : s_EntriesOffset) switch
        {
            c_ShortHeaderSize => LoadPlanHeader.Short,
            c_HeaderSize => p_Reader.ReadUInt32() is var s_Last && s_Last == s_Count ? LoadPlanHeader.EntryCount
                : s_Last == 0 ? LoadPlanHeader.Zero
                : throw new InvalidDataException($"A load plan of {s_Count} entries has {s_Last} at the end of its header."),
            var s_Size => throw new InvalidDataException($"A load plan has a header of {s_Size} bytes."),
        };

        if (s_ManifestSize != 0)
            Manifest = p_Reader.ReadBytes(s_ManifestSize);

        p_Reader.Seek(s_Start + s_OperationsOffset, SeekOrigin.Begin);
        var s_Operations = p_Reader.ReadBytes(s_Count);

        p_Reader.Seek(s_Start + s_EntriesOffset, SeekOrigin.Begin);
        Entries = new LoadPlanEntry[s_Count];
        var s_File = default(CasFileId);

        for (var i = 0; i < s_Count; ++i)
        {
            var s_Operation = (LoadOperation)s_Operations[i];
            s_File = ReadFile(p_Reader, s_Operation) ?? s_File;
            Entries[i] = new LoadPlanEntry(s_Operation, s_File, p_Reader.ReadUInt32(), p_Reader.ReadUInt32());
        }
    }

    /// <summary>Reads the cas file an entry or a chunk with this operation names, if it does.</summary>
    internal static CasFileId? ReadFile(RimeReader p_Reader, LoadOperation p_Operation)
    {
        // Others store more, or something else, than what is read here
        if ((p_Operation & ~(LoadOperation.File | LoadOperation.DetailedFile | LoadOperation.Delta)) != 0)
            throw new NotSupportedException($"Loading with the operation {(byte)p_Operation:X2} is not supported.");

        return NamesFile(p_Operation) ? CasFileId.Read(p_Reader, p_Operation.HasFlag(LoadOperation.DetailedFile)) : null;
    }

    internal static bool NamesFile(LoadOperation p_Operation) => (p_Operation & (LoadOperation.File | LoadOperation.DetailedFile)) != 0;

    public static int GetHeaderSize(LoadPlanHeader p_Header) => p_Header == LoadPlanHeader.Short ? c_ShortHeaderSize : c_HeaderSize;

    /// <summary>How many bytes it is written in.</summary>
    public int GetSize() => OperationsOffset + Entries.Length;

    private int OperationsOffset => GetHeaderSize(Header) + (Manifest?.Length ?? 0) + Entries.Sum(p_Entry => 2 * sizeof(uint)
        + (p_Entry.Operation.HasFlag(LoadOperation.DetailedFile) ? sizeof(ulong) : p_Entry.Operation.HasFlag(LoadOperation.File) ? sizeof(uint) : 0));

    /// <param name="p_Writer">A big endian writer.</param>
    public void Serialize(RimeWriter p_Writer)
    {
        var s_ManifestOffset = GetHeaderSize(Header);
        var s_ManifestSize = Manifest?.Length ?? 0;
        var s_EntriesOffset = s_ManifestOffset + s_ManifestSize;

        p_Writer.Write(s_ManifestSize != 0 ? s_ManifestOffset : 0);
        p_Writer.Write(s_ManifestSize);
        p_Writer.Write(OperationsOffset);
        p_Writer.Write(Entries.Length);
        p_Writer.Write(s_EntriesOffset);
        p_Writer.Write(s_EntriesOffset); // Offset of the crypto keys: without any, that of the entries
        p_Writer.Write(s_EntriesOffset); // Offset of the crypto data, likewise
        p_Writer.Write(0); // Number of encrypted entries

        if (Header != LoadPlanHeader.Short)
            p_Writer.Write(Header == LoadPlanHeader.EntryCount ? Entries.Length : 0);

        if (s_ManifestSize != 0)
            p_Writer.Write(Manifest!);

        foreach (var s_Entry in Entries)
        {
            if (NamesFile(s_Entry.Operation))
                s_Entry.File.Serialize(p_Writer, s_Entry.Operation.HasFlag(LoadOperation.DetailedFile));

            p_Writer.Write(s_Entry.Offset);
            p_Writer.Write(s_Entry.Size);
        }

        foreach (var s_Entry in Entries)
            p_Writer.Write((byte)s_Entry.Operation);
    }
}

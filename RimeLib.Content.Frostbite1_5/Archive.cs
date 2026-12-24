using System.Buffers.Binary;
using System.IO.Compression;
using System.Text;

namespace RimeLib.Content.Frostbite1_5;

/// <param name="Type">A resource's type by name, <see cref="Archive.NoResource"/> for a DBX or loose file.</param>
/// <param name="IsLive">Whether the archive has the entry's data. One without it hides nothing.</param>
public sealed record ArchiveEntry(string Name, string Type, bool IsLive, long Offset, int Size);

/// <summary>
/// An FBRB archive: a gzip index, then the payload, which is mostly one gzip stream with all the entries. An entry's offset
/// is a place in the unpacked stream, so the first read unpacks it into a temporary file, which is gone with the archive.
/// </summary>
public sealed class Archive : IDisposable
{
    public const string NoResource = "<non-resource>";

    private const uint c_Live = 0x10000;
    private const int c_RecordSize = 24;

    private readonly long m_Payload;
    private readonly Lazy<(FileStream File, long Base)> m_Data;

    /// <param name="p_ScratchFolder">Where the unpacked payload goes.</param>
    public Archive(string p_Path, string p_ScratchFolder)
    {
        Path = p_Path;
        using var s_File = File.OpenRead(p_Path);
        Span<byte> s_Head = stackalloc byte[8];
        s_File.ReadExactly(s_Head);
        if (!s_Head[..4].SequenceEqual("FbRB"u8))
            throw new InvalidDataException($"{p_Path} is not an FBRB archive.");

        var s_Packed = new byte[BinaryPrimitives.ReadInt32BigEndian(s_Head[4..])];
        s_File.ReadExactly(s_Packed);
        m_Payload = 8 + s_Packed.Length;

        var s_Unpacked = new MemoryStream();
        using (var s_Gzip = new GZipStream(new MemoryStream(s_Packed), CompressionMode.Decompress))
            s_Gzip.CopyTo(s_Unpacked);
        var s_Index = s_Unpacked.GetBuffer().AsSpan(0, (int)s_Unpacked.Length);

        var s_Strings = s_Index.Slice(8, BinaryPrimitives.ReadInt32BigEndian(s_Index[4..]));
        var s_Records = s_Index[(8 + s_Strings.Length)..];
        var s_Count = BinaryPrimitives.ReadInt32BigEndian(s_Records);
        s_Records = s_Records[4..];
        if (s_Records.Length != s_Count * c_RecordSize + 5)
            throw new InvalidDataException($"The index of {p_Path} has {s_Records.Length} bytes for {s_Count} entries.");

        var s_Entries = new ArchiveEntry[s_Count];
        for (var i = 0; i < s_Count; i++)
        {
            var s_Record = s_Records.Slice(i * c_RecordSize, c_RecordSize);
            uint Value(ReadOnlySpan<byte> p_Record, int p_Index) => BinaryPrimitives.ReadUInt32BigEndian(p_Record[(4 * p_Index)..]);
            s_Entries[i] = new ArchiveEntry(ReadString(s_Strings, Value(s_Record, 0)), ReadString(s_Strings, Value(s_Record, 5)),
                (Value(s_Record, 1) & c_Live) != 0, Value(s_Record, 2), checked((int)Value(s_Record, 3)));
        }

        Entries = s_Entries;
        IsCompressed = s_Records[^5] == 1;
        m_Data = new(() => Open(p_ScratchFolder));
    }

    public string Path { get; }
    public bool IsCompressed { get; }
    public IReadOnlyList<ArchiveEntry> Entries { get; }

    public byte[] Read(ArchiveEntry p_Entry)
    {
        var (s_File, s_Base) = m_Data.Value;
        var s_Data = new byte[p_Entry.Size];
        for (var s_Read = 0; s_Read < s_Data.Length;)
        {
            var s_Part = RandomAccess.Read(s_File.SafeFileHandle, s_Data.AsSpan(s_Read), s_Base + p_Entry.Offset + s_Read);
            if (s_Part == 0)
                throw new EndOfStreamException($"{Path} ends before {p_Entry.Name} does.");
            s_Read += s_Part;
        }

        return s_Data;
    }

    public void Dispose()
    {
        if (m_Data.IsValueCreated)
            m_Data.Value.File.Dispose();
    }

    private (FileStream File, long Base) Open(string p_ScratchFolder)
    {
        var s_File = File.OpenRead(Path);
        if (!IsCompressed)
            return (s_File, m_Payload);

        using (s_File)
        {
            s_File.Position = m_Payload;
            Directory.CreateDirectory(p_ScratchFolder);
            var s_Scratch = System.IO.Path.Combine(p_ScratchFolder, System.IO.Path.GetRandomFileName());
            var s_Unpacked = new FileStream(s_Scratch, new FileStreamOptions
            {
                Mode = FileMode.CreateNew, Access = FileAccess.ReadWrite, Share = FileShare.None, Options = FileOptions.DeleteOnClose, BufferSize = 1 << 20,
            });
            // Elsewhere .NET deletes the file itself, which it does not when the process ends first. An open file works without its name.
            if (!OperatingSystem.IsWindows())
                File.Delete(s_Scratch);
            using var s_Gzip = new GZipStream(s_File, CompressionMode.Decompress);
            s_Gzip.CopyTo(s_Unpacked, 1 << 20);
            s_Unpacked.Flush();
            return (s_Unpacked, 0);
        }
    }

    private static string ReadString(ReadOnlySpan<byte> p_Strings, uint p_Offset)
    {
        var s_Rest = p_Strings[(int)p_Offset..];
        return Encoding.Latin1.GetString(s_Rest[..s_Rest.IndexOf((byte)0)]);
    }
}

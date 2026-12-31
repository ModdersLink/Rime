using RimeLib.Frostbite.Codec;
using RimeLib.Frostbite.Core;
using RimeLib.IO;

namespace RimeLib.Content.Frostbite2016_4.Frostbite.Cas;

/// <summary>What was stored in a cas file: its place, and the hash of the bytes there.</summary>
public readonly record struct StoredData(CasFileId File, uint Offset, uint Size, Sha1 Hash);

/// <summary>
/// Writes new cas files of an install package. A cas file is nothing but the data, one after the other; the same data is stored
/// only once.
/// </summary>
/// <param name="p_Folder">The folder of the package's cas files.</param>
/// <param name="p_First">The first file to write; the next ones count on from it.</param>
/// <param name="p_MaxSize">Where to start another file. Games have files of up to 1 GiB, but Battlefield 2042 only of 256 MiB.</param>
public sealed class CasWriter(string p_Folder, CasFileId p_First, long p_MaxSize = CasWriter.DefaultMaxSize) : IDisposable
{
    public const long DefaultMaxSize = 0x10000000;

    private readonly Dictionary<Sha1, StoredData> m_Stored = new();
    private readonly List<CasFileId> m_Files = [];
    private FileStream? m_File;

    /// <summary>The files written so far.</summary>
    public IReadOnlyList<CasFileId> Files => m_Files;

    /// <summary>Stores data in codec blocks, as everything but the manifests of bundles is.</summary>
    /// <param name="p_Method">None by default, which every game reads: newer ones have only Oodle's codecs besides it.</param>
    public StoredData AddPacked(ReadOnlySpan<byte> p_Data, CodecMethod p_Method = CodecMethod.None)
    {
        var s_Stream = new MemoryStream();
        using (var s_Writer = new CodecRimeWriter(s_Stream, new CodecSettings { Method = p_Method }))
            s_Writer.Write(p_Data.ToArray());
        return Add(s_Stream.ToArray());
    }

    /// <summary>Stores data as it is.</summary>
    public StoredData Add(byte[] p_Data)
    {
        var s_Hash = Sha1.FromData(p_Data);
        if (m_Stored.TryGetValue(s_Hash, out var s_Stored))
            return s_Stored;

        if (m_File == null || m_File.Position > 0 && m_File.Position + p_Data.Length > p_MaxSize)
            StartFile();

        s_Stored = new StoredData(m_Files[^1], (uint)m_File!.Position, (uint)p_Data.Length, s_Hash);
        m_File.Write(p_Data);
        m_Stored.Add(s_Hash, s_Stored);
        return s_Stored;
    }

    private void StartFile()
    {
        m_File?.Dispose();
        m_File = null;

        var s_Number = p_First.Number + m_Files.Count;
        if (s_Number > byte.MaxValue)
            throw new InvalidOperationException($"The install package in '{p_Folder}' can't have more than {byte.MaxValue} cas files.");

        var s_File = p_First with { Number = (byte)s_Number };
        Directory.CreateDirectory(p_Folder);
        m_File = new FileStream(Path.Join(p_Folder, s_File.FileName), FileMode.CreateNew, FileAccess.Write);
        m_Files.Add(s_File);
    }

    public void Dispose() => m_File?.Dispose();
}

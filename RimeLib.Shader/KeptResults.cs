using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Security.Cryptography;
using System.Text;
using Microsoft.Win32.SafeHandles;

namespace RimeLib.Shader;

/// <summary>
/// Results of slow calculations that depend on nothing but what they are given, kept on disk across runs: compiling and
/// checking the same few thousand shaders is most of a level's build. A result is found by the hash of its inputs, in a
/// file named by the build of the code that made it, so other code never reads it.
/// </summary>
public sealed class KeptResults : IDisposable
{
    private const int c_KeySize = 20;
    private const int c_HeaderSize = c_KeySize + sizeof(int) + c_CheckSize;
    private const int c_CheckSize = 4;

    /// <summary>A file grown past this is begun anew.</summary>
    private const long c_MaxSize = 1L << 30;

    /// <summary>A file of code that has not run for this long is removed.</summary>
    private static readonly TimeSpan s_Unused = TimeSpan.FromDays(14);

    /// <summary>How many files of a kind are kept, the code's own one of them.</summary>
    private const int c_MaxFiles = 3;

    /// <summary>Where results are kept, null for nowhere: RIME_CACHE sets another directory, or "off".</summary>
    private static readonly string? s_Directory = Environment.GetEnvironmentVariable("RIME_CACHE") switch
    {
        null or "" => Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Rime", "cache"),
        "off" => null,
        var s_Path => s_Path,
    };

    private readonly string m_Kind;
    private readonly Assembly m_Code;
    private readonly string? m_Directory;
    private readonly object m_Lock = new();
    private readonly Dictionary<string, (long Offset, int Length, uint Check)> m_Entries = new(StringComparer.Ordinal);
    private SafeFileHandle? m_File;
    private bool m_Opened;
    private bool m_Writes;
    private long m_End;

    /// <param name="p_Kind">The file's name.</param>
    /// <param name="p_Code">A type of the code making the results: its assembly and every one of Rime's that it uses are what the results are kept for.</param>
    public KeptResults(string p_Kind, Type p_Code) : this(p_Kind, p_Code, s_Directory) { }

    /// <param name="p_Directory">Where to keep them; null for nowhere.</param>
    public KeptResults(string p_Kind, Type p_Code, string? p_Directory)
    {
        m_Kind = p_Kind;
        m_Code = p_Code.Assembly;
        m_Directory = p_Directory;
    }

    public void Dispose() => m_File?.Dispose();

    /// <summary>The kept result for the inputs, or the one made now, which is kept.</summary>
    public byte[] Get(byte[] p_Inputs, Func<byte[]> p_Make)
    {
        var s_Key = Convert.ToHexString(SHA1.HashData(p_Inputs));
        if (Read(s_Key) is { } s_Kept)
            return s_Kept;

        var s_Made = p_Make();
        Write(s_Key, s_Made);
        return s_Made;
    }

    /// <summary>The inputs of a result, written one after the other.</summary>
    public static byte[] Inputs(Action<BinaryWriter> p_Write)
    {
        using var s_Stream = new MemoryStream();
        using (var s_Writer = new BinaryWriter(s_Stream, Encoding.UTF8, true))
            p_Write(s_Writer);
        return s_Stream.ToArray();
    }

    /// <summary>
    /// The game types that code of an engine works with, as an input of what it makes: games of one engine number enums
    /// differently. Empty for code that uses none.
    /// </summary>
    public static string TypesOf(object p_Code) => p_Code is IGameInterface s_Code ? TypesOf(s_Code.UsedTypes) : "";

    /// <summary>A game's types and their build.</summary>
    public static string TypesOf(Assembly p_Types) => $"{p_Types.GetName().Name} {p_Types.ManifestModule.ModuleVersionId}";

    private byte[]? Read(string p_Key)
    {
        SafeFileHandle s_File;
        (long Offset, int Length, uint Check) s_Entry;
        lock (m_Lock)
        {
            if (!Open() || !m_Entries.TryGetValue(p_Key, out s_Entry))
                return null;
            s_File = m_File!;
        }

        var s_Data = new byte[s_Entry.Length];
        return ReadAt(s_File, s_Data, s_Entry.Offset) && CheckOf(s_Data) == s_Entry.Check ? s_Data : null;
    }

    private void Write(string p_Key, byte[] p_Data)
    {
        lock (m_Lock)
        {
            if (!Open() || !m_Writes || m_Entries.ContainsKey(p_Key))
                return;

            var s_Check = CheckOf(p_Data);
            var s_Entry = new byte[c_HeaderSize + p_Data.Length];
            Convert.FromHexString(p_Key).CopyTo(s_Entry, 0);
            BitConverter.TryWriteBytes(s_Entry.AsSpan(c_KeySize), p_Data.Length);
            BitConverter.TryWriteBytes(s_Entry.AsSpan(c_KeySize + sizeof(int)), s_Check);
            p_Data.CopyTo(s_Entry, c_HeaderSize);
            try
            {
                RandomAccess.Write(m_File!, s_Entry, m_End);
            }
            catch (IOException)
            {
                // No room, say: what is kept already still reads.
                m_Writes = false;
                return;
            }

            m_Entries[p_Key] = (m_End + c_HeaderSize, p_Data.Length, s_Check);
            m_End += s_Entry.Length;
        }
    }

    /// <summary>Opens the file the first time, reading what it holds; false where nothing is kept.</summary>
    private bool Open()
    {
        if (m_Opened || m_Directory == null)
            return m_File != null;

        m_Opened = true;
        var s_Path = Path.Combine(m_Directory, $"{m_Kind}-{VersionOf(m_Code)}.kept");
        try
        {
            Directory.CreateDirectory(m_Directory);
            RemoveUnused(s_Path);
            try
            {
                m_File = File.OpenHandle(s_Path, FileMode.OpenOrCreate, FileAccess.ReadWrite, FileShare.Read);
                m_Writes = true;
                File.SetLastWriteTimeUtc(m_File, DateTime.UtcNow);
                if (RandomAccess.GetLength(m_File) > c_MaxSize)
                    RandomAccess.SetLength(m_File, 0);
            }
            catch (IOException) when (File.Exists(s_Path))
            {
                // Another run is adding to it: this one only reads.
                m_File = File.OpenHandle(s_Path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
                m_Writes = false;
            }

            ReadEntries();
            return true;
        }
        catch (Exception s_Ex) when (s_Ex is IOException or UnauthorizedAccessException)
        {
            m_File?.Dispose();
            m_File = null;
            return false;
        }
    }

    /// <summary>Reads where each result is, up to one a stopped run left unfinished, which the next one written replaces.</summary>
    private void ReadEntries()
    {
        var s_Length = RandomAccess.GetLength(m_File!);
        var s_Header = new byte[c_HeaderSize];
        m_End = 0;
        while (m_End + c_HeaderSize <= s_Length && ReadAt(m_File!, s_Header, m_End))
        {
            var s_Size = BitConverter.ToInt32(s_Header, c_KeySize);
            if (s_Size < 0 || m_End + c_HeaderSize + s_Size > s_Length)
                break;

            m_Entries[Convert.ToHexString(s_Header, 0, c_KeySize)] = (m_End + c_HeaderSize, s_Size, BitConverter.ToUInt32(s_Header, c_KeySize + sizeof(int)));
            m_End += c_HeaderSize + s_Size;
        }
    }

    private static bool ReadAt(SafeFileHandle p_File, byte[] p_Into, long p_Offset)
    {
        for (var s_Read = 0; s_Read < p_Into.Length;)
        {
            var s_Count = RandomAccess.Read(p_File, p_Into.AsSpan(s_Read), p_Offset + s_Read);
            if (s_Count == 0)
                return false;
            s_Read += s_Count;
        }

        return true;
    }

    private static uint CheckOf(byte[] p_Data) => BitConverter.ToUInt32(SHA1.HashData(p_Data));

    private void RemoveUnused(string p_Current)
    {
        var s_Others = Directory.GetFiles(m_Directory!, $"{m_Kind}-*.kept").Where(p_F => !string.Equals(p_F, p_Current, StringComparison.OrdinalIgnoreCase))
            .OrderByDescending(File.GetLastWriteTimeUtc).ToList();
        foreach (var (s_Index, s_File) in s_Others.Index())
        {
            if (s_Index < c_MaxFiles - 1 && DateTime.UtcNow - File.GetLastWriteTimeUtc(s_File) < s_Unused)
                continue;

            try
            {
                File.Delete(s_File);
            }
            catch (Exception s_Ex) when (s_Ex is IOException or UnauthorizedAccessException)
            {
                // In use after all.
            }
        }
    }

    /// <summary>The builds of an assembly and of Rime's own it uses, directly or not, and of the shader compiler.</summary>
    private static string VersionOf(Assembly p_Assembly)
    {
        var s_Builds = new SortedDictionary<string, Guid>(StringComparer.Ordinal);
        var s_Left = new Stack<Assembly>([p_Assembly]);
        while (s_Left.TryPop(out var s_Assembly))
        {
            if (!s_Builds.TryAdd(s_Assembly.GetName().Name!, s_Assembly.ManifestModule.ModuleVersionId))
                continue;
            foreach (var s_Used in s_Assembly.GetReferencedAssemblies().Where(p_R => p_R.Name!.StartsWith("RimeLib", StringComparison.Ordinal)))
                s_Left.Push(Assembly.Load(s_Used));
        }

        var s_Text = string.Join("\n", s_Builds.Select(p_B => $"{p_B.Key} {p_B.Value}"))
            + "\n" + (Compilation.HlslCompiler.IsAvailable(out _) ? Compilation.HlslCompiler.Version : "");
        return Convert.ToHexString(SHA1.HashData(Encoding.UTF8.GetBytes(s_Text)))[..12].ToLowerInvariant();
    }
}

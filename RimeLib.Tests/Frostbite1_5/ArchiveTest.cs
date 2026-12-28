using System;
using System.Buffers.Binary;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Text;
using RimeLib.Content.Frostbite1_5;
using Xunit;

namespace RimeLib.Tests.Frostbite1_5;

public class ArchiveTest
{
    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void ReadsEntriesInAnyOrder(bool p_Compressed)
    {
        var s_Folder = Directory.CreateTempSubdirectory("rime_fbrb_");
        try
        {
            var s_Path = Path.Combine(s_Folder.FullName, "level-00.fbrb");
            File.WriteAllBytes(s_Path, Build(p_Compressed, ("levels/a.dbx", Archive.NoResource, true, "first"), ("levels/a.res", "ITexture", true, "second"), ("levels/b", "ITexture", false, "")));

            using var s_Archive = new Archive(s_Path, s_Folder.FullName);
            Assert.Equal(p_Compressed, s_Archive.IsCompressed);
            Assert.Equal(["levels/a.dbx", "levels/a.res", "levels/b"], s_Archive.Entries.Select(p_E => p_E.Name));
            Assert.Equal([Archive.NoResource, "ITexture", "ITexture"], s_Archive.Entries.Select(p_E => p_E.Type));
            Assert.Equal([true, true, false], s_Archive.Entries.Select(p_E => p_E.IsLive));
            Assert.Equal("second", Encoding.ASCII.GetString(s_Archive.Read(s_Archive.Entries[1])));
            Assert.Equal("first", Encoding.ASCII.GetString(s_Archive.Read(s_Archive.Entries[0])));
            // A process that is killed leaves nothing behind.
            if (!OperatingSystem.IsWindows())
                Assert.Equal([s_Path], Directory.GetFiles(s_Folder.FullName));
        }
        finally
        {
            s_Folder.Delete(true);
        }
    }

    [Fact]
    public void ManifestListsTheArchivesOfALevel()
    {
        var s_Sources = PackageManifest.Read([
            "BundleSource game:Levels/MP_006CQ/Level-00.fbrb", "BundleTarget package:Levels/MP_006CQ/Level-00.fbrb", "BundleTarget game:Levels/MP_006/Shared-00.fbrb",
            "BundleSource game:Sound/Level.txt", "BundleTarget package:Sound/Level.txt"
        ]);

        var s_Level = Assert.Single(s_Sources);
        Assert.Equal("win32/levels/mp_006cq/level", s_Level.Key);
        Assert.Equal(["package/levels/mp_006cq/level-00.fbrb", "dist/win32/levels/mp_006/shared-00.fbrb"], s_Level.Value);
    }

    private static byte[] Build(bool p_Compressed, params (string Name, string Type, bool IsLive, string Data)[] p_Entries)
    {
        var (s_Strings, s_Records, s_Payload) = (new MemoryStream(), new MemoryStream(), new MemoryStream());
        foreach (var (s_Name, s_Type, s_IsLive, s_Data) in p_Entries)
        {
            var s_NameOffset = Text(s_Strings, s_Name);
            var s_TypeOffset = Text(s_Strings, s_Type);
            foreach (var s_Value in new[] { s_NameOffset, s_IsLive ? 0x10000 : 0, (int)s_Payload.Length, s_Data.Length, s_Data.Length, s_TypeOffset })
                Number(s_Records, s_Value);
            s_Payload.Write(Encoding.ASCII.GetBytes(s_Data));
        }

        var s_Index = new MemoryStream();
        Number(s_Index, 2);
        Number(s_Index, (int)s_Strings.Length);
        s_Index.Write(s_Strings.ToArray());
        Number(s_Index, p_Entries.Length);
        s_Index.Write(s_Records.ToArray());
        s_Index.WriteByte(p_Compressed ? (byte)1 : (byte)0);
        Number(s_Index, (int)s_Payload.Length);

        var s_File = new MemoryStream();
        s_File.Write("FbRB"u8);
        var s_Packed = Gzip(s_Index.ToArray());
        Number(s_File, s_Packed.Length);
        s_File.Write(s_Packed);
        s_File.Write(p_Compressed ? Gzip(s_Payload.ToArray()) : s_Payload.ToArray());
        return s_File.ToArray();
    }

    private static int Text(MemoryStream p_Stream, string p_Text)
    {
        var s_Offset = (int)p_Stream.Length;
        p_Stream.Write(Encoding.ASCII.GetBytes(p_Text + '\0'));
        return s_Offset;
    }

    private static void Number(MemoryStream p_Stream, int p_Value)
    {
        Span<byte> s_Bytes = stackalloc byte[4];
        BinaryPrimitives.WriteInt32BigEndian(s_Bytes, p_Value);
        p_Stream.Write(s_Bytes);
    }

    private static byte[] Gzip(byte[] p_Data)
    {
        var s_Packed = new MemoryStream();
        using (var s_Gzip = new GZipStream(s_Packed, CompressionMode.Compress))
            s_Gzip.Write(p_Data);
        return s_Packed.ToArray();
    }
}

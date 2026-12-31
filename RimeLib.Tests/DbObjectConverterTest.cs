using System;
using System.IO;
using System.Linq;
using System.Text;
using Newtonsoft.Json;
using RimeLib.Frostbite.Core;
using RimeLib.Frostbite.Db;
using RimeLib.Frostbite.Fs;
using RimeLib.IO;
using Xunit;

namespace RimeLib.Tests;

/// <summary>Files the way the game has them, with a header and maybe obfuscated. They are made here, as there is no game data in the repo.</summary>
public class DbObjectConverterTest
{
    private static readonly byte[] s_Key = Enumerable.Range(1, 0x101).Select(p_I => (byte)(p_I * 7)).ToArray();

    private static byte[] WriteFile(byte[] p_Data, bool p_Obfuscated)
    {
        var s_Stream = new MemoryStream();
        using (var s_Writer = new RimeWriter(s_Stream))
            new FileObfuscation { XorKey = p_Obfuscated ? s_Key : null }.WriteData(s_Writer, p_Data);
        return s_Stream.ToArray();
    }

    [Theory]
    [InlineData(0)]
    [InlineData(300)]
    public void AScrambledFile_ReadsAsItWas(int p_Added)
    {
        var s_Data = Enumerable.Range(0, 1000).Select(p_I => (byte)(p_I * p_I)).ToArray();
        var s_File = WriteFile(s_Data, false);

        // Every byte with the scrambled one before it, its position and the first byte
        const byte c_First = 0xE1;
        var s_Scrambled = new byte[s_File.Length];
        for (var i = 0; i < s_File.Length; ++i)
            s_Scrambled[i] = (byte)(s_File[i] ^ (i == 0 ? c_First : (byte)((s_Scrambled[i - 1] ^ c_First) - (i - 1))));

        Assert.Equal(c_First, s_Scrambled[0]);

        var s_Trailer = "@e!adnXd$^!rfOsrDyIrI!xVgHeA!6Vc"u8.ToArray();
        s_Scrambled = [.. s_Scrambled, .. new byte[p_Added], .. BitConverter.GetBytes(p_Added + sizeof(int) + s_Trailer.Length), .. s_Trailer];

        FileObfuscation.Deserialize(new RimeReader(new MemoryStream(s_Scrambled)), out var s_Reader, out _);

        Assert.Equal(s_Data, s_Reader.ReadBytes((int)(s_Reader.Length - s_Reader.Position)));
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void TableOfContents_ReadsAsItWasWritten(bool p_Obfuscated)
    {
        var s_Bundle = new DbObject();
        s_Bundle.AddElement(new DbObjectElement("id", "Win32/Levels/MP_Subway/MP_Subway"));
        s_Bundle.AddElement(new DbObjectElement("offset", 5_000_000_000L));
        s_Bundle.AddElement(new DbObjectElement("size", 1234));

        var s_Bundles = new DbObject();
        s_Bundles.AddElement(new DbObjectElement(s_Bundle));

        var s_Content = new DbObject();
        s_Content.AddElement(new DbObjectElement("bundles", s_Bundles, true));
        s_Content.AddElement(new DbObjectElement("cas", true));
        s_Content.AddElement(new DbObjectElement("sha1", new Sha1(Enumerable.Range(0, 20).Select(p_I => (byte)p_I).ToArray())));

        var s_Toc = new DbObject();
        s_Toc.AddElement(new DbObjectElement(s_Content));

        var s_File = WriteFile(s_Toc.Serialize(), p_Obfuscated);
        Assert.Equal(!p_Obfuscated, s_File.AsSpan().IndexOf("MP_Subway"u8) >= 0);

        using var s_Reader = new RimeReader(new MemoryStream(s_File));
        FileObfuscation.Deserialize(s_Reader, out var s_FixedReader, out _);
        var s_Read = new DbObject(s_FixedReader);

        Assert.Equal(s_Toc.Serialize(), s_Read.Serialize());
        Assert.Contains("Win32/Levels/MP_Subway/MP_Subway", JsonConvert.SerializeObject(s_Read, Formatting.Indented));

        var s_ReadContent = (DbObject)s_Read[0].Value;
        var s_ReadBundle = (DbObject)((DbObject)s_ReadContent["bundles"].Value)[0].Value;
        Assert.Equal("Win32/Levels/MP_Subway/MP_Subway", s_ReadBundle["id"].Value);
        Assert.Equal(5_000_000_000L, s_ReadBundle["offset"].Value);
        Assert.Equal(1234, s_ReadBundle["size"].Value);
        Assert.Equal(true, s_ReadContent["cas"].Value);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void Data_IsDeobfuscated(bool p_Obfuscated)
    {
        // Longer than the key, which repeats
        var s_Data = Encoding.ASCII.GetBytes(string.Concat(Enumerable.Range(0, 200).Select(p_I => $"line {p_I}\n")));

        using var s_Reader = new RimeReader(new MemoryStream(WriteFile(s_Data, p_Obfuscated)));
        FileObfuscation.Deserialize(s_Reader, out var s_FixedReader, out _);

        Assert.Equal(s_Data, s_FixedReader.ReadBytes(s_Data.Length));
    }

    [Fact]
    public void DataWithoutHeader_IsOnlyReadWhereAllowed()
    {
        var s_Data = Encoding.ASCII.GetBytes("no header");

        Assert.Throws<InvalidDataException>(() => FileObfuscation.Deserialize(new RimeReader(new MemoryStream(s_Data)), out _, out _));

        FileObfuscation.Deserialize(new RimeReader(new MemoryStream(s_Data)), out var s_Reader, out _, true);
        Assert.Equal(s_Data, s_Reader.ReadBytes(s_Data.Length));
    }
}

using System;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using RimeLib.Frostbite.Fs;
using RimeLib.IO;
using RimeLib.Utils;
using Xunit;

namespace RimeLib.Tests.IO;

public sealed class FileSigningTest
{
    private static readonly byte[] s_Data = Enumerable.Range(0, 5000).Select(p_I => (byte)p_I).ToArray();

    private static byte[] Blob(RSA p_Key, bool p_Private)
    {
        Assert.True(CryptUtils.ToBCryptBlob(p_Key.ExportParameters(p_Private)).Serialize(out var s_Blob));
        return s_Blob;
    }

    private static RSAParameters Read(byte[] p_Blob) => CryptUtils.ToRsaParams(new RimeReader(new MemoryStream(p_Blob)));

    [Fact]
    public void SignedFile_ValidatesWithThePublicKey_AndOnlyUnchanged()
    {
        using var s_Key = RSA.Create(2048);
        using var s_Stream = new MemoryStream();
        using var s_Writer = new RimeWriter(s_Stream);
        FileObfuscation.Serialize(s_Writer, s_Data, Read(Blob(s_Key, true)));

        FileObfuscation.Deserialize(new RimeReader(new MemoryStream(s_Stream.ToArray())), out var s_Reader, out var s_File);
        var s_Read = s_Reader.ReadBytes(s_Data.Length);
        Assert.Equal(s_Data, s_Read);

        var s_Public = Read(Blob(s_Key, false));
        Assert.Null(s_Public.D);
        Assert.True(s_File.ValidateData(s_Read, s_Public));

        s_Read[100] ^= 1;
        Assert.False(s_File.ValidateData(s_Read, s_Public));
    }

    /// <summary>A private value starts with a zero byte in one of 256 keys, and has to keep its length.</summary>
    [Fact]
    public void PrivateKey_KeepsLeadingZeros()
    {
        for (var i = 0; i < 5000; ++i)
        {
            using var s_Key = RSA.Create(1024);
            var s_Expected = s_Key.ExportParameters(true);
            if (s_Expected.DP![0] != 0 && s_Expected.DQ![0] != 0 && s_Expected.InverseQ![0] != 0)
                continue;

            var s_Actual = Read(Blob(s_Key, true));
            Assert.Equal(s_Expected.DP, s_Actual.DP);
            Assert.Equal(s_Expected.DQ, s_Actual.DQ);
            Assert.Equal(s_Expected.InverseQ, s_Actual.InverseQ);
            Assert.Equal(s_Expected.Modulus!.Length, s_Actual.D!.Length);

            using var s_Imported = RSA.Create(s_Actual);
            var s_Signature = s_Imported.SignData(s_Data, HashAlgorithmName.SHA256, RSASignaturePadding.Pkcs1);
            Assert.True(s_Key.VerifyData(s_Data, s_Signature, HashAlgorithmName.SHA256, RSASignaturePadding.Pkcs1));
            return;
        }

        Assert.Fail("No key with a leading zero was made.");
    }
}

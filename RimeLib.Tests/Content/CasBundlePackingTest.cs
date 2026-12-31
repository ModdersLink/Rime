using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using RimeLib.Content.Building;
using RimeLib.Content.Frostbite;
using RimeLib.Content.Frostbite2_0.Building;
using RimeLib.Content.Frostbite2_0.Frostbite.Bundles;
using RimeLib.Content.Frostbite2_0.Mounting;
using RimeLib.Content.Mounting;
using RimeLib.Frostbite;
using RimeLib.Frostbite.Codec;
using RimeLib.Frostbite.Core;
using RimeLib.Frostbite.Db;
using RimeLib.IO;
using Xunit;

namespace RimeLib.Tests.Content;

/// <summary>The engines share the classes of mounted content, but pack its blocks differently.</summary>
public class CasBundlePackingTest
{
    private static readonly byte[] s_Data = Enumerable.Range(0, 100_000).Select(p_I => (byte)(p_I / 100)).ToArray();

    [Fact]
    public void ALaterEnginesResource_IsPackedAgain()
    {
        var s_Stream = new MemoryStream();
        using (var s_Writer = new CodecRimeWriter(s_Stream, new CodecSettings { Method = CodecMethod.Zlib }))
            s_Writer.Write(s_Data);

        var s_Packed = s_Stream.ToArray();
        var s_Resource = InFrostbite2(new RimeLib.Content.Frostbite2013_2.Mounting.InlineReadable(s_Packed, Sha1.FromData(s_Packed), true));

        Assert.Equal(s_Data.Length, s_Resource.OriginalSize);
        Assert.Equal(s_Data, Unpacked(s_Resource.InlineData!));
    }

    [Fact]
    public void ItsOwnResource_IsKeptAsStored()
    {
        // A resource of Frostbite 2 as a cas bundle holds it, from one in memory.
        var s_Packed = InFrostbite2(new InlineReadable(s_Data, Sha1.FromData(s_Data), false), p_InMemory: true).InlineData!;
        var s_Resource = InFrostbite2(new InlineReadable(s_Packed, Sha1.FromData(s_Packed), true));

        Assert.Equal(s_Packed, s_Resource.InlineData);
        Assert.Equal(s_Data, Unpacked(s_Resource.InlineData!));
    }

    private static CasBundle.Resource InFrostbite2(IReadableObjectWithHash p_Readable, bool p_InMemory = false)
    {
        IResourceObject s_Resource = p_InMemory
            ? new MemoryResource("a/resource", p_Readable.ReadAll(), ResourceType.DxTexture, null)
            : new ResourceVariant(p_Readable, ResourceType.DxTexture, null, "sb", "bundle");
        var s_Bundle = BundleBuilder.Create("bundle").WithResource("a/resource", s_Resource).Build();
        var s_Builder = new CasBundleManifestBuilder(s_Bundle, null, new Dictionary<IReadableObject, CasBundleManifestBuilder.StoredFrame>());
        return DbObjectConverter.FromDbObject<CasBundle>(s_Builder.GetDbObject()).ResourceEntries.Single();
    }

    private static byte[] Unpacked(byte[] p_Data)
    {
        using var s_Reader = new ZlibRimeReader(new RimeReader(new MemoryStream(p_Data)));
        return s_Reader.ReadBytes((int)s_Reader.Length);
    }
}

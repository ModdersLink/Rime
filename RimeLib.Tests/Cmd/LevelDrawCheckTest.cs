using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using RimeLib.Cmd;
using RimeLib.Content.Frostbite2_0.Mounting;
using RimeLib.Content.Mounting;
using RimeLib.Frostbite;
using RimeLib.Frostbite.Core;
using RimeLib.IO;
using RimeLib.Serialization;
using RimeLib.Serialization.Frostbite2_0;
using RimeLib.Texture.Images;
using RimeLib.Toolkit.Authoring;
using fb;
using Xunit;

namespace RimeLib.Tests.Cmd;

/// <summary>What <see cref="LevelDrawCheck"/> finds wrong with the light of small levels, and takes for a table of colours, and how a texture's chunk is written.</summary>
public class LevelDrawCheckTest
{
    private static readonly ImportedExposure s_Source = new(0.08f, 0.1f, 6, 0.5f, new Vector3(0.1f, 0.2f, 0.3f));

    /// <summary>Loads the textures of the engine, which the check asks for by the engine.</summary>
    static LevelDrawCheckTest() =>
        System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(RimeLib.Texture.Frostbite2_0.TextureCodec).TypeHandle);

    private static List<string> Faults(float p_MiddleGray, ImportedExposure? p_Source)
    {
        DataContainer[] s_Components =
        [
            new OutdoorLightComponentData(),
            new TonemapComponentData { MiddleGray = p_MiddleGray, MinExposure = 0.1f, MaxExposure = 6, ExposureAdjustTime = 0.5f, BloomScale = new Vec3 { x = 0.1f, y = 0.2f, z = 0.3f } },
        ];
        foreach (var s_Component in s_Components)
            s_Component.InstanceId = new DataContainerId.Guid(new GUID(Guid.NewGuid()));
        var s_Environment = new EbxTypeLibrary().CreatePartition("levels/a/ve", new GUID(Guid.NewGuid()), ((DataContainerId.Guid)s_Components[0].InstanceId).Id, s_Components);
        var s_Game = LevelPortReaderTest.Stub.Of<IEngineMounter>((p_Method, _) => p_Method.Name == nameof(IEngineMounter.GetEngineType) ? EngineType.Frostbite2_0 : null);
        return new LevelDrawCheck(s_Game).Faults([new LevelCheck.Bundle("a", [s_Environment], new Dictionary<string, Func<(byte[], byte[]?)>>())], _ => null, p_Source).ToList();
    }

    [Fact]
    public void AnExposureThatIsNotTheSourcesIsAFault()
    {
        Assert.Empty(Faults(0.08f, s_Source));
        Assert.Empty(Faults(0.22f, null));
        Assert.StartsWith("EXPOSURE", Assert.Single(Faults(0.22f, s_Source)));
    }

    private const int c_Size = 4;

    /// <summary>A table that leaves each colour as it is, but for those that run from bright to dark.</summary>
    private static TextureImage Table(params int[] p_Reversed)
    {
        var s_Data = new byte[c_Size * c_Size * c_Size * 4];
        for (var i = 0; i < s_Data.Length / 4; ++i)
        {
            int[] s_Place = [i % c_Size, i / c_Size % c_Size, i / c_Size / c_Size];
            for (var c = 0; c < 3; ++c)
                s_Data[4 * i + c] = (byte)(255 / (c_Size - 1) * (p_Reversed.Contains(c) ? c_Size - 1 - s_Place[c] : s_Place[c]));
            s_Data[4 * i + 3] = 255;
        }

        return new TextureImage { Kind = TextureKind.Texture3D, Format = TexturePixelFormat.Argb8888, Width = c_Size, Height = c_Size, Depth = c_Size, MipCount = 1, Data = s_Data };
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false, 0)]
    [InlineData(false, 1)]
    [InlineData(false, 2)]
    [InlineData(false, 0, 1, 2)]
    public void EachColourRunsFromDarkToBright(bool p_Runs, params int[] p_Reversed) => Assert.Equal(p_Runs, LevelDrawCheck.RunsDarkToBright(Table(p_Reversed)));

    /// <summary>Each of the three by itself, on one line in the middle that the corners say nothing about.</summary>
    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(2)]
    public void EachColourRisesAllTheWay(int p_Colour)
    {
        var s_Table = Table();
        Assert.Equal(0, LevelDrawCheck.Fall(s_Table));

        int[] s_Steps = [4, 4 * c_Size, 4 * c_Size * c_Size];
        var s_Line = s_Steps[(p_Colour + 1) % 3] + 2 * s_Steps[(p_Colour + 2) % 3] + p_Colour;
        (s_Table.Data[s_Line + s_Steps[p_Colour]], s_Table.Data[s_Line + 2 * s_Steps[p_Colour]]) = (250, 6);
        Assert.True(LevelDrawCheck.RunsDarkToBright(s_Table));
        Assert.Equal(244, LevelDrawCheck.Fall(s_Table));
        Assert.True(LevelDrawCheck.Fall(s_Table) > LevelDrawCheck.MostFall);
    }

    /// <summary>The engine mixes up the slices of a volume whose chunk does not name its first mip.</summary>
    [Theory]
    [InlineData(0)]
    [InlineData(2)]
    public void ATexturesChunkNamesItsFirstMip(int p_First)
    {
        System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(EngineMounter).TypeHandle);
        var s_Table = Table();
        s_Table.MipBaseIndex = p_First;
        var s_Chunk = MountedTextures.Chunk(EngineType.Frostbite2_0, s_Table, new SpooledBytes(s_Table.Data), "yard/colours");
        Assert.Equal(p_First, MountedTextures.FirstMip(s_Chunk));
        Assert.Equal((int)RimeLib.Frostbite.Utils.HashQuick("yard/colours"), s_Chunk.GetAssetNameHash());
    }

    [Theory]
    [InlineData(TextureKind.Texture2D, 0, null, true)]
    [InlineData(TextureKind.Texture2D, 0, 0, true)]
    [InlineData(TextureKind.Texture2D, 2, null, false)]
    [InlineData(TextureKind.Texture3D, 0, null, false)]
    [InlineData(TextureKind.Cube, 0, null, false)]
    [InlineData(TextureKind.Texture3D, 0, 0, true)]
    public void OnlyAFlatTextureCanLeaveOutItsFirstMip(TextureKind p_Kind, int p_First, int? p_Named, bool p_Goes) =>
        Assert.Equal(p_Goes, LevelDrawCheck.IsFirstMip(new TextureImage { Kind = p_Kind, MipBaseIndex = p_First }, p_Named));
}

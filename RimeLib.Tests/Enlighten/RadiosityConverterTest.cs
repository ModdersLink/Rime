using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Rime.Serialization.Types;
using RimeLib.Enlighten.Frostbite2013_2;
using RimeLib.Enlighten.Frostbite2013_2.Frostbite;
using RimeLib.Enlighten.Frostbite2_0;
using Xunit;

namespace RimeLib.Tests.Enlighten;

/// <summary>Live radiosity from Frostbite 2013.2's Enlighten to Frostbite 2's: the same light, packed as the older solver reads it.</summary>
public class RadiosityConverterTest
{
    private static readonly byte[] s_Guid = [0, 0, 0, 0, 0, 0, 0, 0, 5, 0, 0, 0, 0, 0, 0, 0];

    private static byte[] Bytes(Action<BinaryWriter> p_Write)
    {
        var s_Stream = new MemoryStream();
        using (var s_Writer = new BinaryWriter(s_Stream))
            p_Write(s_Writer);
        return s_Stream.ToArray();
    }

    private static void Align(BinaryWriter p_Writer, int p_To = 16) => p_Writer.Write(new byte[(p_To - p_Writer.BaseStream.Position % p_To) % p_To]);

    /// <summary>A system four by two pixels with one bucket of five pixels, two quads and three points of two systems.</summary>
    private static byte[] Radiosity() => Bytes(p_Writer =>
    {
        foreach (var s_Value in new[] { 0x47534547, 30, 1, 2 })
            p_Writer.Write(s_Value);
        foreach (var s_Value in new ushort[] { 4, 2, 5, 2 })
            p_Writer.Write(s_Value);
        p_Writer.Write(5);
        p_Writer.Write(2);

        // The bucket: its data comes after the GUIDs, a number per system and the neighbours.
        foreach (var s_Value in new ushort[] { 5, 2, 3, 1, 2, 0 })
            p_Writer.Write(s_Value);
        p_Writer.Write(112 - 32);
        p_Writer.Write(s_Guid);
        p_Writer.Write(s_Guid);
        p_Writer.Write(230);
        p_Writer.Write(488);
        Align(p_Writer);
        p_Writer.Write(new byte[] { 0xAB, 0xCD });
        Align(p_Writer);

        foreach (var s_Value in new ushort[] { 1000, 2000, 65535, 7, 8, 9, 2, 1 })
            p_Writer.Write(s_Value);
        p_Writer.Write(new byte[] { 10, 11, 12, 20, 21, 22 });
        // Fifteen form factors, the first in the low half: 15, 0 and 3 for the first pixel.
        p_Writer.Write(new byte[] { 0x0F, 0xF3, 0, 0, 0, 0, 0, });
        Align(p_Writer, 4);
        foreach (var s_Value in new ushort[] { 2, 3, 2, 3, 1, 0, 0, 1, 1, 1 })
            p_Writer.Write(s_Value);
        p_Writer.Write(0x11223344);
        p_Writer.Write(0x55667788);
    });

    [Fact]
    public void RadiosityKeepsItsWeightsInMultiplesOfSixteen()
    {
        var s_Data = RadiosityConverter.Radiosity(Radiosity(), out var s_Budget);

        Assert.Equal(16, s_Budget);
        Assert.Equal([0x47534547, 22, 1, 2, 4, 2, 5, 2], Enumerable.Range(0, 8).Select(i => BitConverter.ToInt32(s_Data, 4 * i)));
        Assert.Equal((5, 2, 16, 0), (BitConverter.ToUInt16(s_Data, 32), BitConverter.ToUInt16(s_Data, 34), BitConverter.ToInt32(s_Data, 36), BitConverter.ToInt32(s_Data, 40)));
        // Where its first pixel is, and that no bucket follows.
        Assert.Equal((2, 0, -1), (BitConverter.ToUInt16(s_Data, 48), BitConverter.ToUInt16(s_Data, 50), BitConverter.ToInt32(s_Data, 60)));
        // Two GUIDs, a number per pixel, then the neighbours without the numbers per system.
        Assert.Equal([0xAB, 0xCD], s_Data[(64 + 32 + 32)..(64 + 32 + 34)]);

        var s_At = 32 + BitConverter.ToInt32(s_Data, 44);
        Assert.Equal(0, s_At % 16);
        // The square of fifteen fifteenths, of none and of three, and nothing for the points added.
        Assert.Equal([254, 127, 132, 127], s_Data[s_At..(s_At + 4)]);
        Assert.All(s_Data[(s_At + 3)..(s_At + 16)], p_B => Assert.Equal(127, p_B));
        Assert.Equal(254, s_Data[s_At + 16]);

        s_At += 5 * 16;
        Assert.Equal([10, 11, 12, 0], s_Data[s_At..(s_At + 4)]);
        Assert.Equal([20, 21, 22, 0], s_Data[(s_At + 16)..(s_At + 20)]);
        s_At += 2 * 16;
        Assert.Equal((1000, 65535, 0), (BitConverter.ToUInt16(s_Data, s_At), BitConverter.ToUInt16(s_Data, s_At + 4), BitConverter.ToUInt16(s_Data, s_At + 6)));
        Assert.Equal((7, 9, 0), (BitConverter.ToUInt16(s_Data, s_At + 32), BitConverter.ToUInt16(s_Data, s_At + 36), BitConverter.ToUInt16(s_Data, s_At + 38)));
        s_At += 64 + 4 * 5;
        Assert.Equal([2, 3, 2, 3, 1, 0, 0, 1, 1, 1], Enumerable.Range(0, 10).Select(i => (int)BitConverter.ToUInt16(s_Data, s_At + 2 * i)));
        // All points belong to a system, or the solver would leave those added as they were.
        Assert.Equal((2, 14), (BitConverter.ToUInt16(s_Data, s_At + 20), BitConverter.ToUInt16(s_Data, s_At + 22)));
    }

    [Fact]
    public void ProbesSeeTheSkyInSphericalHarmonics()
    {
        var s_Factors = Enumerable.Range(1, 8).Select(i => (byte)i).ToArray();
        var s_Source = Bytes(p_Writer =>
        {
            foreach (var s_Value in new[] { 0x48534547, 16, 2 })
                p_Writer.Write(s_Value);
            p_Writer.Write((ushort)1);
            p_Writer.Write((byte)4);
            p_Writer.Write((byte)4);
            foreach (var (s_Budget, s_Culled, s_Offset) in new[] { (2, 0, 48), (0, 0xFFFF, 88) })
            {
                p_Writer.Write((ushort)s_Budget);
                p_Writer.Write((byte)4);
                p_Writer.Write((byte)4);
                p_Writer.Write((ushort)1);
                p_Writer.Write((ushort)s_Culled);
                p_Writer.Write(0.5f);
                p_Writer.Write(s_Offset);
            }

            p_Writer.Write(s_Guid);
            p_Writer.Write(s_Factors);
            Align(p_Writer);
            foreach (var s_Value in new ushort[] { 11, 12, 13, 14 })
                p_Writer.Write(s_Value);
            foreach (var s_Value in new[] { 1.0f, 0.25f, 0, 0 })
                p_Writer.Write(s_Value);
            foreach (var s_Value in new ushort[] { 3, 4, 2 })
                p_Writer.Write(s_Value);
        });

        var s_Data = RadiosityConverter.Probes(s_Source);

        Assert.Equal([0x48534547, 10, 2, 1, 2], Enumerable.Range(0, 5).Select(i => BitConverter.ToInt32(s_Data, 4 * i)));
        var s_At = 16 + BitConverter.ToInt32(s_Data, 28);
        // Room for a pointer to each system after its GUID.
        Assert.Equal(48 + 16 + 16, s_At);
        Assert.Equal(s_Factors, s_Data[s_At..(s_At + 8)]);
        Assert.Equal([11, 12, 13, 14, 3, 4], Enumerable.Range(0, 6).Select(i => (int)BitConverter.ToUInt16(s_Data, s_At + 16 + 2 * i)));
        // The whole sphere and the mean of a half, as the integral of each function.
        Assert.Equal(2 * MathF.Sqrt(MathF.PI), BitConverter.ToSingle(s_Data, s_At + 28), 4);
        Assert.Equal(MathF.Sqrt(3 / (4 * MathF.PI)) * MathF.PI, BitConverter.ToSingle(s_Data, s_At + 32), 3);
        Assert.Equal(2, BitConverter.ToUInt16(s_Data, s_At + 44));

        Assert.Equal(0xFFFF, BitConverter.ToInt32(s_Data, 40));
        s_At = 32 + BitConverter.ToInt32(s_Data, 44);
        Assert.All(s_Data[s_At..(s_At + 18)], p_B => Assert.Equal(0, p_B));
    }

    [Fact]
    public void InputWorkspaceMovesBehindALongerHeader()
    {
        var s_Source = new byte[0x80 + 64];
        void Put(int p_At, int p_Value) => BitConverter.TryWriteBytes(s_Source.AsSpan(p_At), p_Value);
        Put(0, 1234);
        Put(0x20, 0x57494547);
        int[] s_Fields = [8, 1, 2, 0x80, 0x84, 0x88, 0x8C, 0x90, 0x94, 0xA0, 500];
        for (var i = 0; i < s_Fields.Length; ++i)
            Put(0x24 + 4 * i, s_Fields[i]);
        Put(0x50, -1);
        Put(0x80, 77);
        Put(0xA0, 0x47444547);
        Put(0xA4, 7);

        var s_Data = RadiosityConverter.InputWorkspace(s_Source, s_Guid);

        Assert.Equal(s_Source.Length + 16, s_Data.Length);
        Assert.Equal((1234, 0x57494547, s_Data.Length), (BitConverter.ToInt32(s_Data, 0), BitConverter.ToInt32(s_Data, 0x30), BitConverter.ToInt32(s_Data, 0x34)));
        Assert.Equal(s_Guid, s_Data[0x20..0x30]);
        Assert.Equal([8, 1, 2, 0x90, 0x94, 0x98, 0x9C, 0xA0, 0xA4, 0xB0, 500], Enumerable.Range(0, 11).Select(i => BitConverter.ToInt32(s_Data, 0x38 + 4 * i)));
        Assert.Equal((77, 0x47444547, 1), (BitConverter.ToInt32(s_Data, 0x90), BitConverter.ToInt32(s_Data, 0xB0), BitConverter.ToInt32(s_Data, 0xB4)));
    }

    /// <summary>A mesh of MP_Prison as placed there, and the key its database has the mesh's place in the atlas under.</summary>
    [Fact]
    public void FindsAMeshByTheKeyItsDatabaseHas()
    {
        var s_Mesh = Convert.FromHexString("156c651380ada9cc5d569fa2d0db981b");
        float[] s_Transform = [2.028159258316009e-07f, 0, -0.9999998807907104f, 0, 1, 0, 0.9999998807907104f, 0, 2.028159258316009e-07f, -544.0f, 1004.4791870117188f, -260.8800048828125f];
        Assert.Equal(2801226432u, EnlightenInstanceKey.Of(s_Mesh, s_Transform));
        Assert.Equal(2801226432u, EnlightenInstanceKey.Candidates(s_Mesh, s_Transform).First());

        // A hundredth of a metre that rounding decides has both keys.
        s_Transform[9] = -544.005f;
        Assert.Contains(2801226432u, EnlightenInstanceKey.Candidates(s_Mesh, s_Transform));
    }

    /// <summary>An air duct of MP_Prison, turned by 120 degrees: its database has the key of the quaternion's negative.</summary>
    [Fact]
    public void FindsATurnWhoseQuaternionHasTheOtherSign()
    {
        var s_Mesh = Convert.FromHexString("34115a107c59c18cc8eb460971fab6c6");
        float[] s_Transform = [-5.9604638e-08f, 0.9999997f, -4.4703476e-08f, 2.9802319e-08f, -4.4703476e-08f, -0.9999997f, -0.99999976f, 0, -2.9802319e-08f, -839.8649f, 1004.48706f, -340.59238f];
        Assert.Contains(2571345420u, EnlightenInstanceKey.Candidates(s_Mesh, s_Transform));
    }

    [Fact]
    public void SystemReadsBackAsWritten()
    {
        var s_System = new EnlightenSystem
        {
            MetaData = [.. s_Guid, .. new byte[32]],
            Radiosity = [1, 2, 3],
            InputWorkspace = [4, 5],
            Visibility = [6],
            Materials = [7, 8, 9, 10],
            Shaders = [12345, ulong.MaxValue],
            BoundingBox = new AxisAlignedBox { min = new Vec3 { x = -1 }, max = new Vec3 { z = 2 } },
            AtlasX = 64,
            AtlasY = 128,
            InputSystems = [5, 3],
            Terrain = true,
        };
        Assert.True(s_System.Serialize(out var s_Data));

        var s_Read = new EnlightenSystem();
        s_Read.Deserialize(s_Data);
        Assert.True(s_Read.Serialize(out var s_Again));
        Assert.Equal(s_Data, s_Again);
        Assert.Equal((3, 2, 1, 4), (s_Read.Radiosity.Length, s_Read.InputWorkspace.Length, s_Read.Visibility.Length, s_Read.Materials.Length));
        Assert.Equal((64u, 128u, true, -1.0f, 2.0f), (s_Read.AtlasX, s_Read.AtlasY, s_Read.Terrain, s_Read.BoundingBox.min.x, s_Read.BoundingBox.max.z));
        Assert.Equal((List<int>)[5, 3], s_Read.InputSystems);

        s_Data[4] = 23;
        Assert.Throws<InvalidDataException>(() => new EnlightenSystem().Deserialize(s_Data));
    }

    /// <summary>The source looks a part of the terrain up by the position in the world, Frostbite 2 by the one within the part's box.</summary>
    [Fact]
    public void PlacesATerrainPartByThePositionInItsBox()
    {
        float[] s_Transform = [0.01f, 0.002f, 0.003f, 0.02f, 0.5f, 0.25f];
        float[] s_Bounds = [-100, 50, 28, 306];
        var s_Part = EnlightenConverter.TerrainLightmap(s_Transform, s_Bounds);

        foreach (var (x, z) in new[] { (-100f, 50f), (28f, 306f), (-30f, 100f) })
        {
            var (s_X, s_Z) = ((x - s_Bounds[0]) / (s_Bounds[2] - s_Bounds[0]), (z - s_Bounds[1]) / (s_Bounds[3] - s_Bounds[1]));
            var (s_Uv, s_Move) = (s_Part.UVTransform, s_Part.UVTranslation);
            Assert.Equal(x * s_Transform[0] + z * s_Transform[1] + s_Transform[4], s_X * s_Uv.x + s_Z * s_Uv.y + s_Move.x, 4);
            Assert.Equal(x * s_Transform[2] + z * s_Transform[3] + s_Transform[5], s_X * s_Uv.z + s_Z * s_Uv.w + s_Move.y, 4);
        }
    }
}

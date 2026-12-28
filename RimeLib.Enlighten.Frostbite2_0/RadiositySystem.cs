using System;
using System.Collections.Generic;
using System.IO;
using RimeLib.IO;

namespace RimeLib.Enlighten.Frostbite2_0;

/// <summary>
/// Enlighten's RadiositySystem as Frostbite 2 stores it (version 22): a header, a table of buckets of pixels, the GUIDs
/// of the systems lighting them, room for a debug view, which neighbours each two by two pixels are smoothed with, then
/// the data of each bucket.
/// </summary>
/// <param name="Field24">A field after the size, as stored at 24; its meaning is not known.</param>
/// <param name="Field28">A field after the size, as stored at 28; its meaning is not known.</param>
/// <param name="Guids">The GUID of each system lighting this one.</param>
/// <param name="Neighbours">A byte for each two by two pixels.</param>
public sealed record RadiositySystem(int Systems, int Width, int Height, int Field24, int Field28, byte[] Guids, byte[] Neighbours,
    IReadOnlyList<RadiositySystem.Bucket> Buckets)
{
    private const uint c_Magic = 0x47534547;
    private const int c_Version = 22, c_HeaderSize = 32, c_BucketSize = 32;

    /// <summary>The solver solves sixteen points at a time: a bucket's budget of points is a multiple of it.</summary>
    public const int Lanes = 16;

    /// <summary>A form factor is a byte this much more than its value in 127ths.</summary>
    public const byte Zero = 127;

    /// <summary>The pixels of a bucket and how much of each of its points' light reaches them.</summary>
    /// <param name="Budget">The points of the bucket, a multiple of <see cref="Lanes"/>.</param>
    /// <param name="Factors">A byte for each point of each pixel, pixel by pixel.</param>
    /// <param name="Directions">A byte for each point of each quad, quad by quad.</param>
    /// <param name="Maxima">Two bytes for each point.</param>
    /// <param name="Points">Two bytes for each point.</param>
    /// <param name="Normals">Four bytes for each quad.</param>
    /// <param name="Atlas">The pixels' places in the atlas: two bytes for each pixel across, then two for each down.</param>
    /// <param name="Counts">Two bytes for each system: how many of the points are its.</param>
    public sealed record Bucket(int Pixels, int Quads, int Budget, byte[] Factors, byte[] Directions, byte[] Maxima, byte[] Points,
        byte[] Normals, byte[] Atlas, byte[] Counts);

    public byte[] Serialize()
    {
        var s_Stream = new MemoryStream();
        using var s_Writer = new RimeWriter(s_Stream);
        foreach (var s_Value in new[] { (int)c_Magic, c_Version, Buckets.Count, Systems, Width, Height, Field24, Field28 })
            s_Writer.Write(s_Value);
        Pad(s_Writer, Buckets.Count * c_BucketSize);
        s_Writer.Write(Guids);
        // What a debug view shows of pixels without light.
        Pad(s_Writer, Width * Height * sizeof(int));
        s_Writer.Write(Neighbours);

        for (var i = 0; i < Buckets.Count; ++i)
        {
            var s_Bucket = Buckets[i];
            Align(s_Writer);
            var s_Header = c_HeaderSize + i * c_BucketSize;
            var s_Data = (int)s_Writer.Position;
            s_Writer.Write(s_Bucket.Factors);
            s_Writer.Write(s_Bucket.Directions);
            s_Writer.Write(s_Bucket.Maxima);
            s_Writer.Write(s_Bucket.Points);
            // One normal for each two by two pixels, but room for one of each pixel.
            s_Writer.Write(s_Bucket.Normals);
            Pad(s_Writer, 4 * (s_Bucket.Pixels - s_Bucket.Quads));
            s_Writer.Write(s_Bucket.Atlas);
            s_Writer.Write(s_Bucket.Counts);
            Pad(s_Writer, s_Bucket.Counts.Length);

            var s_End = s_Writer.Position;
            s_Writer.Seek(s_Header, SeekOrigin.Begin);
            s_Writer.Write((ushort)s_Bucket.Pixels);
            s_Writer.Write((ushort)s_Bucket.Quads);
            s_Writer.Write(s_Bucket.Budget);
            s_Writer.Write(0);
            s_Writer.Write(s_Data - s_Header);
            s_Writer.Write((ushort)(s_Bucket.Pixels == 0 ? 0 : BitConverter.ToUInt16(s_Bucket.Atlas, 0)));
            s_Writer.Write((ushort)(s_Bucket.Pixels == 0 ? 0 : BitConverter.ToUInt16(s_Bucket.Atlas, 2 * s_Bucket.Pixels)));
            s_Writer.Write(0);
            s_Writer.Write(0);
            s_Writer.Write(i == Buckets.Count - 1 ? -1 : 1);
            s_Writer.Seek(s_End, SeekOrigin.Begin);
        }

        Align(s_Writer);
        s_Writer.Flush();
        return s_Stream.ToArray();
    }

    private static void Pad(RimeWriter p_Writer, int p_Count) => p_Writer.WriteNullBytes((uint)p_Count);

    private static void Align(RimeWriter p_Writer) => Pad(p_Writer, ((int)p_Writer.Position + 15 & ~15) - (int)p_Writer.Position);
}

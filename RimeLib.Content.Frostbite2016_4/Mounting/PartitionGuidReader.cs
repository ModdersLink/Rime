using System.Buffers.Binary;
using RimeLib.Content.Mounting;
using RimeLib.Frostbite.Core;
using RimeLib.Serialization.Frostbite2_0.Ebx;

namespace RimeLib.Content.Frostbite2016_4.Mounting;

/// <summary>Reads a partition's GUID, which since 2021.1 is the first thing in its fixup chunk and before that in the header.</summary>
internal static class PartitionGuidReader
{
    private const int c_RiffHeaderSize = 12;
    private const int c_ChunkHeaderSize = 8;

    public static GUID Read(IObjectVariant p_Partition)
    {
        using var s_Reader = p_Partition.GetReader();
        var s_Riff = s_Reader.ReadBytes(4).AsSpan().SequenceEqual("RIFF"u8);
        s_Reader.Seek(0, SeekOrigin.Begin);

        return s_Riff ? ReadFixup(s_Reader.ReadBytes((int)s_Reader.Length)) : EbxFile.ReadPartitionGuid(s_Reader);
    }

    private static GUID ReadFixup(ReadOnlySpan<byte> p_Data)
    {
        for (var s_Position = c_RiffHeaderSize; s_Position + c_ChunkHeaderSize <= p_Data.Length;)
        {
            if (p_Data.Slice(s_Position, 4).SequenceEqual("EFIX"u8))
                return GUID.FromBytes(p_Data.Slice(s_Position + c_ChunkHeaderSize, GUID.SizeOf));

            var s_Size = BinaryPrimitives.ReadInt32LittleEndian(p_Data[(s_Position + 4)..]);
            s_Position += c_ChunkHeaderSize + s_Size + (s_Size & 1);
        }

        throw new InvalidDataException("The partition has no fixup chunk.");
    }
}

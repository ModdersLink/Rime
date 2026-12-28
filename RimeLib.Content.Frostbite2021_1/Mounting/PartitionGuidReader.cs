using System.Buffers.Binary;
using RimeLib.Content.Mounting;
using RimeLib.Frostbite.Core;

namespace RimeLib.Content.Frostbite2021_1.Mounting;

/// <summary>Reads a partition's GUID, which is the first thing in its fixup chunk.</summary>
internal static class PartitionGuidReader
{
    private const int c_RiffHeaderSize = 12;
    private const int c_ChunkHeaderSize = 8;

    public static GUID Read(IObjectVariant p_Partition)
    {
        using var s_Reader = p_Partition.GetReader();
        ReadOnlySpan<byte> s_Data = s_Reader.ReadBytes((int)s_Reader.Length);

        for (var s_Position = c_RiffHeaderSize; s_Position + c_ChunkHeaderSize <= s_Data.Length;)
        {
            if (s_Data.Slice(s_Position, 4).SequenceEqual("EFIX"u8))
                return GUID.FromBytes(s_Data.Slice(s_Position + c_ChunkHeaderSize, GUID.SizeOf));

            var s_Size = BinaryPrimitives.ReadInt32LittleEndian(s_Data[(s_Position + 4)..]);
            s_Position += c_ChunkHeaderSize + s_Size + (s_Size & 1);
        }

        throw new InvalidDataException("The partition has no fixup chunk.");
    }
}

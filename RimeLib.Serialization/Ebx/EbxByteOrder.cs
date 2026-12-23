using System;
using System.IO;
using RimeLib.IO;
using RimeLib.IO.Conversion;

namespace RimeLib.Serialization.Ebx;

public static class EbxByteOrder
{
    /// <summary>
    /// Wraps the source in a reader of the byte order its magic selects. The source stays at its
    /// start and is not disposed with the returned reader.
    /// </summary>
    public static RimeReader Open(RimeReader p_Source)
    {
        var s_Magic = p_Source.ReadBytes(4);
        p_Source.Seek(-4, SeekOrigin.Current);

        if (IsLittleEndian(s_Magic))
            return new RimeReader(p_Source, Endianness.LittleEndian, false);

        if (IsBigEndian(s_Magic))
            return new RimeReader(p_Source, Endianness.BigEndian, false);

        throw new Exception("The supplied file has an invalid magic header.");
    }

    private static bool IsLittleEndian(byte[] p_Data)
    {
        return p_Data[0] == 0xCE &&
               p_Data[1] == 0xD1 &&
               p_Data[2] == 0xB2 &&
               p_Data[3] == 0x0F;
    }

    private static bool IsBigEndian(byte[] p_Data)
    {
        return p_Data[3] == 0xCE &&
               p_Data[2] == 0xD1 &&
               p_Data[1] == 0xB2 &&
               p_Data[0] == 0x0F;
    }
}

using System.IO;
using RimeLib.IO;

namespace RimeLib.Serialization.Frostbite2_0.Ebx;

/// <summary>A run of instances of one type.</summary>
public readonly record struct InstanceRange(int TypeDescriptorIndex, int Count)
{
    public InstanceRange(RimeReader p_Reader, EbxFormat p_Format) : this(0, 0)
    {
        if (p_Format == EbxFormat.Frostbite2_0)
        {
            if (p_Reader.ReadUInt32() > 0)
                throw new InvalidDataException("Instances without a GUID are not supported in this format.");
            Count = (int)p_Reader.ReadUInt32();
            TypeDescriptorIndex = (int)p_Reader.ReadUInt32();
        }
        else
        {
            TypeDescriptorIndex = p_Reader.ReadUInt16();
            Count = p_Reader.ReadUInt16();
        }
    }

    public void Serialize(RimeWriter p_Writer, EbxFormat p_Format)
    {
        if (p_Format == EbxFormat.Frostbite2_0)
        {
            p_Writer.Write(0u);
            p_Writer.Write((uint)Count);
            p_Writer.Write((uint)TypeDescriptorIndex);
        }
        else
        {
            p_Writer.Write(checked((ushort)TypeDescriptorIndex));
            p_Writer.Write(checked((ushort)Count));
        }
    }
}

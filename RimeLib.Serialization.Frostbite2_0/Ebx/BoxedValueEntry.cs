using RimeLib.Frostbite.Core;
using RimeLib.IO;

namespace RimeLib.Serialization.Frostbite2_0.Ebx;

/// <summary>A value that has its type with it: where it lies in the boxed values, its kind, and its type for structs and enums.</summary>
public readonly record struct BoxedValueEntry(uint Offset, ushort TypeDescriptorIndex, FieldType Kind)
{
    public BoxedValueEntry(RimeReader p_Reader) : this(p_Reader.ReadUInt32(), p_Reader.ReadUInt16(), (FieldType)p_Reader.ReadUInt16())
    {
    }

    public void Serialize(RimeWriter p_Writer)
    {
        p_Writer.Write(Offset);
        p_Writer.Write(TypeDescriptorIndex);
        p_Writer.Write((ushort)Kind);
    }
}

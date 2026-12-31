using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using RimeLib.Frostbite.Core;
using RimeLib.IO;
using RimeLib.Serialization.Extensions;
using RimeLib.Utils;

namespace RimeLib.Serialization.Frostbite2_0.Ebx;

public class TypeDescriptor
{
    public static int SizeOf => 14 + MemberInfoFlags.SizeOf;

    /// <summary>The most fields (or enum values) a descriptor can count.</summary>
    public const int MaxFieldCount = 0x1FF;

    public string Name
    {
        get
        {
            return m_Name;
        }
        set
        {
            m_Name = value;

            if (m_Name != null)
                NameHash = Frostbite.Utils.HashQuick(m_Name);
        }
    }

    public uint NameHash { get; set; }
    public uint LayoutDescriptor { get; set; } // Field Descriptor Count?
    public ushort FieldCount { get; set; }
    public byte Alignment { get; set; }
    public MemberInfoFlags Flags { get; set; }

    /// <summary>The flag bits as stored, including bits <see cref="MemberInfoFlags"/> doesn't model.</summary>
    public ushort RawFlags { get; set; }
    public ushort Size { get; set; }
    public ushort SecondarySize { get; set; }

    private string m_Name;

    public TypeDescriptor(RimeReader p_Reader, IReadOnlyDictionary<uint, string> p_HashedTypeNames, EbxFormat p_Format)
    {
        NameHash = p_Reader.ReadUInt32();
        LayoutDescriptor = p_Reader.ReadUInt32();
        (FieldCount, Alignment) = UnpackCount((byte)p_Reader.ReadByte(), (byte)p_Reader.ReadByte());
        Flags = new MemberInfoFlags();
        RawFlags = DescriptorBits.FromFile(p_Reader.ReadUInt16(), p_Format);
        Flags.SetFromFlagBits(RawFlags);
        Size = p_Reader.ReadUInt16();
        SecondarySize = p_Reader.ReadUInt16();
        m_Name = string.Empty;

        if (p_HashedTypeNames.TryGetValue(NameHash, out var s_Name))
            Name = s_Name;
    }

    public TypeDescriptor()
    {
        m_Name = string.Empty;
        Flags = new MemberInfoFlags();
    }

    /// <summary>A count above 255, as large enums have, keeps its ninth bit in the top bit of the alignment.</summary>
    internal static (byte Count, byte Alignment) PackCount(int p_FieldCount, byte p_Alignment)
    {
        if (p_FieldCount > MaxFieldCount)
            throw new NotSupportedException($"A type descriptor can't count {p_FieldCount} fields, at most {MaxFieldCount}.");

        return ((byte)p_FieldCount, (byte)(p_Alignment | (p_FieldCount >> 8) << 7));
    }

    private static (ushort FieldCount, byte Alignment) UnpackCount(byte p_Count, byte p_Alignment) =>
        ((ushort)(p_Count | (p_Alignment & 0x80) << 1), (byte)(p_Alignment & 0x7F));

    public void Serialize(RimeWriter p_Writer)
    {
        p_Writer.Write(NameHash);
        p_Writer.Write(LayoutDescriptor);
        var (s_Count, s_Alignment) = PackCount(FieldCount, Alignment);
        p_Writer.Write(s_Count);
        p_Writer.Write(s_Alignment);
        Flags.Serialize(p_Writer);
        p_Writer.Write(Size);
        p_Writer.Write(SecondarySize);
    }

    public void GetObjectData(SerializationInfo p_Info, StreamingContext p_Context)
    {
        throw new NotImplementedException();
    }

    protected bool Equals(TypeDescriptor other)
    {
        return NameHash == other.NameHash && LayoutDescriptor == other.LayoutDescriptor && FieldCount == other.FieldCount && Alignment == other.Alignment && Equals(Flags, other.Flags) && Size == other.Size && SecondarySize == other.SecondarySize;
    }

    public override bool Equals(object? obj)
    {
        if (ReferenceEquals(null, obj)) return false;
        if (ReferenceEquals(this, obj)) return true;
        if (obj.GetType() != this.GetType()) return false;
        return Equals((TypeDescriptor)obj);
    }

    public override int GetHashCode()
    {
        unchecked
        {
            var hashCode = (int)NameHash;
            hashCode = (hashCode * 397) ^ (int)LayoutDescriptor;
            hashCode = (hashCode * 397) ^ FieldCount.GetHashCode();
            hashCode = (hashCode * 397) ^ Alignment.GetHashCode();
            hashCode = (hashCode * 397) ^ Flags.GetHashCode();
            hashCode = (hashCode * 397) ^ Size.GetHashCode();
            hashCode = (hashCode * 397) ^ SecondarySize.GetHashCode();
            return hashCode;
        }
    }

    public static bool operator ==(TypeDescriptor left, TypeDescriptor right)
    {
        return Equals(left, right);
    }

    public static bool operator !=(TypeDescriptor left, TypeDescriptor right)
    {
        return !Equals(left, right);
    }

    public override string ToString()
    {
        return m_Name;
    }
}
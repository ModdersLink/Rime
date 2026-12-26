using System;
using System.Buffers.Binary;
using System.Collections.Generic;
using System.IO;
using System.Text;
using RimeLib.Serialization.Frostbite1_5;
using Xunit;

namespace RimeLib.Tests.Frostbite1_5;

public class DbxTest
{
    [Fact]
    public void ReadsInstancesWithTheirFields()
    {
        var s_File = new Writer();
        s_File.Open("partition", ("guid", "P"), ("primaryInstance", "A"));
        s_File.Open("instance", ("guid", "A"), ("type", "Entity.ReferenceObjectData"));
        s_File.Text("field", "a name", ("name", "Name"));
        s_File.Numbers("field", [0x3F, 0x80, 0, 0, 0x40, 0, 0, 0], 4, ("name", "Values"));
        s_File.Numbers("field", [1], 1, ("name", "Enabled"));
        s_File.Open("field", ("name", "Blueprint"), ("ref", "Objects/Box/b"));
        s_File.Close();
        s_File.Close();
        s_File.Open("instance", ("guid", "B"), ("type", "Other"));
        s_File.Close();
        s_File.Close();

        var s_Partition = new DbxPartition("levels/a", s_File.ToArray());
        Assert.Equal(2, s_Partition.Instances.Count);
        var s_Primary = s_Partition.Primary!;
        Assert.Equal("ReferenceObjectData", s_Primary.Type);
        Assert.Equal("a name", s_Primary.Text("Name"));
        Assert.Equal([1f, 2f], s_Primary.Field("Values")!.Floats());
        Assert.True(s_Primary.Bool("Enabled"));
        Assert.Equal(("Objects/Box", "b"), DbxPartition.Split(s_Primary.Reference("Blueprint")!));
        Assert.Same(s_Partition.Find("B"), s_Partition.Find("b"));
    }

    [Fact]
    public void RefusesAnotherFile() => Assert.Throws<InvalidDataException>(() => DbxReader.Read(new byte[64]));

    internal sealed class Writer
    {
        private readonly List<string> m_Strings = [""];
        private readonly MemoryStream m_Tree = new();

        public void Open(string p_Tag, params (string Key, string Value)[] p_Attributes)
        {
            Head(p_Tag, DbxValueKind.Element, p_Attributes);
            m_Tree.WriteByte(0);
        }

        public void Close() => m_Tree.WriteByte(0);

        public void Text(string p_Tag, string p_Text, params (string Key, string Value)[] p_Attributes)
        {
            Head(p_Tag, DbxValueKind.Text, p_Attributes);
            m_Tree.WriteByte(String(p_Text));
        }

        public void Numbers(string p_Tag, byte[] p_Raw, int p_Width, params (string Key, string Value)[] p_Attributes)
        {
            Head(p_Tag, DbxValueKind.Numbers, p_Attributes);
            m_Tree.WriteByte((byte)(p_Raw.Length / p_Width));
            m_Tree.WriteByte((byte)p_Width);
            m_Tree.Write(p_Raw);
        }

        public byte[] ToArray()
        {
            var (s_Offsets, s_Texts) = (new List<int>(), new MemoryStream());
            foreach (var s_String in m_Strings)
            {
                s_Offsets.Add((int)s_Texts.Length);
                s_Texts.Write(Encoding.Latin1.GetBytes(s_String + '\0'));
            }

            var s_Tree = 24 + 4 * s_Offsets.Count + (int)s_Texts.Length;
            var s_File = new MemoryStream();
            s_File.Write("{binary}"u8);
            foreach (var s_Value in (int[])[s_Tree, 0, 0, s_Offsets.Count, ..s_Offsets])
            {
                var s_Bytes = new byte[4];
                BinaryPrimitives.WriteInt32BigEndian(s_Bytes, s_Value);
                s_File.Write(s_Bytes);
            }

            s_File.Write(s_Texts.ToArray());
            s_File.Write(m_Tree.ToArray());
            return s_File.ToArray();
        }

        private void Head(string p_Tag, DbxValueKind p_Kind, (string Key, string Value)[] p_Attributes)
        {
            m_Tree.WriteByte(String(p_Tag));
            m_Tree.WriteByte((byte)((int)p_Kind << 4 | p_Attributes.Length));
            foreach (var (s_Key, s_Value) in p_Attributes)
            {
                m_Tree.WriteByte(String(s_Key));
                m_Tree.WriteByte(String(s_Value));
            }
        }

        private byte String(string p_Text)
        {
            if (!m_Strings.Contains(p_Text))
                m_Strings.Add(p_Text);
            return (byte)m_Strings.IndexOf(p_Text);
        }
    }
}

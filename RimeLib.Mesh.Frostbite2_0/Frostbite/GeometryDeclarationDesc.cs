using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using Rime.Serialization.Types;
using RimeLib.Extensions;
using RimeLib.Frostbite;
using RimeLib.Frostbite.Core;
using RimeLib.IO;
using VertexElementUsage = Rime.Serialization.Types.Frostbite2_0.VertexElementUsage;

namespace RimeLib.Mesh.Frostbite2_0.Frostbite;

/// <summary>
/// Implementation of fb::GeometryDeclarationDesc
/// </summary>
public class GeometryDeclarationDesc : IFbSerializable
{
    /// <summary>
    /// Geometry declaration stream
    /// </summary>
    public class Stream : IFbSerializable
    {
        /// <summary>
        /// Stride of the model data
        /// </summary>
        public byte Stride { get; set; }

        /// <summary>
        /// Classification of stream
        /// </summary>
        public VertexElementClassification Classification { get; set; } = VertexElementClassification.VertexElementClassification_PerVertex;

        /// <summary>
        /// Default constructor
        /// </summary>
        public Stream()
        {

        }

        /// <summary>
        /// Reads a stream from an opened reader
        /// </summary>
        /// <param name="p_Reader">Reader opened to the position of a geometry declaration descriptor stream</param>
        public Stream(RimeReader p_Reader)
        {
            Deserialize(p_Reader);
        }

        public bool Serialize(RimeWriter p_Writer)
        {
            p_Writer.Write(Stride);
            p_Writer.Write((byte)Classification);
            
            return true;
        }

        public bool Serialize([NotNullWhen(true)] out byte[]? p_Data)
        {
            p_Data = null;
            throw new NotImplementedException();
        }

        /// <summary>
        /// Writes out the stream
        /// </summary>
        /// <returns>byte[] containing the serialized data</returns>
        public byte[] Serialize()
        {
            byte[] s_Data;

            var s_Stream = new MemoryStream();
            using (var s_Writer = new RimeWriter(s_Stream))
            {
                s_Writer.Write(Stride);
                s_Writer.Write((byte)Classification);

                s_Data = s_Stream.ToArray();
            }

            return s_Data;
        }

        public void Deserialize(RimeReader p_Reader)
        {
            Stride = p_Reader.ReadUByte();
            Classification = (VertexElementClassification) p_Reader.ReadUByte();
        }

        public void Deserialize(byte[] p_Data)
        {
            throw new System.NotImplementedException();
        }
    }

    /// <summary>
    /// Geometry declaration description element
    /// </summary>
    public class Element : IFbSerializable
    {
        public VertexElementUsage Usage { get; set; } = VertexElementUsage.VertexElementUsage_Unknown;

        public VertexElementFormat Format { get; set; } = VertexElementFormat.VertexElementFormat_None;

        public byte Offset { get; set; } = 255;

        public byte StreamIndex { get; set; }

        public Element()
        {
                
        }

        public Element(RimeReader p_Reader)
        {
            Deserialize(p_Reader);
        }
        
        public Vector4 Read(RimeReader r, int vertexStride)
        {
            long currentPosition = r.BaseStream.Position;

            var buffer = r.ReadBytes(vertexStride);
            var data = buffer[Offset..];

            var result = new Vector4();

            switch (Format)
            {
                case VertexElementFormat.VertexElementFormat_Half2:
                    {
                        var casted = MemoryMarshal.Cast<byte, Half>(data);
                        r.BaseStream.Position = currentPosition;
                        return new((float)casted[0], (float)casted[1], 0.0f, 0.0f);
                    }
                case VertexElementFormat.VertexElementFormat_Half3:
                    {
                        var casted = MemoryMarshal.Cast<byte, Half>(data);
                        r.BaseStream.Position = currentPosition;
                        return new((float)casted[0], (float)casted[1], (float)casted[2], 0.0f);
                    }
                case VertexElementFormat.VertexElementFormat_Half4:
                    {
                        var casted = MemoryMarshal.Cast<byte, Half>(data);
                        r.BaseStream.Position = currentPosition;
                        return new((float)casted[0], (float)casted[1], (float)casted[2], (float)casted[3]);
                    }
                case VertexElementFormat.VertexElementFormat_Byte4:
                    {
                        var casted = MemoryMarshal.Cast<byte, byte>(data);
                        r.BaseStream.Position = currentPosition;
                        return new(casted[0], casted[1], casted[2], casted[3]);
                    }
                case VertexElementFormat.VertexElementFormat_Byte4N:
                    {
                        var casted = MemoryMarshal.Cast<byte, byte>(data);
                        r.BaseStream.Position = currentPosition;
                        return new(casted[0] / 255.0f, casted[1] / 255.0f, casted[2] / 255.0f, casted[3] / 255.0f);
                    }
            }
            r.BaseStream.Position = currentPosition;
            return result;
        }

        public bool Serialize(RimeWriter p_Writer)
        {
            p_Writer.Write((byte) Usage);
            p_Writer.Write((byte) Format);
            p_Writer.Write(Offset);
            p_Writer.Write(StreamIndex);
            return true;
        }
            
        public bool Serialize([NotNullWhen(true)] out byte[]? p_Data)
        {
            using var s_Writer = new RimeWriter(new MemoryStream());
            
            if (Serialize(s_Writer))
            {
                s_Writer.Flush();
                s_Writer.Seek(0, SeekOrigin.Begin);
                
                p_Data = s_Writer.ToArray();
                return true;
            }

            p_Data = null;
            return false;
        }

        public void Deserialize(RimeReader p_Reader)
        {
            Usage = (VertexElementUsage) p_Reader.ReadUByte();
            Format = (VertexElementFormat) p_Reader.ReadUByte();
            Offset = p_Reader.ReadUByte();
            StreamIndex = p_Reader.ReadUByte();
        }

        public void Deserialize(byte[] p_Data)
        {
            throw new System.NotImplementedException();
        }
    }

    public List<Element> Elements { get; set; } = new();
    public List<Stream> Streams { get; set; } = new();

    /// <summary>The slots after the used ones, as read; written back in place of empty ones.</summary>
    public List<Element> UnusedElements { get; set; } = new();
    public List<Stream> UnusedStreams { get; set; } = new();
    
    public uint Hash
    {
        get
        {
            using var s_Writer = new RimeWriter(new MemoryStream());
            Serialize(s_Writer);
            s_Writer.Seek(0, SeekOrigin.Begin);
            return RimeLib.Frostbite.Utils.Fletcher32(s_Writer.ToArray());
        }
    }

    public GeometryDeclarationDesc()
    {

    }

    public GeometryDeclarationDesc(RimeReader p_Reader)
    {
        Deserialize(p_Reader);
    }

    public bool Serialize(RimeWriter p_Writer)
    {
        if (Elements.Count > 16)
            throw new Exception("Cannot declare more than 16 elements.");

        if (Streams.Count > 4)
            throw new Exception("Cannot declare more than 4 streams.");
            
        foreach (var s_Element in Elements)
            if (!s_Element.Serialize(p_Writer))
                return false;

        for (var i = Elements.Count; i < 16; ++i)
            (UnusedElements.ElementAtOrDefault(i - Elements.Count) ?? new Element()).Serialize(p_Writer);

        foreach (var s_Stream in Streams)
            p_Writer.Write(s_Stream.Serialize());

        for (var i = Streams.Count; i < 4; ++i)
            (UnusedStreams.ElementAtOrDefault(i - Streams.Count) ?? new Stream()).Serialize(p_Writer);

        p_Writer.Write((byte) Elements.Count);
        p_Writer.Write((byte) Streams.Count);
        p_Writer.Write((ushort)0); // Padding

        return true;
    }

    public bool Serialize([NotNullWhen(true)] out byte[]? p_Data)
    {
        var s_Stream = new MemoryStream();
        using (var s_Writer = new RimeWriter(s_Stream))
            Serialize(s_Writer);

        p_Data = s_Stream.ToArray();
        return true;
    }

    public void Deserialize(RimeReader p_Reader)
    {
        Elements.Clear();
        Streams.Clear();
            
        for (var i = 0; i < 16; ++i)
            Elements.Add(new Element(p_Reader));

        for (var i = 0; i < 4; ++i)
            Streams.Add(new Stream(p_Reader));

        var s_ElementCount = p_Reader.ReadUByte();
        var s_StreamCount = p_Reader.ReadUByte();
        p_Reader.ReadBytes(2); // padding

        UnusedElements = Elements.GetRange(s_ElementCount, 16 - s_ElementCount);
        UnusedStreams = Streams.GetRange(s_StreamCount, 4 - s_StreamCount);
        Elements.RemoveRange(s_ElementCount, 16 - s_ElementCount);
        Streams.RemoveRange(s_StreamCount, 4 - s_StreamCount);
    }

    public void Deserialize(byte[] p_Data)
    {
        using var s_Reader = new RimeReader(new MemoryStream(p_Data, false));
        Deserialize(s_Reader);
    }

    public Element? GetByUsage(VertexElementUsage usage)
    {
        for (int i = 0; i < Elements.Count; i++)
        {
            if (Elements[i].Usage == usage)
                return Elements[i];
        }

        return null;
    }
}
using System.Collections.Generic;
using System.IO;

namespace RimeLib.Shader
{
    /// <summary>A component of a vertex element, by the element's usage (fb::VertexElementUsage without its prefix).</summary>
    /// <param name="Integer">Whether it is an integer, which an interpolator holds converted to a float.</param>
    public sealed record VertexValue(string Usage, int Component, bool Integer = false)
    {
        public static void Write(BinaryWriter p_Writer, IReadOnlyList<VertexValue?> p_Values)
        {
            p_Writer.Write(p_Values.Count);
            foreach (var s_Value in p_Values)
            {
                p_Writer.Write(s_Value != null);
                if (s_Value == null)
                    continue;
                p_Writer.Write(s_Value.Usage);
                p_Writer.Write(s_Value.Component);
                p_Writer.Write(s_Value.Integer);
            }
        }

        public static VertexValue?[] Read(BinaryReader p_Reader)
        {
            var s_Values = new VertexValue?[p_Reader.ReadInt32()];
            for (var i = 0; i < s_Values.Length; i++)
                s_Values[i] = p_Reader.ReadBoolean() ? new VertexValue(p_Reader.ReadString(), p_Reader.ReadInt32(), p_Reader.ReadBoolean()) : null;
            return s_Values;
        }
    }

    /// <summary>
    /// An interpolator a translated pixel shader reads besides its target's: the vertex values the source's vertex
    /// shader passes there, null for a component the pixel shader does not read.
    /// </summary>
    /// <param name="Index">Its TEXCOORD index.</param>
    /// <param name="Register">The register it is in.</param>
    public sealed record PassedInterpolator(int Index, int Register, IReadOnlyList<VertexValue?> Values);

    /// <summary>A translated pixel shader, and the interpolators the vertex shader drawn with it has to pass besides its own.</summary>
    /// <param name="Textures">The slots it reads the target's lightmaps at, by the slots the target binds them to.</param>
    /// <param name="Samplers">The slot it reads them through, by the target's own.</param>
    public sealed record TranslatedPixelShader(byte[] Bytecode, IReadOnlyList<PassedInterpolator> Passed,
        IReadOnlyDictionary<int, int> Textures, IReadOnlyDictionary<int, int> Samplers)
    {
        public void Write(BinaryWriter p_Writer)
        {
            p_Writer.Write(Bytecode.Length);
            p_Writer.Write(Bytecode);
            p_Writer.Write(Passed.Count);
            foreach (var s_Passed in Passed)
            {
                p_Writer.Write(s_Passed.Index);
                p_Writer.Write(s_Passed.Register);
                VertexValue.Write(p_Writer, s_Passed.Values);
            }

            Write(p_Writer, Textures);
            Write(p_Writer, Samplers);
        }

        public static TranslatedPixelShader Read(BinaryReader p_Reader)
        {
            var s_Bytecode = p_Reader.ReadBytes(p_Reader.ReadInt32());
            var s_Passed = new List<PassedInterpolator>();
            for (var s_Left = p_Reader.ReadInt32(); s_Left > 0; s_Left--)
                s_Passed.Add(new PassedInterpolator(p_Reader.ReadInt32(), p_Reader.ReadInt32(), VertexValue.Read(p_Reader)));
            return new TranslatedPixelShader(s_Bytecode, s_Passed, ReadSlots(p_Reader), ReadSlots(p_Reader));
        }

        private static void Write(BinaryWriter p_Writer, IReadOnlyDictionary<int, int> p_Slots)
        {
            p_Writer.Write(p_Slots.Count);
            foreach (var (s_Slot, s_Other) in p_Slots)
            {
                p_Writer.Write(s_Slot);
                p_Writer.Write(s_Other);
            }
        }

        private static Dictionary<int, int> ReadSlots(BinaryReader p_Reader)
        {
            var s_Slots = new Dictionary<int, int>();
            for (var s_Left = p_Reader.ReadInt32(); s_Left > 0; s_Left--)
                s_Slots[p_Reader.ReadInt32()] = p_Reader.ReadInt32();
            return s_Slots;
        }
    }
}

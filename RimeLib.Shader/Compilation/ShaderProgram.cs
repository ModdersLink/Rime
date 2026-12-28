using System;
using System.Buffers.Binary;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;

namespace RimeLib.Shader.Compilation
{
    public enum ShaderStage
    {
        Pixel,
        Vertex,
        Geometry,
        Hull,
        Domain,
        Compute,
    }

    /// <summary>One element of an input or output signature, as the bytecode stores it.</summary>
    public sealed record ShaderSignatureElement(string SemanticName, int SemanticIndex, int Register, int Mask, int UsedMask, int SystemValue);

    public enum ShaderResourceKind
    {
        Texture,
        UnorderedAccess,
        ConstantBuffer,
        Sampler,
    }

    /// <summary>A resource the program declares, with its name from the resource definitions. Name is null when those are stripped.</summary>
    public sealed record ShaderResource(string? Name, ShaderResourceKind Kind, int Space, int Register, int Count);

    /// <summary>A member of a constant buffer: its byte offset and size.</summary>
    public sealed record ShaderVariable(string Name, int Offset, int Size);

    public sealed record ShaderConstantBuffer(string Name, int Size, IReadOnlyList<ShaderVariable> Variables);

    /// <summary>
    /// What a compiled program (DXBC) contains. ConstantBuffers is empty when the resource definitions are stripped.
    /// InstructionCount counts the program's instructions without declarations, which is what Microsoft's compiler
    /// stores in the statistics chunk. libvkd3d-shader stores a count that includes declarations there.
    /// </summary>
    public sealed record ShaderProgram(ShaderStage Stage, int MajorVersion, int MinorVersion,
        IReadOnlyList<ShaderSignatureElement> Inputs, IReadOnlyList<ShaderSignatureElement> Outputs,
        IReadOnlyList<ShaderResource> Resources, IReadOnlyList<ShaderConstantBuffer> ConstantBuffers, int InstructionCount)
    {
        const int c_CustomData = 0x35;

        /// <summary>
        /// Reads a program. Signatures and resource slots come from libvkd3d-shader, names, buffer layouts and the
        /// instruction count from the chunks it does not interpret. Throws InvalidOperationException when the library
        /// is not available and InvalidDataException when the bytecode does not parse.
        /// </summary>
        public static unsafe ShaderProgram Read(byte[] p_Bytecode)
        {
            if (!HlslCompiler.IsAvailable(out var s_Problem))
                throw new InvalidOperationException(s_Problem);

            fixed (byte* s_Data = p_Bytecode)
            {
                var s_Code = new Vkd3dShader.Code { Data = s_Data, Size = (nuint)p_Bytecode.Length };
                var (s_Program, s_Definitions) = ReadChunks(&s_Code);
                var (s_Inputs, s_Outputs, s_Descriptors) = Scan(&s_Code);

                var s_Token = BinaryPrimitives.ReadUInt32LittleEndian(s_Program);
                var s_Stage = s_Token >> 16;
                if (s_Stage > (uint)ShaderStage.Compute)
                    throw new InvalidDataException($"Unknown shader stage {s_Stage}.");

                var (s_Bindings, s_Buffers) = s_Definitions == null
                    ? (new List<ShaderResource>(), new List<ShaderConstantBuffer>())
                    : ReadDefinitions(s_Definitions);
                var s_Resources = s_Descriptors.Select(p_D => p_D with
                {
                    Name = s_Bindings.FirstOrDefault(p_B => p_B.Kind == p_D.Kind && p_B.Register == p_D.Register && p_D.Space == 0)?.Name,
                }).ToList();

                return new ShaderProgram((ShaderStage)s_Stage, (int)(s_Token >> 4) & 0xf, (int)s_Token & 0xf, s_Inputs, s_Outputs, s_Resources,
                    s_Buffers, CountInstructions(s_Program));
            }
        }

        /// <summary>The program chunk (SHDR or SHEX) and the resource definitions (RDEF) when present.</summary>
        static unsafe (byte[] Program, byte[]? Definitions) ReadChunks(Vkd3dShader.Code* p_Code)
        {
            var s_Description = new Vkd3dShader.DxbcDescription();
            byte* s_Messages = null;
            try
            {
                var s_Result = Vkd3dShader.ParseDxbc(p_Code, 0, &s_Description, &s_Messages);
                var s_Text = Vkd3dShader.TakeMessages(s_Messages);
                if (s_Result < 0)
                    throw new InvalidDataException($"Not a valid DXBC container ({s_Result}). {s_Text}".Trim());

                byte[]? s_Program = null, s_Definitions = null;
                for (nuint i = 0; i < s_Description.SectionCount; i++)
                {
                    var s_Section = s_Description.Sections[i];
                    var s_Tag = Encoding.ASCII.GetString(BitConverter.GetBytes(s_Section.Tag));
                    var s_Data = new ReadOnlySpan<byte>(s_Section.Data.Data, checked((int)s_Section.Data.Size)).ToArray();
                    if (s_Tag is "SHDR" or "SHEX")
                        s_Program = s_Data;
                    else if (s_Tag == "RDEF")
                        s_Definitions = s_Data;
                }

                return (s_Program ?? throw new InvalidDataException("The bytecode has no SHDR or SHEX chunk."), s_Definitions);
            }
            finally
            {
                Vkd3dShader.FreeDxbc(&s_Description);
            }
        }

        static unsafe (List<ShaderSignatureElement> Inputs, List<ShaderSignatureElement> Outputs, List<ShaderResource> Descriptors) Scan(Vkd3dShader.Code* p_Code)
        {
            var s_Signatures = new Vkd3dShader.ScanSignatureInfo { Type = Vkd3dShader.StructureTypeScanSignatureInfo };
            var s_Descriptors = new Vkd3dShader.ScanDescriptorInfo { Type = Vkd3dShader.StructureTypeScanDescriptorInfo, Next = &s_Signatures };
            var s_Option = new Vkd3dShader.CompileOption { Name = Vkd3dShader.CompileOptionApiVersion, Value = Vkd3dShader.ApiVersion2_2 };
            var s_Info = new Vkd3dShader.CompileInfo
            {
                Type = Vkd3dShader.StructureTypeCompileInfo,
                Next = &s_Descriptors,
                Source = *p_Code,
                SourceType = Vkd3dShader.SourceDxbcTpf,
                TargetType = Vkd3dShader.TargetNone,
                Options = &s_Option,
                OptionCount = 1,
                LogLevel = Vkd3dShader.LogLevelWarning,
            };

            byte* s_Messages = null;
            try
            {
                var s_Result = Vkd3dShader.Scan(&s_Info, &s_Messages);
                var s_Text = Vkd3dShader.TakeMessages(s_Messages);
                if (s_Result < 0)
                    throw new InvalidDataException($"The program could not be scanned ({s_Result}). {s_Text}".Trim());

                var s_Resources = new List<ShaderResource>();
                for (var i = 0; i < s_Descriptors.DescriptorCount; i++)
                {
                    var s_Descriptor = s_Descriptors.Descriptors[i];
                    var s_Kind = s_Descriptor.Type switch
                    {
                        Vkd3dShader.DescriptorTypeSrv => ShaderResourceKind.Texture,
                        Vkd3dShader.DescriptorTypeUav => ShaderResourceKind.UnorderedAccess,
                        Vkd3dShader.DescriptorTypeCbv => ShaderResourceKind.ConstantBuffer,
                        Vkd3dShader.DescriptorTypeSampler => ShaderResourceKind.Sampler,
                        _ => throw new InvalidDataException($"Unknown descriptor type {s_Descriptor.Type}."),
                    };
                    s_Resources.Add(new ShaderResource(null, s_Kind, (int)s_Descriptor.RegisterSpace, (int)s_Descriptor.RegisterIndex, (int)s_Descriptor.Count));
                }

                return (Elements(s_Signatures.Input), Elements(s_Signatures.Output), s_Resources);
            }
            finally
            {
                Vkd3dShader.FreeScanDescriptorInfo(&s_Descriptors);
                Vkd3dShader.FreeScanSignatureInfo(&s_Signatures);
            }
        }

        static unsafe List<ShaderSignatureElement> Elements(Vkd3dShader.Signature p_Signature)
        {
            var s_Elements = new List<ShaderSignatureElement>();
            for (var i = 0; i < p_Signature.ElementCount; i++)
            {
                var s_Element = p_Signature.Elements[i];
                s_Elements.Add(new ShaderSignatureElement(Marshal.PtrToStringUTF8((IntPtr)s_Element.SemanticName) ?? "", (int)s_Element.SemanticIndex,
                    (int)s_Element.RegisterIndex, (int)s_Element.Mask, (int)s_Element.UsedMask, (int)s_Element.SysvalSemantic));
            }

            return s_Elements;
        }

        /// <summary>The bound resources and constant buffers of an RDEF chunk.</summary>
        static (List<ShaderResource> Bindings, List<ShaderConstantBuffer> Buffers) ReadDefinitions(byte[] p_Chunk)
        {
            uint Read(int p_Offset) => BinaryPrimitives.ReadUInt32LittleEndian(p_Chunk.AsSpan(p_Offset));

            string Name(uint p_Offset)
            {
                var s_Text = p_Chunk.AsSpan((int)p_Offset);
                var s_End = s_Text.IndexOf((byte)0);
                return Encoding.ASCII.GetString(s_End < 0 ? throw new InvalidDataException("Unterminated RDEF name.") : s_Text[..s_End]);
            }

            var s_Bindings = new List<ShaderResource>();
            var s_BindingOffset = (int)Read(12);
            for (var i = 0; i < Read(8); i++)
            {
                var s_Binding = s_BindingOffset + i * 32;
                var s_Kind = Read(s_Binding + 4) switch
                {
                    0 => ShaderResourceKind.ConstantBuffer,
                    1 or 2 or 5 or 7 => ShaderResourceKind.Texture,
                    3 => ShaderResourceKind.Sampler,
                    _ => ShaderResourceKind.UnorderedAccess,
                };
                s_Bindings.Add(new ShaderResource(Name(Read(s_Binding)), s_Kind, 0, (int)Read(s_Binding + 20), (int)Read(s_Binding + 24)));
            }

            // Shader model 5 adds texture and sampler ranges to each variable record.
            var s_VariableSize = p_Chunk[17] >= 5 ? 40 : 24;
            var s_Buffers = new List<ShaderConstantBuffer>();
            var s_BufferOffset = (int)Read(4);
            for (var i = 0; i < Read(0); i++)
            {
                var s_Buffer = s_BufferOffset + i * 24;
                var s_Variables = new List<ShaderVariable>();
                var s_VariableOffset = (int)Read(s_Buffer + 8);
                for (var j = 0; j < Read(s_Buffer + 4); j++)
                {
                    var s_Variable = s_VariableOffset + j * s_VariableSize;
                    s_Variables.Add(new ShaderVariable(Name(Read(s_Variable)), (int)Read(s_Variable + 4), (int)Read(s_Variable + 8)));
                }

                s_Buffers.Add(new ShaderConstantBuffer(Name(Read(s_Buffer)), (int)Read(s_Buffer + 12), s_Variables));
            }

            return (s_Bindings, s_Buffers);
        }

        static int CountInstructions(byte[] p_Program)
        {
            uint Read(int p_Token) => BinaryPrimitives.ReadUInt32LittleEndian(p_Program.AsSpan(p_Token * 4));

            var s_Length = (int)Read(1);
            if (s_Length * 4 > p_Program.Length)
                throw new InvalidDataException("The program is longer than its chunk.");

            var s_Count = 0;
            for (var s_Token = 2; s_Token < s_Length;)
            {
                var s_Opcode = (int)Read(s_Token) & 0x7ff;
                var s_Size = s_Opcode == c_CustomData ? (int)Read(s_Token + 1) : (int)(Read(s_Token) >> 24) & 0x7f;
                if (s_Size == 0)
                    throw new InvalidDataException($"Instruction {s_Opcode:x} at token {s_Token} has no length.");

                if (s_Opcode != c_CustomData && !IsDeclaration(s_Opcode))
                    s_Count++;
                s_Token += s_Size;
            }

            return s_Count;
        }

        /// <summary>The dcl_* opcodes of shader models 4 and 5.</summary>
        static bool IsDeclaration(int p_Opcode) => p_Opcode is >= 0x58 and <= 0x6a or >= 0x8f and <= 0xa2 or 0xce;
    }
}

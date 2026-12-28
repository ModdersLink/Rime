using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.RegularExpressions;

namespace RimeLib.Shader.Compilation
{
    /// <summary>The compiled program, or null when the compile failed, and the compiler's errors and warnings in its order.</summary>
    public sealed record ShaderCompilation(byte[]? Bytecode, IReadOnlyList<ShaderDiagnostic> Diagnostics)
    {
        public bool Succeeded => Bytecode != null;
    }

    public enum ShaderDiagnosticSeverity
    {
        Error,
        Warning,
    }

    /// <summary>
    /// A compiler message. File and Line are after #line mapping, null when the message has no location. There is no
    /// column: libvkd3d-shader 2.2 counts columns in its re-spaced token stream, which does not match the source.
    /// Code is the compiler's code (E5005), or "include" for a refused #include.
    /// </summary>
    public sealed record ShaderDiagnostic(ShaderDiagnosticSeverity Severity, string Code, string Message, string? File, int? Line);

    /// <summary>Compiles HLSL to Direct3D bytecode (DXBC) in process, through libvkd3d-shader.</summary>
    public static partial class HlslCompiler
    {
        static readonly Lazy<(string? Version, string? Problem)> s_Library = new(Probe);

        /// <summary>Whether libvkd3d-shader loads, is version 2.2 or later and compiles HLSL to DXBC.</summary>
        public static bool IsAvailable([NotNullWhen(false)] out string? p_Problem)
        {
            p_Problem = s_Library.Value.Problem;
            return p_Problem == null;
        }

        /// <summary>The library's version string. Throws InvalidOperationException when it is not available.</summary>
        public static string Version => s_Library.Value.Version ?? throw new InvalidOperationException(s_Library.Value.Problem);

        /// <summary>
        /// Compiles a program. Every #include is refused. This method applies #line directives itself, because
        /// libvkd3d-shader 2.2 ignores them. The library also leaves the lines of excluded #if blocks out of its line
        /// count, so resolve conditional blocks before the code whose lines matter. A failed compile is a result, not an
        /// exception. Throws InvalidOperationException when the library is not available.
        /// </summary>
        public static unsafe ShaderCompilation Compile(string p_Source, string p_Profile, string p_EntryPoint = "Main", string p_SourceName = "Material")
        {
            if (!IsAvailable(out var s_Problem))
                throw new InvalidOperationException(s_Problem);

            var s_Lines = new LineMap(p_Source, p_SourceName);
            var s_Source = Encoding.UTF8.GetBytes(s_Lines.Source);
            var s_EntryPoint = Encoding.UTF8.GetBytes(p_EntryPoint + '\0');
            var s_Profile = Encoding.UTF8.GetBytes(p_Profile + '\0');
            var s_SourceName = Encoding.UTF8.GetBytes(p_SourceName + '\0');
            var s_Option = new Vkd3dShader.CompileOption { Name = Vkd3dShader.CompileOptionApiVersion, Value = Vkd3dShader.ApiVersion2_2 };

            var s_Output = new Vkd3dShader.Code();
            byte* s_Messages = null;
            int s_Result;
            fixed (byte* s_SourcePointer = s_Source, s_EntryPointPointer = s_EntryPoint, s_ProfilePointer = s_Profile, s_NamePointer = s_SourceName)
            {
                var s_Preprocess = new Vkd3dShader.PreprocessInfo
                {
                    Type = Vkd3dShader.StructureTypePreprocessInfo,
                    OpenInclude = &RefuseInclude,
                    CloseInclude = &CloseInclude,
                };
                var s_Hlsl = new Vkd3dShader.HlslSourceInfo
                {
                    Type = Vkd3dShader.StructureTypeHlslSourceInfo,
                    Next = &s_Preprocess,
                    EntryPoint = s_EntryPointPointer,
                    Profile = s_ProfilePointer,
                };
                var s_Info = new Vkd3dShader.CompileInfo
                {
                    Type = Vkd3dShader.StructureTypeCompileInfo,
                    Next = &s_Hlsl,
                    Source = new Vkd3dShader.Code { Data = s_SourcePointer, Size = (nuint)s_Source.Length },
                    SourceType = Vkd3dShader.SourceHlsl,
                    TargetType = Vkd3dShader.TargetDxbcTpf,
                    Options = &s_Option,
                    OptionCount = 1,
                    LogLevel = Vkd3dShader.LogLevelWarning,
                    SourceName = s_NamePointer,
                };
                s_Result = Vkd3dShader.Compile(&s_Info, &s_Output, &s_Messages);
            }

            byte[]? s_Bytecode = null;
            try
            {
                if (s_Result >= 0)
                    s_Bytecode = new ReadOnlySpan<byte>(s_Output.Data, checked((int)s_Output.Size)).ToArray();
            }
            finally
            {
                Vkd3dShader.FreeShaderCode(&s_Output);
            }

            var s_Diagnostics = ParseMessages(Vkd3dShader.TakeMessages(s_Messages), p_SourceName, s_Lines, s_Bytecode != null);
            return new ShaderCompilation(s_Bytecode, s_Diagnostics);
        }

        [UnmanagedCallersOnly(CallConvs = [typeof(CallConvCdecl)])]
        static unsafe int RefuseInclude(byte* p_FileName, byte p_Local, byte* p_ParentData, void* p_Context, Vkd3dShader.Code* p_Output) =>
            Vkd3dShader.ErrorNotFound;

        [UnmanagedCallersOnly(CallConvs = [typeof(CallConvCdecl)])]
        static unsafe void CloseInclude(Vkd3dShader.Code* p_Code, void* p_Context)
        {
        }

        static unsafe (string? Version, string? Problem) Probe()
        {
            try
            {
                uint s_Major, s_Minor;
                var s_Version = Marshal.PtrToStringUTF8((IntPtr)Vkd3dShader.GetVersion(&s_Major, &s_Minor)) ?? "";
                if (s_Major < 2 || s_Major == 2 && s_Minor < 2)
                    return (s_Version, $"{s_Version} is older than the required vkd3d-shader 2.2.");

                if (!Supports(Vkd3dShader.SourceHlsl, Vkd3dShader.TargetDxbcTpf))
                    return (s_Version, $"{s_Version} does not compile HLSL to DXBC.");

                if (!Supports(Vkd3dShader.SourceDxbcTpf, Vkd3dShader.TargetNone))
                    return (s_Version, $"{s_Version} does not read DXBC.");

                return (s_Version, null);
            }
            catch (Exception s_Exception) when (s_Exception is DllNotFoundException or EntryPointNotFoundException)
            {
                return (null, $"libvkd3d-shader could not be loaded: {s_Exception.Message}");
            }
        }

        static unsafe bool Supports(uint p_Source, uint p_Target)
        {
            uint s_Count;
            var s_Sources = Vkd3dShader.GetSupportedSourceTypes(&s_Count);
            if (!new ReadOnlySpan<uint>(s_Sources, (int)s_Count).Contains(p_Source))
                return false;

            // Scanning reads a source without producing a target, so it needs only the source type.
            if (p_Target == Vkd3dShader.TargetNone)
                return true;

            var s_Targets = Vkd3dShader.GetSupportedTargetTypes(p_Source, &s_Count);
            return new ReadOnlySpan<uint>(s_Targets, (int)s_Count).Contains(p_Target);
        }

        static List<ShaderDiagnostic> ParseMessages(string p_Messages, string p_SourceName, LineMap p_Lines, bool p_Succeeded)
        {
            var s_Diagnostics = new List<ShaderDiagnostic>();
            foreach (var s_Line in p_Messages.Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
            {
                var s_Match = MessagePattern().Match(s_Line);
                if (!s_Match.Success)
                {
                    var s_Severity = p_Succeeded ? ShaderDiagnosticSeverity.Warning : ShaderDiagnosticSeverity.Error;
                    s_Diagnostics.Add(new ShaderDiagnostic(s_Severity, "", s_Line, null, null));
                    continue;
                }

                var s_Code = s_Match.Groups["code"].Value;
                var s_Message = s_Match.Groups["message"].Value;
                string? s_File = null;
                int? s_Number = null;
                if (s_Match.Groups["line"].Success)
                {
                    s_File = s_Match.Groups["file"].Value;
                    s_Number = int.Parse(s_Match.Groups["line"].Value);
                    if (s_File == p_SourceName)
                        (s_File, s_Number) = p_Lines.Map(s_Number.Value);
                }

                // Every include is refused, so failing to open one is always that refusal.
                if (s_Code == "E4002")
                {
                    s_Code = "include";
                    s_Message = $"#include is not allowed. {s_Message}";
                }

                var s_Kind = s_Code.StartsWith('W') ? ShaderDiagnosticSeverity.Warning : ShaderDiagnosticSeverity.Error;
                s_Diagnostics.Add(new ShaderDiagnostic(s_Kind, s_Code, s_Message, s_File, s_Number));
            }

            return s_Diagnostics;
        }

        // "Material:17:45: E5005: text", or without a location "E5033: text".
        [GeneratedRegex(@"^(?:(?<file>.+):(?<line>\d+):\d+: )?(?<code>[EW]\d+): (?<message>.*)$")]
        private static partial Regex MessagePattern();

        [GeneratedRegex(@"^\s*#\s*line\s+(?<line>\d+)(\s+""(?<file>[^""]*)"")?\s*$")]
        private static partial Regex LinePattern();

        /// <summary>The source with its #line directives blanked out, and where each of its lines came from.</summary>
        sealed class LineMap
        {
            public string Source { get; }

            readonly List<(int Physical, string File, int Line)> m_Starts = new();

            public LineMap(string p_Source, string p_SourceName)
            {
                m_Starts.Add((1, p_SourceName, 1));
                var s_Lines = p_Source.Split('\n');
                for (var i = 0; i < s_Lines.Length; i++)
                {
                    var s_Match = LinePattern().Match(s_Lines[i].TrimEnd('\r'));
                    if (!s_Match.Success)
                        continue;

                    var s_File = s_Match.Groups["file"].Success ? s_Match.Groups["file"].Value : m_Starts[^1].File;
                    m_Starts.Add((i + 2, s_File, int.Parse(s_Match.Groups["line"].Value)));
                    s_Lines[i] = "";
                }

                Source = string.Join('\n', s_Lines);
            }

            public (string File, int Line) Map(int p_Physical)
            {
                var s_Start = m_Starts.FindLast(p_S => p_S.Physical <= p_Physical);
                return (s_Start.File, s_Start.Line + p_Physical - s_Start.Physical);
            }
        }
    }
}

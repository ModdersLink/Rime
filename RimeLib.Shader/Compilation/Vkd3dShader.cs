using System;
using System.Reflection;
using System.Runtime.InteropServices;

namespace RimeLib.Shader.Compilation
{
    /// <summary>The parts of libvkd3d-shader (vkd3d_shader.h, API version 2.2) that the compiler and the program reader use.</summary>
    internal static unsafe class Vkd3dShader
    {
        const string c_Library = "vkd3d-shader";

        public const uint StructureTypeCompileInfo = 0;
        public const uint StructureTypeScanDescriptorInfo = 2;
        public const uint StructureTypeHlslSourceInfo = 6;
        public const uint StructureTypePreprocessInfo = 7;
        public const uint StructureTypeScanSignatureInfo = 9;

        public const uint SourceDxbcTpf = 1;
        public const uint SourceHlsl = 2;
        public const uint TargetNone = 0;
        public const uint TargetDxbcTpf = 5;

        public const uint CompileOptionApiVersion = 4;
        public const uint ApiVersion2_2 = 22;
        public const uint LogLevelWarning = 2;

        public const int ErrorNotFound = -7;

        public const uint DescriptorTypeSrv = 0;
        public const uint DescriptorTypeUav = 1;
        public const uint DescriptorTypeCbv = 2;
        public const uint DescriptorTypeSampler = 3;

        [StructLayout(LayoutKind.Sequential)]
        public struct Code
        {
            public void* Data;
            public nuint Size;
        }

        [StructLayout(LayoutKind.Sequential)]
        public struct CompileOption
        {
            public uint Name;
            public uint Value;
        }

        [StructLayout(LayoutKind.Sequential)]
        public struct CompileInfo
        {
            public uint Type;
            public void* Next;
            public Code Source;
            public uint SourceType;
            public uint TargetType;
            public CompileOption* Options;
            public uint OptionCount;
            public uint LogLevel;
            public byte* SourceName;
        }

        [StructLayout(LayoutKind.Sequential)]
        public struct PreprocessInfo
        {
            public uint Type;
            public void* Next;
            public void* Macros;
            public uint MacroCount;
            public delegate* unmanaged[Cdecl]<byte*, byte, byte*, void*, Code*, int> OpenInclude;
            public delegate* unmanaged[Cdecl]<Code*, void*, void> CloseInclude;
            public void* IncludeContext;
        }

        [StructLayout(LayoutKind.Sequential)]
        public struct HlslSourceInfo
        {
            public uint Type;
            public void* Next;
            public byte* EntryPoint;
            public Code SecondaryCode;
            public byte* Profile;
        }

        [StructLayout(LayoutKind.Sequential)]
        public struct DescriptorInfo
        {
            public uint Type;
            public uint RegisterSpace;
            public uint RegisterIndex;
            public uint ResourceType;
            public uint ResourceDataType;
            public uint Flags;
            public uint Count;
        }

        [StructLayout(LayoutKind.Sequential)]
        public struct ScanDescriptorInfo
        {
            public uint Type;
            public void* Next;
            public DescriptorInfo* Descriptors;
            public uint DescriptorCount;
        }

        [StructLayout(LayoutKind.Sequential)]
        public struct SignatureElement
        {
            public byte* SemanticName;
            public uint SemanticIndex;
            public uint StreamIndex;
            public uint SysvalSemantic;
            public uint ComponentType;
            public uint RegisterIndex;
            public uint Mask;
            public uint UsedMask;
            public uint MinPrecision;
        }

        [StructLayout(LayoutKind.Sequential)]
        public struct Signature
        {
            public SignatureElement* Elements;
            public uint ElementCount;
        }

        [StructLayout(LayoutKind.Sequential)]
        public struct ScanSignatureInfo
        {
            public uint Type;
            public void* Next;
            public Signature Input;
            public Signature Output;
            public Signature PatchConstant;
        }

        [StructLayout(LayoutKind.Sequential)]
        public struct DxbcSection
        {
            public uint Tag;
            public Code Data;
        }

        [StructLayout(LayoutKind.Sequential)]
        public struct DxbcDescription
        {
            public uint Tag;
            public fixed uint Checksum[4];
            public uint Version;
            public nuint Size;
            public nuint SectionCount;
            public DxbcSection* Sections;
        }

        static readonly string[] s_FileNames = OperatingSystem.IsWindows()
            ? ["libvkd3d-shader-1.dll", "vkd3d-shader.dll"]
            : OperatingSystem.IsMacOS()
                ? ["libvkd3d-shader.1.dylib", "libvkd3d-shader.dylib"]
                : ["libvkd3d-shader.so.1", "libvkd3d-shader.so"];

        // Distributions ship the unversioned name only in their development packages, so try the
        // file names the library is installed under, in the application directory first.
        static Vkd3dShader() => NativeLibrary.SetDllImportResolver(typeof(Vkd3dShader).Assembly, Resolve);

        static IntPtr Resolve(string p_Name, Assembly p_Assembly, DllImportSearchPath? p_SearchPath)
        {
            if (p_Name != c_Library)
                return IntPtr.Zero;

            foreach (var s_FileName in s_FileNames)
            {
                if (NativeLibrary.TryLoad(s_FileName, p_Assembly, p_SearchPath, out var s_Handle))
                    return s_Handle;
            }

            return IntPtr.Zero;
        }

        [DllImport(c_Library, EntryPoint = "vkd3d_shader_get_version")]
        public static extern byte* GetVersion(uint* p_Major, uint* p_Minor);

        [DllImport(c_Library, EntryPoint = "vkd3d_shader_get_supported_source_types")]
        public static extern uint* GetSupportedSourceTypes(uint* p_Count);

        [DllImport(c_Library, EntryPoint = "vkd3d_shader_get_supported_target_types")]
        public static extern uint* GetSupportedTargetTypes(uint p_SourceType, uint* p_Count);

        [DllImport(c_Library, EntryPoint = "vkd3d_shader_compile")]
        public static extern int Compile(CompileInfo* p_Info, Code* p_Output, byte** p_Messages);

        [DllImport(c_Library, EntryPoint = "vkd3d_shader_scan")]
        public static extern int Scan(CompileInfo* p_Info, byte** p_Messages);

        [DllImport(c_Library, EntryPoint = "vkd3d_shader_parse_dxbc")]
        public static extern int ParseDxbc(Code* p_Dxbc, uint p_Flags, DxbcDescription* p_Description, byte** p_Messages);

        [DllImport(c_Library, EntryPoint = "vkd3d_shader_free_messages")]
        public static extern void FreeMessages(byte* p_Messages);

        [DllImport(c_Library, EntryPoint = "vkd3d_shader_free_shader_code")]
        public static extern void FreeShaderCode(Code* p_Code);

        [DllImport(c_Library, EntryPoint = "vkd3d_shader_free_scan_descriptor_info")]
        public static extern void FreeScanDescriptorInfo(ScanDescriptorInfo* p_Info);

        [DllImport(c_Library, EntryPoint = "vkd3d_shader_free_scan_signature_info")]
        public static extern void FreeScanSignatureInfo(ScanSignatureInfo* p_Info);

        [DllImport(c_Library, EntryPoint = "vkd3d_shader_free_dxbc")]
        public static extern void FreeDxbc(DxbcDescription* p_Description);

        /// <summary>The messages a call returned, as text, freed afterwards.</summary>
        public static string TakeMessages(byte* p_Messages)
        {
            var s_Text = Marshal.PtrToStringUTF8((IntPtr)p_Messages) ?? "";
            FreeMessages(p_Messages);
            return s_Text;
        }
    }
}

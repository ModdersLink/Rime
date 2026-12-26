using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using RimeLib.Content.Mounting;
using RimeLib.Frostbite;

namespace RimeLib.Shader
{
    /// <summary>Writes shader databases (the resource behind a level's <c>/shaderdb</c>).</summary>
    public interface IShaderDatabaseBuilder : IEngineInterface
    {
        /// <summary>Reads a database and writes it back unchanged, to check the writer.</summary>
        byte[] RoundTrip(IReadableObject p_Data);

        /// <summary>The database with other names for the textures that its shaders are drawn with, none where a texture stays.</summary>
        byte[] RenameTextures(IReadableObject p_Data, Func<string, string?> p_NewName);

        /// <summary>One line per render path: its shader, solution and permutation counts.</summary>
        string Describe(IReadableObject p_Data);

        /// <summary>
        /// A database holding the given shaders, taken from the sources in order: each shader comes
        /// from the first source that has it, and with <paramref name="p_AllSolutions"/> also gets
        /// the solutions only later sources have. Returns the shaders no source has in <paramref name="p_Missing"/>.
        /// Every pixel program is regenerated from its recovered graph; throws BuildException when one does not regenerate.
        /// </summary>
        byte[] Build(IEnumerable<IReadableObject> p_Sources, IReadOnlyCollection<string> p_Shaders, bool p_AllSolutions,
            TextWriter p_Log, out List<string> p_Missing);

        /// <summary>
        /// Compares two databases by content, whatever the record order: which shaders each has, and
        /// per shader which solutions, with what they use.
        /// </summary>
        void Compare(IReadableObject p_Built, IReadableObject p_Reference, IReadOnlyDictionary<uint, string> p_Names, TextWriter p_Writer);

        /// <summary>The keys of the shaders a database holds, across its render paths.</summary>
        ISet<uint> GetShaderKeys(IReadableObject p_Data);

        /// <summary>What a database holds, read in one go: most of the time goes to reading it.</summary>
        /// <param name="p_Parameter">The parameter of <see cref="ShaderDatabaseContents.Reading"/>.</param>
        ShaderDatabaseContents GetContents(IReadableObject p_Data, string p_Parameter);

        /// <summary>The key a database stores a shader under.</summary>
        uint GetShaderKey(string p_Name);

        /// <summary>
        /// Whether the bundle holding the database ships every shader it names, those only other
        /// bundles draw with included, rather than leaving those to the bundles that draw with them.
        /// </summary>
        bool ShipsEveryShader => false;

        /// <summary>The vertex declarations a database's solutions are for.</summary>
        ShaderDeclarations GetDeclarations(IReadableObject p_Data);

        /// <summary>The solutions of a shader with a pixel shader, in every render path of a database; none where it has no such shader.</summary>
        IReadOnlyList<ShaderSolutionPixel> GetPixelShaders(IReadableObject p_Data, uint p_Key);

        /// <summary>Those of several shaders, by key, for which the database is read once.</summary>
        IReadOnlyDictionary<uint, IReadOnlyList<ShaderSolutionPixel>> GetPixelShaders(IReadableObject p_Data, IEnumerable<uint> p_Keys);

        /// <summary>Lets go of the databases <see cref="GetPixelShaders"/> keeps parsed for the next call.</summary>
        void Release();

        /// <summary>Every render path of a database with its shaders, each named by its asset in the mounted game.</summary>
        IReadOnlyList<ShaderRenderPathEntry> ReadShaders(IReadableObject p_Data, IEngineMounter p_Names);
    }

    /// <summary>What a shader database holds.</summary>
    /// <param name="Keys">The keys of its shaders, across its render paths.</param>
    /// <param name="Reading">The shaders with a pixel shader that reads the texture the engine or a material sets by one parameter, by key.</param>
    public sealed record ShaderDatabaseContents(IReadOnlySet<uint> Keys, IReadOnlyCollection<string> RenderPaths, ShaderDeclarations Declarations,
        IReadOnlySet<uint> Reading);

    /// <summary>A render path of a shader database and its shaders in table order.</summary>
    public sealed record ShaderRenderPathEntry(string Name, IReadOnlyList<ShaderEntry> Shaders);

    /// <summary>A shader of one render path: its key, its asset name, the textures it streams by name and by parameter, and its solutions in order.</summary>
    public sealed record ShaderEntry(uint Key, string Name, IReadOnlyList<string> StreamedTextures, IReadOnlyList<string> StreamedParameters,
        IReadOnlyList<ShaderSolutionEntry> Solutions);

    /// <summary>
    /// A solution of a shader: its position in the shader's solutions, its index in the render path's solution pool, its
    /// state, its vertex and pixel programs and the constant block the solution adds to each.
    /// </summary>
    public sealed record ShaderSolutionEntry(int Index, int Pool, ulong StateHash, ShaderStateEntry State, ShaderStageEntry? Vertex, ShaderStageEntry? Pixel,
        ShaderConstantsEntry? VertexConstants, ShaderConstantsEntry? PixelConstants);

    /// <summary>
    /// A solution state, enum values by their engine names. A field the database's reader does not decode is null.
    /// </summary>
    /// <param name="Packed">The packed state word, packed flags and quality of an engine that packs its state, null for one that does not.</param>
    public sealed record ShaderStateEntry(
        uint DeclarationHash,
        uint VertexFragmentHash,
        int BoolPermutation,
        string? Mode,
        string? ObjectLighting,
        string? GeometrySpace,
        string? Skinning,
        string? Instancing,
        int? Technique,
        int? ColorScale,
        bool OutdoorLightEnable,
        string OutdoorLightShadowmapMethod,
        string OutdoorLightShadowmapQuality,
        bool OutdoorLightTransparencyShadowmapEnable,
        int OutdoorLightMultisampleCount,
        ShaderPackedState? Packed);

    public readonly record struct ShaderPackedState(uint State, byte Flags, byte Quality);

    /// <summary>A program a solution runs, with its stored instruction count.</summary>
    public sealed record ShaderStageEntry(byte[] Bytecode, uint InstructionCount)
    {
        /// <summary>The elements of the program's output signature, -1 where it is no DXBC program.</summary>
        public int Outputs => OutputsOf(Bytecode);

        /// <summary>The elements of a program's output signature - four for a g-buffer pixel program - or -1 where it is no DXBC program.</summary>
        public static int OutputsOf(byte[] p_Bytecode) =>
            p_Bytecode.AsSpan().StartsWith("DXBC"u8) ? Compilation.ShaderProgram.Read(p_Bytecode).Outputs.Count : -1;
    }

    /// <summary>
    /// A constant block: the textures it binds by register, the textures and values the engine sets by name, and its
    /// value constants (four floats each) from their first register.
    /// </summary>
    public sealed record ShaderConstantsEntry(IReadOnlyList<ShaderTextureEntry> Textures, IReadOnlyList<ShaderExternalTexture> ExternalTextures,
        IReadOnlyList<ShaderExternalValue> ExternalValues, int ValueStart, IReadOnlyList<float[]> Values);

    public sealed record ShaderTextureEntry(string Name, int Register);

    public sealed record ShaderExternalTexture(string Name, uint Handle, int Slot, bool Required);

    /// <param name="Reserved">The stored padding after Required.</param>
    public sealed record ShaderExternalValue(string Name, uint Handle, int Slot, int ArraySize, int Size, bool Required, int Reserved, float[] Default);

    /// <summary>A solution of a shader: the render path it is in, its index among the shader's solutions there, its pixel shader and the vertex shader drawn with it.</summary>
    /// <param name="VertexInputs">What the inputs of the vertex shader hold, by their semantic index.</param>
    public sealed record ShaderSolutionPixel(string RenderPath, int Index, byte[] Bytecode, byte[]? Vertex,
        IReadOnlyDictionary<int, VertexValue?[]> VertexInputs)
    {
        /// <summary>The elements of the pixel shader's output signature, -1 where it is no DXBC program.</summary>
        public int Outputs => ShaderStageEntry.OutputsOf(Bytecode);

        public void Write(BinaryWriter p_Writer)
        {
            p_Writer.Write(RenderPath);
            p_Writer.Write(Index);
            WriteShaders(p_Writer);
        }

        /// <summary>Writes its shaders and what the vertex shader's inputs hold, without where it is in its database.</summary>
        public void WriteShaders(BinaryWriter p_Writer)
        {
            p_Writer.Write(Bytecode.Length);
            p_Writer.Write(Bytecode);
            p_Writer.Write(Vertex?.Length ?? -1);
            if (Vertex != null)
                p_Writer.Write(Vertex);
            p_Writer.Write(VertexInputs.Count);
            foreach (var (s_Index, s_Values) in VertexInputs.OrderBy(p_I => p_I.Key))
            {
                p_Writer.Write(s_Index);
                VertexValue.Write(p_Writer, s_Values);
            }
        }

        public static ShaderSolutionPixel Read(BinaryReader p_Reader)
        {
            var (s_Path, s_Index) = (p_Reader.ReadString(), p_Reader.ReadInt32());
            var s_Bytecode = p_Reader.ReadBytes(p_Reader.ReadInt32());
            var s_Vertex = p_Reader.ReadInt32() is var s_Length and >= 0 ? p_Reader.ReadBytes(s_Length) : null;
            var s_Inputs = new Dictionary<int, VertexValue?[]>();
            for (var s_Left = p_Reader.ReadInt32(); s_Left > 0; s_Left--)
                s_Inputs[p_Reader.ReadInt32()] = VertexValue.Read(p_Reader);
            return new ShaderSolutionPixel(s_Path, s_Index, s_Bytecode, s_Vertex, s_Inputs);
        }
    }

    /// <summary>
    /// The skinning and instancing methods of a solution (fb::ShaderSkinningMethod, fb::ShaderInstancingMethod), each
    /// null where the database's states are not decoded that far.
    /// </summary>
    public readonly record struct ShaderSolutionMethods(int? Skinning, int? Instancing);

    /// <summary>
    /// The vertex declarations shaders have solutions for: per shader key the declaration hashes,
    /// and each declaration as stored, by hash. A shader draws a mesh subset only with a solution
    /// for its declaration.
    /// </summary>
    /// <param name="Methods">Per shader key and declaration hash the methods of each solution for both.</param>
    /// <param name="Lightmapped">The shaders, declarations and skinning methods of the solutions that draw with a lightmap.</param>
    /// <param name="StateHashMismatches">Solutions whose stored state hash is not their state's.</param>
    public sealed record ShaderDeclarations(
        IReadOnlyDictionary<uint, IReadOnlySet<uint>> ByShader,
        IReadOnlyDictionary<(uint Shader, uint Declaration), IReadOnlySet<ShaderSolutionMethods>> Methods,
        IReadOnlyDictionary<uint, byte[]> Declarations,
        IReadOnlySet<(uint Shader, uint Declaration, int? Skinning)> Lightmapped,
        int StateHashMismatches)
    {
        public static ShaderDeclarations Merge(IEnumerable<ShaderDeclarations> p_All)
        {
            var s_ByShader = new Dictionary<uint, HashSet<uint>>();
            var s_Methods = new Dictionary<(uint, uint), HashSet<ShaderSolutionMethods>>();
            var s_Declarations = new Dictionary<uint, byte[]>();
            var s_Lightmapped = new HashSet<(uint, uint, int?)>();
            var s_Mismatches = 0;
            foreach (var s_One in p_All)
            {
                foreach (var (s_Key, s_Hashes) in s_One.ByShader)
                {
                    if (!s_ByShader.TryGetValue(s_Key, out var s_Known))
                        s_ByShader[s_Key] = s_Known = new HashSet<uint>();
                    s_Known.UnionWith(s_Hashes);
                }

                foreach (var (s_Key, s_Observed) in s_One.Methods)
                {
                    if (!s_Methods.TryGetValue(s_Key, out var s_Known))
                        s_Methods[s_Key] = s_Known = new HashSet<ShaderSolutionMethods>();
                    s_Known.UnionWith(s_Observed);
                }

                foreach (var (s_Hash, s_Declaration) in s_One.Declarations)
                    s_Declarations.TryAdd(s_Hash, s_Declaration);
                s_Lightmapped.UnionWith(s_One.Lightmapped);
                s_Mismatches += s_One.StateHashMismatches;
            }

            return Of(s_ByShader, s_Methods, s_Declarations, s_Lightmapped, s_Mismatches);
        }

        /// <summary>The declarations as collected while reading.</summary>
        public static ShaderDeclarations Of(Dictionary<uint, HashSet<uint>> p_ByShader, Dictionary<(uint, uint), HashSet<ShaderSolutionMethods>> p_Methods,
            Dictionary<uint, byte[]> p_Declarations, HashSet<(uint, uint, int?)> p_Lightmapped, int p_Mismatches) =>
            new(p_ByShader.ToDictionary(p_P => p_P.Key, p_P => (IReadOnlySet<uint>)p_P.Value),
                p_Methods.ToDictionary(p_P => p_P.Key, p_P => (IReadOnlySet<ShaderSolutionMethods>)p_P.Value),
                p_Declarations, p_Lightmapped, p_Mismatches);

        /// <summary>Writes the declarations for <see cref="Read"/>.</summary>
        public void Write(BinaryWriter p_Writer)
        {
            p_Writer.Write(ByShader.Count);
            foreach (var (s_Key, s_Hashes) in ByShader)
            {
                p_Writer.Write(s_Key);
                p_Writer.Write(s_Hashes.Count);
                foreach (var s_Hash in s_Hashes)
                    p_Writer.Write(s_Hash);
            }

            p_Writer.Write(Methods.Count);
            foreach (var ((s_Key, s_Hash), s_Observed) in Methods)
            {
                p_Writer.Write(s_Key);
                p_Writer.Write(s_Hash);
                p_Writer.Write(s_Observed.Count);
                foreach (var (s_Skinning, s_Instancing) in s_Observed)
                {
                    p_Writer.Write(s_Skinning ?? int.MinValue);
                    p_Writer.Write(s_Instancing ?? int.MinValue);
                }
            }

            p_Writer.Write(Declarations.Count);
            foreach (var (s_Hash, s_Declaration) in Declarations)
            {
                p_Writer.Write(s_Hash);
                p_Writer.Write(s_Declaration.Length);
                p_Writer.Write(s_Declaration);
            }

            p_Writer.Write(Lightmapped.Count);
            foreach (var (s_Key, s_Hash, s_Skinning) in Lightmapped)
            {
                p_Writer.Write(s_Key);
                p_Writer.Write(s_Hash);
                p_Writer.Write(s_Skinning ?? int.MinValue);
            }

            p_Writer.Write(StateHashMismatches);
        }

        public static ShaderDeclarations Read(BinaryReader p_Reader)
        {
            int? Method() => p_Reader.ReadInt32() is var s_Method and not int.MinValue ? s_Method : null;

            var s_ByShader = new Dictionary<uint, HashSet<uint>>();
            for (var s_Left = p_Reader.ReadInt32(); s_Left > 0; s_Left--)
                s_ByShader[p_Reader.ReadUInt32()] = Enumerable.Range(0, p_Reader.ReadInt32()).Select(_ => p_Reader.ReadUInt32()).ToHashSet();

            var s_Methods = new Dictionary<(uint, uint), HashSet<ShaderSolutionMethods>>();
            for (var s_Left = p_Reader.ReadInt32(); s_Left > 0; s_Left--)
                s_Methods[(p_Reader.ReadUInt32(), p_Reader.ReadUInt32())] =
                    Enumerable.Range(0, p_Reader.ReadInt32()).Select(_ => new ShaderSolutionMethods(Method(), Method())).ToHashSet();

            var s_Declarations = new Dictionary<uint, byte[]>();
            for (var s_Left = p_Reader.ReadInt32(); s_Left > 0; s_Left--)
                s_Declarations[p_Reader.ReadUInt32()] = p_Reader.ReadBytes(p_Reader.ReadInt32());

            var s_Lightmapped = new HashSet<(uint, uint, int?)>();
            for (var s_Left = p_Reader.ReadInt32(); s_Left > 0; s_Left--)
                s_Lightmapped.Add((p_Reader.ReadUInt32(), p_Reader.ReadUInt32(), Method()));

            return Of(s_ByShader, s_Methods, s_Declarations, s_Lightmapped, p_Reader.ReadInt32());
        }

        /// <summary>Whether the shader has a solution for the declaration.</summary>
        public bool Draws(uint p_Shader, uint p_Declaration) => ByShader.TryGetValue(p_Shader, out var s_Hashes) && s_Hashes.Contains(p_Declaration);

        /// <summary>Whether the shader has a solution that draws the declaration with a lightmap, with any skinning method where it is null.</summary>
        public bool DrawsLightmapped(uint p_Shader, uint p_Declaration, int? p_Skinning) => p_Skinning == null
            ? Lightmapped.Any(p_L => p_L.Shader == p_Shader && p_L.Declaration == p_Declaration)
            : Lightmapped.Contains((p_Shader, p_Declaration, p_Skinning));

        /// <summary>
        /// Whether the shader has a solution for the declaration with the skinning method, any where it is null: a
        /// skinned mesh's varies with its bones.
        /// </summary>
        public bool Draws(uint p_Shader, uint p_Declaration, int? p_Skinning) => Draws(p_Shader, p_Declaration, p_Skinning, null);

        /// <summary>
        /// Whether the shader has one solution for the declaration with both the skinning method and the instancing
        /// method, either one any where null. A method the database does not decode matches only a null one.
        /// </summary>
        public bool Draws(uint p_Shader, uint p_Declaration, int? p_Skinning, int? p_Instancing) =>
            Methods.TryGetValue((p_Shader, p_Declaration), out var s_Observed) && s_Observed.Any(p_M =>
                (p_Skinning == null || p_M.Skinning == p_Skinning) && (p_Instancing == null || p_M.Instancing == p_Instancing));
    }
}

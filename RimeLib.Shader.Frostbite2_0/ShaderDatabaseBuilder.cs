using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using RimeLib.Content.Mounting;
using RimeLib.Frostbite;
using RimeLib.Shader.Compilation;
using RimeLib.IO;
using RimeLib.Shader.Frostbite2_0.Frostbite;
using RimeLib.Shader.Frostbite2_0.Frostbite.Shaders;
using RimeLib.Shader.Frostbite2_0.Frostbite.Solutions;
using fb;

namespace RimeLib.Shader.Frostbite2_0;

/// <summary>Reads, writes and merges shader databases through the <see cref="ShaderDatabaseContainer"/> structs.</summary>
public class ShaderDatabaseBuilder : IShaderDatabaseBuilder
{
    public virtual EngineType[] GetSupportedEngines() => new[] { EngineType.Frostbite2_0 };

    public virtual bool ShipsEveryShader => false;

    protected virtual ShaderDatabaseContainer CreateContainer() => new();

    protected virtual ShaderDatabaseMerger CreateMerger(IEnumerable<uint> p_Wanted, bool p_AllSolutions) => new(p_Wanted, p_AllSolutions);

    private ShaderDatabaseContainer Read(IReadableObject p_Data)
    {
        var s_Container = CreateContainer();
        s_Container.Deserialize(p_Data);
        return s_Container;
    }

    private const int c_KeptContainers = 4;

    private readonly LinkedList<(IReadableObject Data, Lazy<ShaderDatabaseContainer> Container)> m_Kept = new();

    /// <summary>
    /// The container of a database looked into again and again, for reading only: the last few stay parsed. A conversion
    /// looks up hundreds of shaders one by one, and parsing a database takes far longer.
    /// </summary>
    private ShaderDatabaseContainer ReadKept(IReadableObject p_Data)
    {
        Lazy<ShaderDatabaseContainer> s_Container;
        lock (m_Kept)
        {
            var s_Node = m_Kept.First;
            while (s_Node != null && !ReferenceEquals(s_Node.Value.Data, p_Data))
                s_Node = s_Node.Next;

            if (s_Node == null)
            {
                s_Node = new((p_Data, new Lazy<ShaderDatabaseContainer>(() => Read(p_Data))));
                if (m_Kept.Count == c_KeptContainers)
                    m_Kept.RemoveLast();
            }
            else
            {
                m_Kept.Remove(s_Node);
            }

            m_Kept.AddFirst(s_Node);
            s_Container = s_Node.Value.Container;
        }

        return s_Container.Value;
    }

    public void Release()
    {
        lock (m_Kept)
            m_Kept.Clear();
    }

    private static byte[] Write(ShaderDatabaseContainer p_Container) => p_Container.Serialize(out var s_Data) ? s_Data : [];

    public byte[] RoundTrip(IReadableObject p_Data) => Write(Read(p_Data));

    public byte[] RenameTextures(IReadableObject p_Data, Func<string, string?> p_NewName)
    {
        var s_Container = Read(p_Data);
        foreach (var s_Database in s_Container.Databases.Values)
        {
            foreach (var s_Texture in s_Database.Constants.SelectMany(p_C => p_C.Textures))
                s_Texture.Name = p_NewName(s_Texture.Name) ?? s_Texture.Name;
            foreach (var s_Texture in s_Database.ShaderInfos.SelectMany(p_S => p_S.StreamableTextures))
                s_Texture.Name = p_NewName(s_Texture.Name) ?? s_Texture.Name;
        }

        return Write(s_Container);
    }

    public string Describe(IReadableObject p_Data) => string.Join("\n", Read(p_Data).Databases.Values.Select(p_D =>
        $"render path {p_D.RenderPath}: {p_D.ShaderInfos.Count} shaders, " +
        string.Join(", ", p_D.PoolCounts().Select(p_P => $"{p_P.Count} {p_P.Name}")) +
        $", {p_D.Declarations.Count} declarations"));

    public ISet<uint> GetShaderKeys(IReadableObject p_Data) => ShaderKeys(Read(p_Data));

    private static HashSet<uint> ShaderKeys(ShaderDatabaseContainer p_Container) =>
        p_Container.Databases.Values.SelectMany(p_D => p_D.ShaderInfos).Select(p_S => p_S.Key).ToHashSet();

    public ShaderDatabaseContents GetContents(IReadableObject p_Data, string p_Parameter)
    {
        var s_Container = Read(p_Data);
        return new ShaderDatabaseContents(ShaderKeys(s_Container), s_Container.Databases.Values.Select(p_D => p_D.RenderPath.ToString()).ToList(),
            Declarations(s_Container), ShadersReading(s_Container, p_Parameter));
    }

    public uint GetShaderKey(string p_Name) => RimeLib.Frostbite.Utils.HashQuickLowerCase(p_Name);

    public ShaderDeclarations GetDeclarations(IReadableObject p_Data) => Declarations(Read(p_Data));

    private ShaderDeclarations Declarations(ShaderDatabaseContainer p_Container)
    {
        var s_ByShader = new Dictionary<uint, HashSet<uint>>();
        var s_Methods = new Dictionary<(uint, uint), HashSet<ShaderSolutionMethods>>();
        var s_Declarations = new Dictionary<uint, byte[]>();
        var s_Lightmapped = new HashSet<(uint, uint, int?)>();
        var s_Mismatches = 0;
        foreach (var s_Database in p_Container.Databases.Values)
        {
            foreach (var s_Shader in s_Database.ShaderInfos)
            {
                if (!s_ByShader.TryGetValue(s_Shader.Key, out var s_Hashes))
                    s_ByShader[s_Shader.Key] = s_Hashes = new HashSet<uint>();
                // A shadow draws a mesh's positions alone, in a layout its surface has no solution for.
                var s_Surfaces = s_Shader.Solutions.Where(p_S => p_S.State.Mode != ShaderRenderMode.ShaderRenderMode_ZOnly).ToList();
                foreach (var s_Solution in s_Surfaces.Count > 0 ? s_Surfaces : s_Shader.Solutions.AsEnumerable())
                {
                    var s_Declaration = s_Solution.State.GeometryDeclarationHash;
                    s_Hashes.Add(s_Declaration);
                    if (!s_Methods.TryGetValue((s_Shader.Key, s_Declaration), out var s_Observed))
                        s_Methods[(s_Shader.Key, s_Declaration)] = s_Observed = new HashSet<ShaderSolutionMethods>();
                    s_Observed.Add(Methods(s_Solution.State));
                    if (s_Solution.State.ObjectLighting == ShaderObjectLighting.ShaderObjectLighting_LightMap)
                        s_Lightmapped.Add((s_Shader.Key, s_Declaration, Methods(s_Solution.State).Skinning));
                    if (s_Solution.State.Hash != s_Solution.StateHash)
                        ++s_Mismatches;
                }
            }

            foreach (var s_Declaration in s_Database.Declarations)
            {
                if (s_Declaration.Desc.Serialize(out var s_Bytes))
                    s_Declarations.TryAdd(s_Declaration.Hash, s_Bytes);
            }
        }

        return ShaderDeclarations.Of(s_ByShader, s_Methods, s_Declarations, s_Lightmapped, s_Mismatches);
    }

    /// <summary>The skinning and instancing methods a solution state holds.</summary>
    protected virtual ShaderSolutionMethods Methods(ShaderSolutionState p_State) => new((int)p_State.SkinningMethod, (int)p_State.InstancingMethod);

    public IReadOnlyList<ShaderSolutionPixel> GetPixelShaders(IReadableObject p_Data, uint p_Key) => PixelShaders(ReadKept(p_Data), p_Key);

    public IReadOnlyDictionary<uint, IReadOnlyList<ShaderSolutionPixel>> GetPixelShaders(IReadableObject p_Data, IEnumerable<uint> p_Keys)
    {
        var s_Container = ReadKept(p_Data);
        return p_Keys.Distinct().ToDictionary(p_K => p_K, p_K => PixelShaders(s_Container, p_K));
    }

    private IReadOnlyList<ShaderSolutionPixel> PixelShaders(ShaderDatabaseContainer p_Container, uint p_Key)
    {
        var s_Result = new List<ShaderSolutionPixel>();
        foreach (var (s_Path, s_Database) in p_Container.Databases)
        {
            var s_Info = s_Database.ShaderInfos.FirstOrDefault(p_I => p_I.Key == p_Key);
            if (s_Info == null)
                continue;

            for (var i = 0; i < s_Info.Solutions.Length; i++)
            {
                if (s_Info.Solutions[i].PixelPermutation?.ShaderBytecode is { Length: > 0 } s_Bytecode)
                    s_Result.Add(new ShaderSolutionPixel(s_Path.ToString(), i, s_Bytecode, s_Info.Solutions[i].VertexPermutation?.ShaderBytecode is { Length: > 0 } s_Vertex ? s_Vertex : null,
                        VertexInputs(s_Info.Solutions[i])));
            }
        }

        return s_Result;
    }

    /// <summary>What the inputs of a solution's vertex shader hold, by their semantic index.</summary>
    protected virtual IReadOnlyDictionary<int, VertexValue?[]> VertexInputs(ShaderSolution p_Solution) => VertexShaderInputs.Read(p_Solution);

    private static HashSet<uint> ShadersReading(ShaderDatabaseContainer p_Container, string p_Parameter) =>
        p_Container.Databases.SelectMany(p_D => p_D.Value.ShaderInfos)
            .Where(p_I => p_I.Solutions.Any(p_S => p_S.PixelConstants?.ExternalTextures.Any(p_T => p_T.Name == p_Parameter) == true))
            .Select(p_I => p_I.Key).ToHashSet();

    public IReadOnlyList<ShaderRenderPathEntry> ReadShaders(IReadableObject p_Data, IEngineMounter p_Names)
    {
        var s_Result = new List<ShaderRenderPathEntry>();
        foreach (var (s_Path, s_Database) in Read(p_Data).Databases)
        {
            s_Database.ResolveNames(p_Names);
            s_Result.Add(new ShaderRenderPathEntry(s_Path.ToString(), s_Database.Shaders.Select(p_S => new ShaderEntry(p_S.Value.Key, p_S.Key,
                p_S.Value.StreamableTextures.Select(p_T => p_T.Name).ToList(),
                p_S.Value.StreamableExternalTextures.Select(p_T => p_T.ParameterName).ToList(),
                p_S.Value.Solutions.Select((p_Solution, i) => new ShaderSolutionEntry(i, p_S.Value.SolutionIndices[i], p_Solution.StateHash, State(p_Solution.State),
                    Stage(p_Solution.VertexPermutation), Stage(p_Solution.PixelPermutation),
                    Constants(p_Solution.VertexConstants), Constants(p_Solution.PixelConstants))).ToList())).ToList()));
        }

        return s_Result;
    }

    /// <summary>A solution state as the read projection reports it.</summary>
    protected virtual ShaderStateEntry State(ShaderSolutionState p_State) => new(
        p_State.GeometryDeclarationHash,
        p_State.VertexShaderFragmentNameHash,
        p_State.BoolPermutation,
        p_State.Mode.ToString(),
        p_State.ObjectLighting.ToString(),
        p_State.GeometrySpace.ToString(),
        p_State.SkinningMethod.ToString(),
        p_State.InstancingMethod.ToString(),
        p_State.Technique,
        p_State.ColorScale,
        p_State.OutdoorLightEnable,
        p_State.OutdoorLightShadowmapMethod.ToString(),
        p_State.OutdoorLightShadowmapQuality.ToString(),
        p_State.OutdoorLightTransparencyShadowmapEnable,
        p_State.OutdoorLightMultisampleCount,
        null);

    static ShaderStageEntry? Stage(ShaderPermutation? p_Permutation) =>
        p_Permutation == null ? null : new ShaderStageEntry(p_Permutation.ShaderBytecode, p_Permutation.InstructionCount);

    static ShaderConstantsEntry? Constants(ShaderConstant? p_Constants) => p_Constants == null ? null : new ShaderConstantsEntry(
        p_Constants.Textures.Select(p_T => new ShaderTextureEntry(p_T.Name, p_T.Index)).ToList(),
        p_Constants.ExternalTextures.Select(p_T => new ShaderExternalTexture(p_T.Name, p_T.Handle, p_T.Index, p_T.Required)).ToList(),
        p_Constants.ExternalValues.Select(p_V => new ShaderExternalValue(p_V.Name, p_V.Handle, p_V.Index, p_V.ArraySize, p_V.Size, p_V.Required, p_V.Reserved,
            [p_V.DefaultValue.x, p_V.DefaultValue.y, p_V.DefaultValue.z, p_V.DefaultValue.w])).ToList(),
        p_Constants.ValueConstantsStart,
        p_Constants.ValueConstants.Select(p_V => new[] { p_V.x, p_V.y, p_V.z, p_V.w }).ToList());

    public byte[] Build(IEnumerable<IReadableObject> p_Sources, IReadOnlyCollection<string> p_Shaders, bool p_AllSolutions,
        TextWriter p_Log, out List<string> p_Missing)
    {
        var s_Keys = p_Shaders.GroupBy(GetShaderKey).ToDictionary(p_G => p_G.Key, p_G => p_G.First());
        var s_Merger = CreateMerger(s_Keys.Keys, p_AllSolutions);

        foreach (var s_Sources in p_Sources.Chunk(4))
        {
            // Without other solutions to collect, the sources stop mattering once every shader is found.
            if (!p_AllSolutions && s_Merger.Found.Count() == s_Keys.Count)
                break;

            foreach (var s_Source in s_Sources.AsParallel().AsOrdered().Select(Read).ToList())
                s_Merger.Add(s_Source);
        }

        var s_Found = s_Merger.Found.ToHashSet();
        p_Missing = s_Keys.Where(p_K => !s_Found.Contains(p_K.Key)).Select(p_K => p_K.Value).OrderBy(p_N => p_N).ToList();
        if (s_Merger.InfoConflicts.Count > 0)
            p_Log.WriteLine($"{s_Merger.InfoConflicts.Count} shader(s) differ in type, flags or textures between sources; the first source's are kept.");

        var s_Result = s_Merger.Result(CreateContainer());
        p_Log.WriteLine(string.Join("\n", s_Result.Databases.Values.Select(p_D => $"render path {p_D.RenderPath}: {p_D.ShaderInfos.Count} shaders, {p_D.Solutions.Count} solutions.")));
        PixelRegeneration.Run(s_Result);
        return Write(s_Result);
    }

    public void Compare(IReadableObject p_Built, IReadableObject p_Reference, IReadOnlyDictionary<uint, string> p_Names, TextWriter p_Writer)
    {
        var s_Built = Read(p_Built);
        var s_Reference = Read(p_Reference);
        string Name(uint p_Key) => p_Names.TryGetValue(p_Key, out var s_N) ? s_N : $"0x{p_Key:X8}";

        foreach (var s_Ref in s_Reference.Databases.Values)
        {
            if (!s_Built.Databases.TryGetValue(s_Ref.RenderPath, out var s_Own))
            {
                p_Writer.WriteLine($"render path {s_Ref.RenderPath}: missing.");
                continue;
            }

            var s_OwnShaders = Fingerprints(s_Own);
            var s_RefShaders = Fingerprints(s_Ref);
            var s_Missing = s_RefShaders.Keys.Where(p_K => !s_OwnShaders.ContainsKey(p_K)).ToList();
            var s_Extra = s_OwnShaders.Keys.Where(p_K => !s_RefShaders.ContainsKey(p_K)).ToList();

            int s_Same = 0, s_MissingSolutions = 0, s_ExtraSolutions = 0, s_Different = 0, s_InfoDifferent = 0;
            foreach (var (s_Key, (s_RefInfo, s_RefSolutions)) in s_RefShaders)
            {
                if (!s_OwnShaders.TryGetValue(s_Key, out var s_Mine))
                    continue;

                if (s_Mine.Info != s_RefInfo)
                    s_InfoDifferent++;

                foreach (var (s_State, s_Print) in s_RefSolutions)
                {
                    if (!s_Mine.Solutions.TryGetValue(s_State, out var s_MinePrint))
                        s_MissingSolutions++;
                    else if (s_MinePrint != s_Print)
                        s_Different++;
                    else
                        s_Same++;
                }

                s_ExtraSolutions += s_Mine.Solutions.Keys.Count(p_S => !s_RefSolutions.ContainsKey(p_S));
            }

            p_Writer.WriteLine($"render path {s_Ref.RenderPath}: {s_RefShaders.Count} shaders in the reference, {s_OwnShaders.Count} built, {s_Missing.Count} missing, {s_Extra.Count} extra; " +
                $"of the shared ones {s_InfoDifferent} with other info; solutions: {s_Same} identical, {s_Different} different, {s_MissingSolutions} missing, {s_ExtraSolutions} extra.");
            foreach (var s_Name in s_Missing.Select(Name).OrderBy(p_N => p_N))
                p_Writer.WriteLine($"  MISSING {s_Name}");
            foreach (var s_Name in s_Extra.Select(Name).OrderBy(p_N => p_N))
                p_Writer.WriteLine($"  EXTRA {s_Name}");
        }
    }

    /// <summary>Per shader a hash of its entry and, per solution state hash, a hash of the solution with everything it uses.</summary>
    private Dictionary<uint, (string Info, Dictionary<ulong, string> Solutions)> Fingerprints(ShaderDatabase p_Database)
    {
        var s_Result = new Dictionary<uint, (string, Dictionary<ulong, string>)>();
        foreach (var s_Shader in p_Database.ShaderInfos)
        {
            var s_Info = new MemoryStream();
            using (var s_Writer = new RimeWriter(s_Info))
                s_Shader.SerializeInfo(s_Writer);

            var s_Solutions = new Dictionary<ulong, string>();
            foreach (var s_Index in s_Shader.SolutionIndices)
                s_Solutions[p_Database.Solutions[s_Index].StateHash] = Fingerprint(p_Database, p_Database.Solutions[s_Index]);
            s_Result[s_Shader.Key] = (Convert.ToHexString(s_Info.ToArray()), s_Solutions);
        }

        return s_Result;
    }

    /// <summary>
    /// A hash of a solution with its indices replaced by what they point at: the solution with its
    /// indices cleared, each record it uses (permutations with their own indices replaced the same
    /// way), its state and its geometry declaration.
    /// </summary>
    private string Fingerprint(ShaderDatabase p_Database, ShaderSolution p_Solution)
    {
        using var s_Hash = IncrementalHash.CreateHash(HashAlgorithmName.SHA1);
        void Add(IFbSerializable? p_Record)
        {
            s_Hash.AppendData(p_Record == null ? [1] : [0]);
            if (p_Record != null && p_Record.Serialize(out var s_Data))
                s_Hash.AppendData(s_Data);
        }

        void AddPermutation(ShaderPermutation? p_Permutation)
        {
            if (p_Permutation == null)
            {
                Add(null);
                return;
            }

            var s_Copy = ShaderDatabase.Clone(p_Permutation);
            s_Copy.ConstantIndex = s_Copy.ConstantFunctionIndex = s_Copy.TextureFunctionIndex = 0;
            Add(s_Copy);
            Add(p_Permutation.Constant);
            Add(p_Permutation.ConstantFunction);
            Add(p_Permutation.TextureFunction);
        }

        var s_Solution = ShaderDatabase.Clone(p_Solution);
        ClearIndices(s_Solution);
        Add(s_Solution);
        AddPermutation(p_Solution.VertexPermutation);
        AddPermutation(p_Solution.PixelPermutation);
        Add(p_Solution.GeometryPermutation);
        foreach (var s_Permutation in StagePermutations(p_Solution))
            AddPermutation(s_Permutation);
        Add(p_Solution.VertexConstants);
        Add(p_Solution.PixelConstants);
        Add(p_Solution.State);
        foreach (var s_Declaration in p_Database.Declarations.Where(p_D => p_D.Hash == p_Solution.State.GeometryDeclarationHash))
            Add(s_Declaration);

        return Convert.ToHexString(s_Hash.GetHashAndReset());
    }

    /// <summary>Sets a solution's indices to zero, so only what they point at tells solutions apart.</summary>
    protected virtual void ClearIndices(ShaderSolution p_Solution)
    {
        p_Solution.VertexPermutationIndex = p_Solution.PixelPermutationIndex = p_Solution.GeometryPermutationIndex = 0;
        p_Solution.VertexConstantsIndex = p_Solution.PixelConstantsIndex = 0;
    }

    /// <summary>The permutations of the stages a later engine adds, in solution order.</summary>
    protected virtual IEnumerable<ShaderPermutation?> StagePermutations(ShaderSolution p_Solution) => [];
}

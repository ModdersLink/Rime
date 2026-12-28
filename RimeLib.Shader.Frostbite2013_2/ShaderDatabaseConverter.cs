using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.ExceptionServices;
using System.Threading.Tasks;
using fb;
using RimeLib.Frostbite;
using RimeLib.Shader.Frostbite2_0;
using RimeLib.Shader.Frostbite2013_2.Frostbite;
using BaseContainer = RimeLib.Shader.Frostbite2_0.Frostbite.ShaderDatabaseContainer;
using BaseDatabase = RimeLib.Shader.Frostbite2_0.Frostbite.ShaderDatabase;
using BaseMerger = RimeLib.Shader.Frostbite2_0.Frostbite.ShaderDatabaseMerger;
using BaseInfo = RimeLib.Shader.Frostbite2_0.Frostbite.SurfaceShaderInfo;
using BaseSolution = RimeLib.Shader.Frostbite2_0.Frostbite.Solutions.ShaderSolution;
using BaseState = RimeLib.Shader.Frostbite2_0.Frostbite.Solutions.ShaderSolutionState;
using InputElement = SharpDX.Direct3D11.InputElement;
using GeometryDeclarationDesc = RimeLib.Mesh.Frostbite2_0.Frostbite.GeometryDeclarationDesc;
using ShaderGeometryDeclaration = RimeLib.Shader.Frostbite2_0.Frostbite.ShaderGeometryDeclaration;
using BaseVertex = RimeLib.Shader.Frostbite2_0.Frostbite.Shaders.VertexShaderPermutation;
using PixelPermutation = RimeLib.Shader.Frostbite2_0.Frostbite.Shaders.PixelShaderPermutation;
using Permutation = RimeLib.Shader.Frostbite2_0.Frostbite.Shaders.ShaderPermutation;
using Declaration = RimeLib.Shader.Frostbite2_0.Frostbite.ShaderGeometryDeclaration;
using ShaderConstant = RimeLib.Shader.Frostbite2_0.Frostbite.ShaderConstant;
using ConstantFunctions = RimeLib.Shader.Frostbite2_0.Frostbite.Functions.ShaderConstantFunctionData;
using TextureFunctions = RimeLib.Shader.Frostbite2_0.Frostbite.Functions.ShaderTextureFunctionData;
using SourceMode = fb.Render.ShaderRenderMode;
using SourceInstancing = fb.Render.ShaderInstancingMethod;
using SourceSpace = fb.Render.ShaderGeometrySpace;

namespace RimeLib.Shader.Frostbite2013_2;

/// <summary>
/// Version 194 shaders as Frostbite 2's (version 182). The bytecode is the same shader model in
/// both, so permutations keep it with their constants; the stages Frostbite 2 lacks (hull and
/// domain) are left out with the solutions using them. Frostbite 2 finds a solution by the hash of
/// the state it draws in, which this engine packs differently, so each solution takes the state of
/// its template's solution in the same role, named after the converted shader.
/// </summary>
public class ShaderDatabaseConverter : IShaderDatabaseConverter
{
    /// <summary>Constant functions whose value moved in the enumeration; those up to 38 are the same in both.</summary>
    private static readonly Dictionary<uint, uint> s_Functions = new()
    {
        [40] = 39, [41] = 40, [42] = 41, [43] = 42, [45] = 43, [49] = 45, [50] = 46, [51] = 47, [52] = 48, [55] = 51,
    };

    private const uint c_LastSharedFunction = 38;

    /// <summary>The terrain parameters a mesh finds the ground's height by.</summary>
    private const string c_TerrainHeights = "heightfieldIndirection", c_TerrainHeight = "heightmapWorldSizeY";

    /// <summary>External values Frostbite 2 names otherwise.</summary>
    private static readonly Dictionary<string, string> s_ExternalValues = new(StringComparer.Ordinal)
    {
        ["worldToEnlightenUvTransform"] = "enlightenUvTransform",
        ["worldToEnlightenUvTranslation"] = "enlightenUvTranslation",
    };

    /// <summary>What Frostbite 2 scales and moves a terrain's world position by, before the transform into its radiosity's UV.</summary>
    private const string c_EnlightenTransform = "enlightenUvTransform", c_EnlightenScale = "enlightenScaleAndOffsetXZ";

    /// <summary>The terrain's radiosity textures.</summary>
    private static readonly string[] s_Irradiance = ["irradianceChroma", "irradianceLuma"];

    public EngineType[] GetSupportedEngines() => [EngineType.Frostbite2013_2];

    public byte[] Convert(IReadableObject p_Source, IReadOnlyDictionary<uint, ConvertedShader> p_Shaders, IReadableObject p_Template, EngineType p_Target,
        Func<string, string> p_MoveName, TextWriter p_Log)
    {
        if (p_Target != EngineType.Frostbite2_0)
            throw new NotSupportedException($"shaders are converted to Frostbite 2 only, not {p_Target}");

        var s_Source = new ShaderDatabaseContainer();
        s_Source.Deserialize(p_Source);
        var s_Template = new BaseContainer();
        s_Template.Deserialize(p_Template);

        var s_Result = new BaseContainer();
        foreach (var (s_Path, s_From) in s_Source.Databases)
        {
            if (!s_Template.Databases.TryGetValue(s_Path, out var s_Templates))
            {
                p_Log.WriteLine($"render path {s_Path}: the template has none; left out.");
                continue;
            }

            var (s_Into, _) = WriteEach(s_Path, s_From.ShaderInfos.Where(p_I => p_Shaders.ContainsKey(p_I.Key)), p_Log, (s_Info, s_Part, s_Log) =>
            {
                var s_Shader = p_Shaders[s_Info.Key];
                var s_Writer = new Writer((ShaderDatabase)s_From, s_Part, p_MoveName, s_Log);
                if (s_Templates.ShaderInfos.FirstOrDefault(p_I => p_I.Key == s_Shader.TemplateKey) is { } s_TemplateInfo)
                    s_Writer.Add(s_Info, s_TemplateInfo, s_Shader.Name);
                else
                    s_Log.WriteLine($"  {s_Shader.Name} ({s_Path}): the template database has no shader 0x{s_Shader.TemplateKey:X8}; left out.");
                return s_Writer.Translated;
            });

            s_Into.ShaderInfos = s_Into.ShaderInfos.OrderBy(p_I => p_I.Key).ToList();
            s_Into.Resolve();
            s_Result.Databases.Add(s_Path, s_Into);
            p_Log.WriteLine($"render path {s_Path}: {s_Into.ShaderInfos.Count} shader(s), {s_Into.Solutions.Count} solution(s) converted.");
        }

        PixelRegeneration.Run(s_Result);
        return s_Result.Serialize(out var s_Data) ? s_Data : [];
    }

    /// <summary>
    /// The database of a render path that the items are written to, each into a part of its own at the same time as the
    /// others, put together in the items' order; and the sum of what <paramref name="p_Write"/> returns.
    /// </summary>
    private static (BaseDatabase Database, int Sum) WriteEach<T>(ShaderRenderPath p_Path, IEnumerable<T> p_Items, TextWriter p_Log, Func<T, BaseDatabase, TextWriter, int> p_Write)
    {
        var s_Items = p_Items.ToList();
        var s_Parts = new (BaseDatabase Database, StringWriter Log, int Count)[s_Items.Count];
        try
        {
            Parallel.For(0, s_Items.Count, i =>
            {
                var (s_Part, s_Log) = (new BaseDatabase { RenderPath = p_Path }, new StringWriter());
                s_Parts[i] = (s_Part, s_Log, p_Write(s_Items[i], s_Part, s_Log));
            });
        }
        catch (AggregateException s_Error)
        {
            ExceptionDispatchInfo.Throw(s_Error.InnerExceptions[0]);
        }

        var s_Database = new BaseDatabase { RenderPath = p_Path };
        foreach (var (s_Part, s_Log, _) in s_Parts)
        {
            s_Database.Append(s_Part);
            p_Log.Write(s_Log);
        }

        return (s_Database, s_Parts.Sum(p_P => p_P.Count));
    }

    private static T ReadOnly<T>(IReadableObject p_Database, IReadOnlySet<uint> p_Keys) where T : BaseContainer, new()
    {
        var s_Container = new T();
        s_Container.Deserialize(p_Database);
        foreach (var s_Database in s_Container.Databases.Values)
            s_Database.KeepOnly(p_Keys);
        return s_Container;
    }

    public byte[] ConvertTranslated(SharedDatabases p_Databases, IReadableObject p_Source, IReadOnlyList<TranslatedShader> p_Shaders, IReadableObject p_Template,
        EngineType p_Target, Func<string, string> p_MoveName, TextWriter p_Log, IEnumerable<IReadableObject>? p_MoreTemplates = null, Func<uint, bool>? p_Used = null)
    {
        if (p_Target != EngineType.Frostbite2_0)
            throw new NotSupportedException($"shaders are converted to Frostbite 2 only, not {p_Target}");

        // A mesh draws with the solution for its declaration, which another of the target's databases may hold.
        var s_Read = (p_MoreTemplates ?? []).Prepend(p_Template).Select(p_D => (Func<BaseContainer>)(() => p_Databases.Get(p_D, ReadOnly<BaseContainer>)))
            .Prepend(() => p_Databases.Get(p_Source, ReadOnly<ShaderDatabaseContainer>))
            .AsParallel().AsOrdered().WithDegreeOfParallelism(4).Select(p_R => p_R()).ToList();
        var (s_Source, s_Template, s_More) = (s_Read[0], s_Read[1], s_Read[2..]);

        // The writer gives each solution records of its own, and most of them are alike: written out they are ten times
        // the database.
        var s_Merger = new BaseMerger(p_Shaders.Select(p_S => RimeLib.Frostbite.Utils.HashQuickLowerCase(p_S.Name)), true);
        foreach (var (s_Path, s_Templates) in s_Template.Databases)
        {
            // Every render path of the template gets the shader: its own pixel shaders where none was translated.
            var s_From = s_Source.Databases.GetValueOrDefault(s_Path) as ShaderDatabase;
            // One name may be translated onto several stand-ins, whose solutions go into one entry.
            var (s_Into, s_Count) = WriteEach(s_Path, p_Shaders.GroupBy(p_S => p_S.Name), p_Log, (s_Named, s_Part, s_Log) =>
            {
                var s_Writer = new Writer(s_From, s_Part, p_MoveName, s_Log, s_Templates);
                foreach (var s_Shader in s_Named)
                {
                    var s_TemplateInfo = s_Templates.ShaderInfos.FirstOrDefault(p_I => p_I.Key == s_Shader.TemplateKey);
                    if (s_TemplateInfo == null)
                    {
                        s_Log.WriteLine($"  {s_Shader.Name} ({s_Path}): the template database has no shader 0x{s_Shader.TemplateKey:X8}; left out.");
                        continue;
                    }

                    var s_Info = s_From?.ShaderInfos.FirstOrDefault(p_I => p_I.Key == s_Shader.SourceKey);
                    var s_Translated = s_Path.ToString() == s_Shader.RenderPath && s_Info != null && s_Shader.SourceSolution < s_Info.Solutions.Length
                        ? (ShaderSolution)s_Info.Solutions[s_Shader.SourceSolution] : null;
                    var s_Pixels = s_Translated == null ? new Dictionary<int, TranslatedPixelShader>() : s_Shader.Pixels;
                    Func<uint, bool>? s_Draws = s_Shader.Draws is { } s_Drawn ? s_Drawn.Contains : null;
                    s_Writer.AddTranslated(s_Info, s_Translated, s_TemplateInfo, s_Shader.Name, s_Pixels, p_Used: s_Draws);

                    // The translations by the template pixel shader they replace, for the same pixel shader in another
                    // database's solutions.
                    var s_ByPixel = new Dictionary<string, TranslatedPixelShader>();
                    foreach (var (i, s_Translation) in s_Pixels)
                    {
                        if (i < s_TemplateInfo.Solutions.Length && s_TemplateInfo.Solutions[i].PixelPermutation?.ShaderBytecode is { } s_Own)
                            s_ByPixel.TryAdd(System.Convert.ToBase64String(System.Security.Cryptography.SHA1.HashData(s_Own)), s_Translation);
                    }

                    foreach (var (s_Own, s_Translation) in s_Shader.Lightmapped ?? [])
                        s_ByPixel.TryAdd(System.Convert.ToBase64String(System.Security.Cryptography.SHA1.HashData(s_Own)), s_Translation);

                    foreach (var s_Other in s_More)
                    {
                        if (s_Other.Databases.GetValueOrDefault(s_Path) is not { } s_OtherDatabase ||
                            s_OtherDatabase.ShaderInfos.FirstOrDefault(p_I => p_I.Key == s_Shader.TemplateKey) is not { } s_OtherInfo)
                            continue;

                        var s_OtherPixels = new Dictionary<int, TranslatedPixelShader>();
                        for (var j = 0; j < s_OtherInfo.Solutions.Length; j++)
                        {
                            if (s_OtherInfo.Solutions[j].PixelPermutation?.ShaderBytecode is { } s_Own &&
                                s_ByPixel.TryGetValue(System.Convert.ToBase64String(System.Security.Cryptography.SHA1.HashData(s_Own)), out var s_Translation))
                                s_OtherPixels[j] = s_Translation;
                        }

                        s_Writer.AddTranslated(s_Info, s_Translated, s_OtherInfo, s_Shader.Name, s_OtherPixels, s_OtherDatabase, true, s_Draws ?? p_Used, s_Shader.Lightmapped != null);
                    }

                    if (s_Translated != null && s_Writer.AddGlow(s_Info!, s_Shader.Name) is > 0 and var s_Glowing)
                        s_Log.WriteLine($"  {s_Shader.Name}: {s_Glowing} solution(s) of its own to glow with.");
                }

                return s_Writer.Translated;
            });

            s_Into.ShaderInfos = s_Into.ShaderInfos.OrderBy(p_I => p_I.Key).ToList();
            s_Merger.Add(new BaseContainer { Databases = { [s_Path] = s_Into } });
            p_Log.WriteLine($"render path {s_Path}: {s_Into.ShaderInfos.Count} translated shader(s), {s_Into.Solutions.Count} solution(s), " +
                $"{s_Count} with a translated pixel shader.");
        }

        var s_Result = s_Merger.Result(new BaseContainer());
        PixelRegeneration.Run(s_Result);
        return s_Result.Serialize(out var s_Data) ? s_Data : [];
    }

    public bool WritesGBuffer(ShaderSolutionPixel p_Pixel) => PixelShaderTranslation.WritesGBuffer(p_Pixel);

    public TranslatedPixelShader? Translate(ShaderSolutionPixel p_Source, ShaderSolutionPixel p_Target, out string? p_Failure) =>
        KeptTranslations.Translate(p_Source, p_Target, out p_Failure);

    public CarriedShaders ConvertWhole(IReadableObject p_Source, IReadOnlyList<CarriedShader> p_Shaders, SceneReflection? p_Reflection, EngineType p_Target,
        Func<string, string> p_MoveName, TextWriter p_Log)
    {
        if (p_Target != EngineType.Frostbite2_0)
            throw new NotSupportedException($"shaders are converted to Frostbite 2 only, not {p_Target}");

        var s_Source = new ShaderDatabaseContainer();
        s_Source.Deserialize(p_Source);

        var s_Result = new BaseContainer();
        var s_States = new Dictionary<string, HashSet<CarriedState>>();
        foreach (var (s_Path, s_From) in s_Source.Databases)
        {
            var s_Into = new BaseDatabase { RenderPath = s_Path };
            var s_Writer = new Writer((ShaderDatabase)s_From, s_Into, p_MoveName, p_Log);
            foreach (var s_Shader in p_Shaders)
            {
                if (s_From.ShaderInfos.FirstOrDefault(p_I => p_I.Key == s_Shader.SourceKey) is not { } s_Info)
                    continue;

                var s_Drawn = (s_Shader.Scattered ? s_Writer.AddScattered(s_Info, s_Shader.Name) : s_Writer.AddWhole(s_Info, s_Shader.Name, p_Reflection)).ToHashSet();
                // A shader draws in every render path or in none.
                if (s_States.TryGetValue(s_Shader.Name, out var s_Other))
                    s_Other.IntersectWith(s_Drawn);
                else
                    s_States[s_Shader.Name] = s_Drawn;
            }

            s_Into.ShaderInfos = s_Into.ShaderInfos.OrderBy(p_I => p_I.Key).ToList();
            s_Into.Resolve();
            s_Result.Databases.Add(s_Path, s_Into);
        }

        PixelRegeneration.Run(s_Result);
        return new CarriedShaders(s_Result.Serialize(out var s_Data) ? s_Data : [],
            s_States.Where(p_S => p_S.Value.Count > 0).ToDictionary(p_S => p_S.Key, p_S => (IReadOnlySet<CarriedState>)p_S.Value),
            s_Result.Databases.Values.SelectMany(p_D => p_D.Declarations).GroupBy(p_D => p_D.Hash)
                .ToDictionary(p_G => p_G.Key, p_G => p_G.First().Desc.Serialize(out byte[]? s_Bytes) ? s_Bytes : []));
    }

    /// <summary>Writes converted shaders of one source render path into a Frostbite 2 database.</summary>
    private sealed class Writer
    {
        private readonly ShaderDatabase? m_From;
        private readonly BaseDatabase m_Into;
        private readonly Func<string, string> m_MoveName;
        private readonly TextWriter m_Log;
        private readonly BaseDatabase? m_Template;
        private readonly HashSet<uint> m_Declarations = new();

        /// <summary>The solutions written with a translated pixel shader.</summary>
        public int Translated { get; private set; }

        public Writer(ShaderDatabase? p_From, BaseDatabase p_Into, Func<string, string> p_MoveName, TextWriter p_Log, BaseDatabase? p_Template = null)
        {
            m_From = p_From;
            m_Into = p_Into;
            m_MoveName = p_MoveName;
            m_Log = p_Log;
            m_Template = p_Template;
        }

        /// <summary>
        /// The template shader under the translated shader's name, solution for solution: the template's state,
        /// vertex shader and constants, and, where a translation was made for a solution, its pixel shader bound
        /// by the source solution's constants and the template's engine functions; the template's own elsewhere.
        /// </summary>
        public void AddTranslated(BaseInfo? p_Info, ShaderSolution? p_Source, BaseInfo p_Template, string p_Name, IReadOnlyDictionary<int, TranslatedPixelShader> p_Pixels,
            BaseDatabase? p_TemplateDatabase = null, bool p_OnlyNewLayouts = false, Func<uint, bool>? p_Used = null, bool p_Lightmapped = false)
        {
            var s_TemplateDatabase = p_TemplateDatabase ?? m_Template!;
            var s_Key = RimeLib.Frostbite.Utils.HashQuickLowerCase(p_Name);
            var s_Solutions = new List<ushort>();
            // A shader translated onto another stand-in before has an entry already: its solutions are kept, these
            // are added for the states it has none for.
            var s_Existing = m_Into.ShaderInfos.FirstOrDefault(p_I => p_I.Key == s_Key);
            // A solution's state includes the bool permutation the entry's bool parameters compute: another stand-in's
            // solutions only draw under this entry if it declares the same ones.
            if (s_Existing != null && (s_Existing.BoolParameterCount != p_Template.BoolParameterCount ||
                                       !s_Existing.BoolParameterIds.SequenceEqual(p_Template.BoolParameterIds)))
            {
                m_Log.WriteLine($"  WARNING {p_Name}: translated onto stand-ins with other bool parameters; the later one's solutions are left out.");
                return;
            }

            var s_States = s_Existing == null ? new HashSet<ulong>()
                : s_Existing.SolutionIndices.Select(p_I => m_Into.Solutions[p_I].StateHash).ToHashSet();
            // The layouts with skinning methods the entry draws already: another database's solutions add only others,
            // and for a level with lightmaps the lightmapped ones of these, which not every database has.
            var s_Layouts = s_Existing == null ? new HashSet<(uint, int)>()
                : s_Existing.SolutionIndices.Select(p_I => m_Into.Solutions[p_I].State)
                    .Select(p_S => (p_S.GeometryDeclarationHash, (int)p_S.SkinningMethod)).ToHashSet();
            // A lightmapped solution is not translated (the translation does not sample the lightmap): it draws with the
            // translated solution of its state without object lighting, whose shaders take no lightmap, so the surface
            // keeps its material rather than taking the stand-in's pixel shader with parameters it does not know.
            ulong Unlit(BaseSolution p_Solution)
            {
                var s_Unlit = BaseDatabase.Clone(p_Solution.State);
                s_Unlit.ObjectLighting = fb.ShaderObjectLighting.ShaderObjectLighting_None;
                return s_Unlit.Hash;
            }

            var s_TranslatedUnlit = new Dictionary<ulong, int>();
            for (var i = 0; i < p_Template.Solutions.Length; i++)
            {
                if (p_Source?.PixelPermutation != null && p_Pixels.ContainsKey(i) && p_Template.Solutions[i].PixelPermutation != null &&
                    p_Template.Solutions[i].State.ObjectLighting == fb.ShaderObjectLighting.ShaderObjectLighting_None)
                    s_TranslatedUnlit.TryAdd(Unlit(p_Template.Solutions[i]), i);
            }

            for (var i = 0; i < p_Template.Solutions.Length; i++)
            {
                var s_Own = p_Template.Solutions[i];
                // The solution whose shaders draw this state: its own, or for an untranslated lightmapped one the
                // translated one without object lighting.
                var s_Drawn = !p_Pixels.ContainsKey(i) && s_Own.State.ObjectLighting == fb.ShaderObjectLighting.ShaderObjectLighting_LightMap &&
                              s_TranslatedUnlit.TryGetValue(Unlit(s_Own), out var s_UnlitIndex)
                    ? s_UnlitIndex
                    : i;
                var s_Template = p_Template.Solutions[s_Drawn];
                // What the stand-in glows with is its own; the shader's comes from its own solutions (AddGlow).
                if (p_Source != null && s_Own.State.Mode == ShaderRenderMode.ShaderRenderMode_DeferredShadingEmissive)
                    continue;

                if (s_Template.GeometryPermutation != null)
                {
                    m_Log.WriteLine($"  {p_Name}: the template's solution {i} has a geometry shader; left out.");
                    continue;
                }

                var s_State = BaseDatabase.Clone(s_Own.State);
                s_State.SurfaceShaderNameHash = s_Key;
                if (s_States.Contains(s_State.Hash) ||
                    p_OnlyNewLayouts && s_Layouts.Contains((s_State.GeometryDeclarationHash, (int)s_State.SkinningMethod)) &&
                    !(p_Lightmapped && s_State.ObjectLighting == fb.ShaderObjectLighting.ShaderObjectLighting_LightMap && p_Pixels.ContainsKey(s_Drawn)) ||
                    p_Used != null && !p_Used(s_State.GeometryDeclarationHash))
                    continue;

                if (m_Declarations.Add(s_State.GeometryDeclarationHash))
                    m_Into.Declarations.AddRange(s_TemplateDatabase.Declarations.Where(p_D => p_D.Hash == s_State.GeometryDeclarationHash).Select(BaseDatabase.Clone));

                long s_Pixel, s_PixelConstants;
                byte[]? s_Passing = null;
                if (p_Source?.PixelPermutation != null && p_Pixels.TryGetValue(s_Drawn, out var s_Translation) && s_Template.PixelPermutation != null &&
                    Passing(s_Template, s_Translation, p_Name, out s_Passing) &&
                    TranslatedPixel(p_Source.PixelPermutation, s_Template, s_Translation, p_Name) is { } s_Translated)
                {
                    s_Pixel = s_Translated;
                    s_PixelConstants = Constant(p_Source.PixelConstants);
                    if (s_PixelConstants >= 0)
                        WithoutTerrain(m_Into.Constants[(int)s_PixelConstants]);
                    ++Translated;
                }
                else
                {
                    s_Passing = null;
                    s_Pixel = s_Template.PixelPermutation == null ? -1 : TemplatePermutation(s_Template.PixelPermutation, new PixelPermutation(), m_Into.PixelPermutations);
                    s_PixelConstants = TemplateConstant(s_Template.PixelConstants);
                }

                var s_Vertex = s_Template.VertexPermutation == null ? -1
                    : TemplatePermutation(s_Template.VertexPermutation, new BaseVertex
                    {
                        InputSignatureBytecode = s_Template.VertexPermutation.InputSignatureBytecode,
                        Elements = s_Template.VertexPermutation.Elements,
                    }, m_Into.VertexPermutations);
                if (s_Passing != null)
                {
                    var s_Passed = m_Into.VertexPermutations[(int)s_Vertex];
                    s_Passed.ShaderBytecode = s_Passing;
                    s_Passed.Guid = new RimeLib.Frostbite.Core.GUID(new Guid(System.Security.Cryptography.MD5.HashData(s_Passing)));
                }

                var s_Converted = new BaseSolution
                {
                    StateHash = s_State.Hash,
                    Flags = s_Template.Flags,
                    SurfaceType = s_Template.SurfaceType,
                    BlendMode = s_Template.BlendMode,
                    AlphaRef = s_Template.AlphaRef,
                    VertexPermutationIndex = s_Vertex,
                    PixelPermutationIndex = s_Pixel,
                    VertexConstantsIndex = TemplateConstant(s_Template.VertexConstants),
                    PixelConstantsIndex = s_PixelConstants,
                    State = s_State,
                };

                if (m_Into.Solutions.Count > ushort.MaxValue)
                    throw new TooManySolutionsException();
                if (!s_States.Add(s_Converted.StateHash))
                    continue;

                m_Into.Solutions.Add(s_Converted);
                s_Solutions.Add((ushort)(m_Into.Solutions.Count - 1));
            }

            if (s_Solutions.Count == 0)
                return;

            // The template's streamed textures for its own pixel shaders, the source's for the translated ones.
            var s_Streamable = p_Template.StreamableTextures.Select(BaseDatabase.Clone).ToList();
            var s_StreamableExternal = p_Template.StreamableExternalTextures.Select(BaseDatabase.Clone).ToList();
            if (p_Info != null && p_Source != null)
            {
                s_Streamable.AddRange(StreamableTextures(p_Info, p_Name).Where(p_T => s_Streamable.All(p_S => p_S.Name != p_T.Name)));
                s_StreamableExternal.AddRange(StreamableExternalTextures(p_Info, p_Name).Where(p_T => s_StreamableExternal.All(p_S => p_S.ParameterName != p_T.ParameterName)));
            }

            if (s_Existing != null)
            {
                s_Existing.SolutionIndices = s_Existing.SolutionIndices.Concat(s_Solutions).ToList();
                return;
            }

            m_Into.ShaderInfos.Add(new BaseInfo
            {
                Key = s_Key,
                SurfaceShaderType = p_Template.SurfaceShaderType,
                Flags = p_Source != null ? (byte)(p_Template.Flags & ~c_Glows) : p_Template.Flags,
                BoolParameterCount = p_Template.BoolParameterCount,
                BoolParameterDefaultMask = p_Template.BoolParameterDefaultMask,
                BoolParameterRequiredMask = p_Template.BoolParameterRequiredMask,
                BoolParameterIds = (uint[])p_Template.BoolParameterIds.Clone(),
                StreamableTextures = s_Streamable.ToArray(),
                StreamableExternalTextures = s_StreamableExternal.ToArray(),
                SolutionIndices = s_Solutions,
            });
        }

        /// <summary>The flag of a shader with solutions for the emissive pass, in both engines.</summary>
        private const byte c_Glows = 4;

        /// <summary>
        /// The solutions a translated shader glows with, as they are: both engines draw what a surface gives off in a
        /// pass of its own, over the g-buffer's light, so a lamp of which only the g-buffer is translated is dark. One
        /// for each layout the translated shader draws, its vertex shader reading the values where they lie there.
        /// </summary>
        public int AddGlow(BaseInfo p_Info, string p_Name, SceneReflection? p_Reflection = null)
        {
            var s_Key = RimeLib.Frostbite.Utils.HashQuickLowerCase(p_Name);
            if (m_Into.ShaderInfos.FirstOrDefault(p_I => p_I.Key == s_Key) is not { } s_Entry)
                return 0;

            var s_Glowing = new List<(ShaderSolution Solution, BaseState State)>();
            foreach (var s_Solution in p_Info.Solutions.Cast<ShaderSolution>())
            {
                if (s_Solution.VertexPermutation != null && s_Solution.PixelPermutation != null && s_Solution.GeometryPermutation == null && s_Solution.HullPermutation == null &&
                    ((ShaderSolutionState)s_Solution.State).Instancing != SourceInstancing.ShaderInstancingMethod_WorldTransform4x3FloatInstanceData4x2Half &&
                    State((ShaderSolutionState)s_Solution.State, s_Key, s_Solution.SurfaceType, 0) is { Mode: ShaderRenderMode.ShaderRenderMode_DeferredShadingEmissive } s_State)
                    s_Glowing.Add((s_Solution, s_State));
            }

            if (s_Glowing.Count == 0)
                return 0;

            var s_States = s_Entry.SolutionIndices.Select(p_I => m_Into.Solutions[p_I].StateHash).ToHashSet();
            var s_Added = new List<ushort>();
            foreach (var s_Drawn in s_Entry.SolutionIndices.Select(p_I => m_Into.Solutions[p_I].State)
                         .Where(p_S => p_S.Mode == ShaderRenderMode.ShaderRenderMode_DeferredShadingGBufferLayout0).ToList())
            {
                var s_State = BaseDatabase.Clone(s_Drawn);
                s_State.Mode = ShaderRenderMode.ShaderRenderMode_DeferredShadingEmissive;
                s_State.ObjectLighting = ShaderObjectLighting.ShaderObjectLighting_None;
                if (s_States.Contains(s_State.Hash))
                    continue;

                // Its own solution for the layout, or else one whose vertex shader finds all it reads in it.
                var s_Layout = m_Into.Declarations.FirstOrDefault(p_D => p_D.Hash == s_State.GeometryDeclarationHash)?.Desc;
                static bool Rigid(ShaderSkinningMethod p_Method) => p_Method is ShaderSkinningMethod.ShaderSkinningMethod_None or ShaderSkinningMethod.ShaderSkinningMethod_Null;
                var s_Taken = s_Glowing
                    .Where(p_G => p_G.State.InstancingMethod == s_State.InstancingMethod &&
                                  (p_G.State.SkinningMethod == s_State.SkinningMethod || Rigid(p_G.State.SkinningMethod) && Rigid(s_State.SkinningMethod)))
                    .OrderBy(p_G => p_G.State.GeometryDeclarationHash == s_State.GeometryDeclarationHash ? 0 : 1)
                    .Select(p_G => (p_G.Solution, p_G.State, Elements: Elements(p_G.Solution, s_State.GeometryDeclarationHash, s_Layout)))
                    .FirstOrDefault(p_G => p_G.Elements != null);
                if (s_Taken.Elements == null)
                    continue;

                if (WholeVertex((VertexShaderPermutation)s_Taken.Solution.VertexPermutation!, s_Taken.Solution.VertexPermutation!.ShaderBytecode, s_Taken.State, p_Name) is not { } s_Vertex ||
                    WholePixel(s_Taken.Solution, s_Taken.State, p_Reflection, p_Name) is not var (s_Pixel, s_PixelConstants))
                    continue;

                m_Into.VertexPermutations[(int)s_Vertex].Elements = s_Taken.Elements;
                if (m_Into.Solutions.Count > ushort.MaxValue)
                    throw new TooManySolutionsException();
                m_Into.Solutions.Add(new BaseSolution
                {
                    StateHash = s_State.Hash,
                    Flags = (byte)(s_Taken.Solution.Flags & 3),
                    SurfaceType = s_Taken.Solution.SurfaceType,
                    BlendMode = s_Taken.Solution.BlendMode,
                    AlphaRef = 0,
                    VertexPermutationIndex = s_Vertex,
                    PixelPermutationIndex = s_Pixel,
                    VertexConstantsIndex = Constant(s_Taken.Solution.VertexConstants),
                    PixelConstantsIndex = s_PixelConstants,
                    State = s_State,
                });
                s_States.Add(s_State.Hash);
                s_Added.Add((ushort)(m_Into.Solutions.Count - 1));
            }

            if (s_Added.Count > 0)
            {
                s_Entry.SolutionIndices = s_Entry.SolutionIndices.Concat(s_Added).ToList();
                s_Entry.Flags |= c_Glows;
            }

            return s_Added.Count;
        }

        /// <summary>The elements of a solution's vertex shader as they lie in another layout, null where it lacks one.</summary>
        private InputElement[]? Elements(ShaderSolution p_Solution, uint p_Hash, GeometryDeclarationDesc? p_Layout)
        {
            var s_Vertex = (VertexShaderPermutation)p_Solution.VertexPermutation!;
            if (p_Solution.State!.GeometryDeclarationHash == p_Hash)
                return s_Vertex.Elements;

            return p_Layout != null && m_From!.Declarations.FirstOrDefault(p_D => p_D.Hash == p_Solution.State.GeometryDeclarationHash) is { } s_Own
                ? DecalLayout.Move(s_Vertex.Elements, s_Own.Desc, p_Layout)
                : null;
        }

        /// <summary>
        /// Frostbite 2013.2 hands a mesh standing on the terrain the terrain's textures, for a rock to fade into the
        /// ground over its lowest metre; Frostbite 2 hands them to the terrain's own draws alone. Required, a mesh would
        /// read whatever was bound before it. It takes white ones here instead, and a ground of no height, which it
        /// stands above.
        /// </summary>
        private static void WithoutTerrain(ShaderConstant p_Constant)
        {
            if (p_Constant.ExternalTextures.All(p_T => p_T.Name != c_TerrainHeights))
                return;

            foreach (var s_Texture in p_Constant.ExternalTextures)
                s_Texture.Required = false;
            foreach (var s_Value in p_Constant.ExternalValues.Where(p_V => p_V.Name == c_TerrainHeight))
                s_Value.DefaultValue = new();
        }

        /// <summary>
        /// The template's vertex shader passing what the translation reads of the vertex besides its outputs, null
        /// where it reads nothing more. False where it cannot, and the translation would read what is not there.
        /// </summary>
        private bool Passing(BaseSolution p_Template, TranslatedPixelShader p_Translation, string p_Name, out byte[]? p_Passing)
        {
            p_Passing = null;
            if (p_Translation.Passed.Count == 0)
                return true;

            string? s_Failure = "there is none";
            if (p_Template.VertexPermutation != null)
                p_Passing = VertexShaderOutputs.Pass(p_Template.VertexPermutation.ShaderBytecode, Frostbite2_0.VertexShaderInputs.Read(p_Template), p_Translation.Passed, out s_Failure);
            if (p_Passing == null)
                m_Log.WriteLine($"  {p_Name}: the template's vertex shader does not pass what the translation reads, {s_Failure}; the template's pixel shader is kept.");
            return p_Passing != null;
        }

        /// <summary>
        /// The translated bytecode as a pixel permutation: the source permutation's own constant block (the
        /// translation keeps its parameter layout), the template's engine functions (it speaks the template's
        /// contract), its lightmaps where the translation reads them. Null where the source's block has a function
        /// the target lacks, or the template's has no sampler for its lightmaps.
        /// </summary>
        private long? TranslatedPixel(Permutation p_Source, BaseSolution p_TemplateSolution, TranslatedPixelShader p_Translation, string p_Name)
        {
            var p_Template = p_TemplateSolution.PixelPermutation!;
            var s_Lightmap = new[] { p_Template.Constant, p_TemplateSolution.PixelConstants }.OfType<ShaderConstant>().SelectMany(p_C => p_C.Samplers)
                .Where(p_S => p_Translation.Samplers.ContainsKey((int)p_S.Index)).DistinctBy(p_S => p_S.Index).ToList();
            if (s_Lightmap.Count < p_Translation.Samplers.Count)
            {
                m_Log.WriteLine($"  {p_Name}: the template has no sampler for its lightmaps; the template's pixel shader is kept.");
                return null;
            }

            var s_Pixel = new PixelPermutation();
            if (!Fill(s_Pixel, p_Source, p_Name))
                return null;

            s_Pixel.ShaderBytecode = p_Translation.Bytecode;
            m_Into.ConstantFunctions[s_Pixel.ConstantFunctionIndex] = BaseDatabase.Clone(p_Template.ConstantFunction);
            var s_Textures = BaseDatabase.Clone(p_Template.TextureFunction);
            foreach (var s_Texture in s_Textures.Textures)
                s_Texture.Index = p_Translation.Textures.TryGetValue((int)s_Texture.Index, out var s_Slot) ? (byte)s_Slot : s_Texture.Index;
            m_Into.TextureFunctions[s_Pixel.TextureFunctionIndex] = s_Textures;
            // The engine uploads a pass's constants only where it counts any: the source counts its own values, not the
            // light probe's the template's functions fill, without which a draw keeps the constants of the one before.
            var s_Constant = m_Into.Constants[s_Pixel.ConstantIndex];
            s_Constant.ConstantCount = System.Math.Max(s_Constant.ConstantCount, (ushort)p_Template.ConstantFunction.RegisterCount);
            foreach (var s_Sampler in s_Lightmap)
            {
                var s_Slot = (uint)p_Translation.Samplers[(int)s_Sampler.Index];
                s_Constant.Samplers = s_Constant.Samplers.Where(p_S => p_S.Index != s_Slot)
                    .Append(new RimeLib.Shader.Frostbite2_0.Frostbite.ShaderConstants.SamplerState { Index = s_Slot, Desc = s_Sampler.Desc }).ToArray();
            }

            m_Into.PixelPermutations.Add(s_Pixel);
            return m_Into.PixelPermutations.Count - 1;
        }

        /// <summary>A copy of a template permutation, already the target's, with copies of its blocks.</summary>
        private long TemplatePermutation<T>(Permutation p_Template, T p_Into, List<T> p_List) where T : Permutation
        {
            p_Into.Guid = p_Template.Guid;
            p_Into.ShaderBytecode = p_Template.ShaderBytecode;
            p_Into.InstructionCount = p_Template.InstructionCount;
            p_Into.ConstantIndex = (int)TemplateConstant(p_Template.Constant);
            m_Into.ConstantFunctions.Add(BaseDatabase.Clone(p_Template.ConstantFunction));
            p_Into.ConstantFunctionIndex = m_Into.ConstantFunctions.Count - 1;
            m_Into.TextureFunctions.Add(BaseDatabase.Clone(p_Template.TextureFunction));
            p_Into.TextureFunctionIndex = m_Into.TextureFunctions.Count - 1;
            p_List.Add(p_Into);
            return p_List.Count - 1;
        }

        /// <summary>A copy of a template block, -1 for none.</summary>
        private long TemplateConstant(ShaderConstant? p_Constant)
        {
            if (p_Constant == null)
                return -1;

            m_Into.Constants.Add(BaseDatabase.Clone(p_Constant));
            return m_Into.Constants.Count - 1;
        }

        // Where the source's engine puts the values Frostbite 2 lacks: the level's reflection, and the mips of the
        // reflection cubes (the sky's, then the level's).
        private const uint c_CustomEnvmap = 39, c_EnvmapMipCounts = 44, c_CustomEnvmapScaleAmbient = 46;

        /// <summary>The mips of the sky's reflection cube in Frostbite 2: WorldRenderSettings' SkyEnvmapResolution is 256.</summary>
        private const int c_SkyEnvmapMips = 9;

        /// <summary>The shader with its own solutions, in the states Frostbite 2 draws in; those states.</summary>
        public IReadOnlyList<CarriedState> AddWhole(BaseInfo p_Info, string p_Name, SceneReflection? p_Reflection)
        {
            var s_Key = RimeLib.Frostbite.Utils.HashQuickLowerCase(p_Name);
            var s_Solutions = new List<ushort>();
            var s_Drawn = new List<CarriedState>();
            var s_Plain = p_Info.Solutions.Any(p_S => ((ShaderSolutionState)p_S.State).Instancing == SourceInstancing.ShaderInstancingMethod_WorldTransform4x3Float);
            // What is laid over the screen is drawn once, so it is taken at the best quality it has; what is in the world at the lowest.
            var s_Quality = p_Info.Solutions.Select(p_S => (ShaderSolutionState)p_S.State).Where(OnScreen).Select(p_S => p_S.Quality).DefaultIfEmpty().Max();
            foreach (var s_Solution in p_Info.Solutions.Cast<ShaderSolution>())
            {
                if (s_Solution.VertexPermutation == null || s_Solution.PixelPermutation == null || s_Solution.GeometryPermutation != null ||
                    s_Solution.HullPermutation != null || State((ShaderSolutionState)s_Solution.State, s_Key, s_Solution.SurfaceType, s_Quality) is not { } s_State ||
                    !HasLayout(s_State.GeometryDeclarationHash))
                    continue;

                var s_Bytecode = s_Solution.VertexPermutation.ShaderBytecode;
                if (((ShaderSolutionState)s_Solution.State).Instancing == SourceInstancing.ShaderInstancingMethod_WorldTransform4x3FloatInstanceData4x2Half)
                {
                    // Frostbite 2 draws a particle's mesh by its transform alone, in the shader's own solution for that if it has one.
                    if (s_Plain || WithoutInstanceData(s_State.GeometryDeclarationHash) is not { } s_Declaration ||
                        VertexShaderPort.WithoutInstanceData(s_Bytecode) is not { } s_Without)
                        continue;

                    s_Bytecode = s_Without;
                    s_State.GeometryDeclarationHash = s_Declaration.Hash;
                    if (m_Declarations.Add(s_Declaration.Hash))
                        m_Into.Declarations.Add(s_Declaration);
                }

                if (WholeVertex((VertexShaderPermutation)s_Solution.VertexPermutation, s_Bytecode, s_State, p_Name) is not { } s_Vertex ||
                    WholePixel(s_Solution, s_State, p_Reflection, p_Name) is not var (s_Pixel, s_PixelConstants))
                    return [];

                if (((ShaderSolutionState)s_Solution.State).Instancing == SourceInstancing.ShaderInstancingMethod_WorldTransform4x3FloatInstanceData4x2Half)
                {
                    var s_Permutation = m_Into.VertexPermutations[(int)s_Vertex];
                    s_Permutation.InputSignatureBytecode = VertexShaderPort.SignatureWithoutInstanceData(s_Permutation.InputSignatureBytecode);
                    s_Permutation.Elements = s_Permutation.Elements[..^2];
                }

                if (m_Declarations.Add(s_State.GeometryDeclarationHash))
                    m_Into.Declarations.AddRange(s_State.GeometryDeclarationHash == DecalLayout.Target.Hash
                        ? [new ShaderGeometryDeclaration { Hash = DecalLayout.Target.Hash, Desc = DecalLayout.Target }]
                        : m_From!.Declarations.Where(p_D => p_D.Hash == s_State.GeometryDeclarationHash).Select(BaseDatabase.Clone));

                if (m_Into.Solutions.Count > ushort.MaxValue)
                    throw new TooManySolutionsException();
                m_Into.Solutions.Add(new BaseSolution
                {
                    StateHash = s_State.Hash,
                    // Frostbite 2 has the first two flags, and an alpha reference only for what it tests.
                    Flags = (byte)(s_Solution.Flags & 3),
                    SurfaceType = Surface(s_Solution.SurfaceType, s_State),
                    BlendMode = s_Solution.BlendMode,
                    AlphaRef = 0,
                    VertexPermutationIndex = s_Vertex,
                    PixelPermutationIndex = s_Pixel,
                    VertexConstantsIndex = Constant(s_Solution.VertexConstants),
                    PixelConstantsIndex = s_PixelConstants,
                    State = s_State,
                });
                s_Solutions.Add((ushort)(m_Into.Solutions.Count - 1));
                s_Drawn.Add(new CarriedState(s_State.GeometryDeclarationHash, (int)s_State.SkinningMethod, (int)s_State.InstancingMethod));
            }

            if (s_Solutions.Count == 0)
                return [];

            m_Into.ShaderInfos.Add(new BaseInfo
            {
                Key = s_Key,
                SurfaceShaderType = Surface(p_Info.SurfaceShaderType, m_Into.Solutions[s_Solutions[0]].State),
                Flags = (byte)(p_Info.Flags & 0x17),
                BoolParameterCount = p_Info.BoolParameterCount,
                BoolParameterDefaultMask = p_Info.BoolParameterDefaultMask,
                BoolParameterRequiredMask = p_Info.BoolParameterRequiredMask,
                BoolParameterIds = (uint[])p_Info.BoolParameterIds.Clone(),
                StreamableTextures = StreamableTextures(p_Info, p_Name),
                StreamableExternalTextures = StreamableExternalTextures(p_Info, p_Name),
                SolutionIndices = s_Solutions,
            });
            return s_Drawn;
        }

        // What scatters a mesh on the terrain: the vertex shader's part moving it in the wind, turned to the camera or not.
        private const uint c_Wind = 0xFDF18B8A, c_WindBillboard = 0xA72F22BB;

        /// <summary>The quality scattering is taken at, as its types are (MeshScatteringConverter).</summary>
        private const uint c_ScatteringQuality = 2;

        private const string c_EnlightenEnableName = "enlightenEnable", c_SkyVisibility = "skyVisibilityTexture";

        /// <summary>
        /// The shader with its own solutions for what is scattered on the terrain, in the states Frostbite 2 draws that
        /// in; those states. Both engines hand such a solution the same instances and parameters. This engine has only
        /// solutions with the terrain's radiosity, Frostbite 2 also draws without.
        /// </summary>
        public IReadOnlyList<CarriedState> AddScattered(BaseInfo p_Info, string p_Name)
        {
            var s_Key = RimeLib.Frostbite.Utils.HashQuickLowerCase(p_Name);
            var s_Enlighten = Array.IndexOf(p_Info.BoolParameterIds, RimeLib.Frostbite.Utils.HashQuickLowerCase(c_EnlightenEnableName));
            var s_EnlightenBit = s_Enlighten < 0 ? 0u : 1u << s_Enlighten;
            var s_Solutions = new List<ushort>();
            var s_Drawn = new List<CarriedState>();
            var s_Hashes = new HashSet<ulong>();
            foreach (var s_Solution in p_Info.Solutions.Cast<ShaderSolution>())
            {
                if (s_Solution.VertexPermutation == null || s_Solution.PixelPermutation == null || s_Solution.GeometryPermutation != null ||
                    s_Solution.HullPermutation != null || ScatteredState((ShaderSolutionState)s_Solution.State, s_Key) is not { } s_State)
                    continue;

                if (WholeVertex((VertexShaderPermutation)s_Solution.VertexPermutation, s_Solution.VertexPermutation.ShaderBytecode, s_State, p_Name) is not { } s_Vertex)
                    return [];

                var s_VertexConstants = Constant(s_Solution.VertexConstants);
                var s_Surface = s_State.Mode == ShaderRenderMode.ShaderRenderMode_DeferredShadingGBufferLayout0;
                foreach (var s_Permutation in new[] { s_State.BoolPermutation, (byte)(s_State.BoolPermutation & ~s_EnlightenBit) }.Distinct())
                {
                    if (WholePixel(s_Solution, s_State, null, p_Name) is not var (s_Pixel, s_PixelConstants))
                        return [];

                    if (s_Surface && s_PixelConstants >= 0)
                    {
                        var s_Block = m_Into.Constants[(int)s_PixelConstants];
                        // Frostbite 2 has no sky visibility for the terrain: it is open to the sky, which the white it reads instead says.
                        foreach (var s_Texture in s_Block.ExternalTextures.Where(p_T => p_T.Name == c_SkyVisibility))
                            s_Texture.Required = false;

                        // One that writes no radiosity may name its place in it all the same.
                        var s_Lit = (s_Permutation & s_EnlightenBit) != 0 && s_Block.ExternalValues.Any(p_V => p_V.Name == c_EnlightenTransform) &&
                            TerrainPixelShaderPort.WritesRadiosity(s_Solution.PixelPermutation.ShaderBytecode);
                        if (RadiosityPixel(s_Solution.PixelPermutation.ShaderBytecode, s_Block, s_Lit, p_Name) is not { } s_Bytecode)
                            return [];

                        m_Into.PixelPermutations[(int)s_Pixel].ShaderBytecode = s_Bytecode;
                        m_Into.PixelPermutations[(int)s_Pixel].Guid = new RimeLib.Frostbite.Core.GUID(new Guid(System.Security.Cryptography.MD5.HashData(s_Bytecode)));
                    }

                    foreach (var s_Samples in s_Surface ? c_Multisamples : [(byte)1])
                    {
                        var s_Own = BaseDatabase.Clone(s_State);
                        s_Own.BoolPermutation = s_Permutation;
                        s_Own.OutdoorLightMultisampleCount = s_Samples;
                        if (!s_Hashes.Add(s_Own.Hash))
                            continue;

                        if (m_Into.Solutions.Count > ushort.MaxValue)
                            throw new TooManySolutionsException();
                        m_Into.Solutions.Add(new BaseSolution
                        {
                            StateHash = s_Own.Hash,
                            Flags = (byte)(s_Solution.Flags & 3),
                            SurfaceType = s_Solution.SurfaceType,
                            BlendMode = s_Solution.BlendMode,
                            AlphaRef = 0,
                            VertexPermutationIndex = s_Vertex,
                            PixelPermutationIndex = s_Pixel,
                            VertexConstantsIndex = s_VertexConstants,
                            PixelConstantsIndex = s_PixelConstants,
                            State = s_Own,
                        });
                        s_Solutions.Add((ushort)(m_Into.Solutions.Count - 1));
                    }
                }

                if (m_Declarations.Add(s_State.GeometryDeclarationHash))
                    m_Into.Declarations.AddRange(m_From!.Declarations.Where(p_D => p_D.Hash == s_State.GeometryDeclarationHash).Select(BaseDatabase.Clone));
                s_Drawn.Add(new CarriedState(s_State.GeometryDeclarationHash, (int)s_State.SkinningMethod, (int)s_State.InstancingMethod));
            }

            if (s_Solutions.Count == 0)
                return [];

            m_Into.ShaderInfos.Add(new BaseInfo
            {
                Key = s_Key,
                SurfaceShaderType = p_Info.SurfaceShaderType,
                Flags = (byte)(p_Info.Flags & 0x17 & ~c_Glows),
                BoolParameterCount = p_Info.BoolParameterCount,
                BoolParameterDefaultMask = p_Info.BoolParameterDefaultMask,
                BoolParameterRequiredMask = p_Info.BoolParameterRequiredMask,
                BoolParameterIds = (uint[])p_Info.BoolParameterIds.Clone(),
                StreamableTextures = StreamableTextures(p_Info, p_Name),
                StreamableExternalTextures = StreamableExternalTextures(p_Info, p_Name),
                SolutionIndices = s_Solutions,
            });
            return s_Drawn;
        }

        /// <summary>The samples a pixel of Frostbite 2's g-buffer may have, each a state of its own.</summary>
        private static readonly byte[] c_Multisamples = [1, 2, 4];

        /// <summary>
        /// The state as Frostbite 2 draws scattering in it, into the g-buffer or the shadows, null for any other
        /// (<see cref="CarriedStates.DrawsScattered"/>).
        /// </summary>
        private static BaseState? ScatteredState(ShaderSolutionState p_State, uint p_Key)
        {
            if (p_State.ColorScaleAndTechnique != 0 || p_State.PackedFlags != 0 || p_State.Quality != c_ScatteringQuality ||
                p_State.OutdoorLightMultisampleCount > 1 || p_State.TessellationShaderFragmentNameHash != 0 ||
                p_State.VertexShaderFragmentNameHash is not (c_Wind or c_WindBillboard) ||
                TargetMode(p_State.RenderMode) is not { } s_Mode || TargetInstancing(p_State.Instancing) is not { } s_Instancing ||
                !CarriedStates.DrawsScattered(s_Mode, s_Instancing, (ShaderSkinningMethod)p_State.Skinning))
                return null;

            return new BaseState
            {
                SurfaceShaderNameHash = p_Key,
                VertexShaderFragmentNameHash = p_State.VertexShaderFragmentNameHash,
                GeometryDeclarationHash = p_State.GeometryDeclarationHash,
                Mode = s_Mode,
                InstancingMethod = s_Instancing,
                GeometrySpace = (ShaderGeometrySpace)p_State.Space,
                BoolPermutation = p_State.BoolPermutation,
                OutdoorLightEnable = p_State.OutdoorLightEnable,
                OutdoorLightShadowmapMethod = p_State.OutdoorLightShadowmapMethod,
                OutdoorLightShadowmapQuality = p_State.OutdoorLightShadowmapQuality,
                OutdoorLightTransparencyShadowmapEnable = p_State.OutdoorLightTransparencyShadowmapEnable,
            };
        }

        /// <summary>The source's render mode as Frostbite 2 numbers it, null where Frostbite 2 has no such mode.</summary>
        private static ShaderRenderMode? TargetMode(SourceMode p_Mode) => p_Mode switch
        {
            SourceMode.ShaderRenderMode_Default => ShaderRenderMode.ShaderRenderMode_Default,
            SourceMode.ShaderRenderMode_DynamicEnvmap => ShaderRenderMode.ShaderRenderMode_DynamicEnvmap,
            SourceMode.ShaderRenderMode_ZOnly => ShaderRenderMode.ShaderRenderMode_ZOnly,
            SourceMode.ShaderRenderMode_DeferredShadingGBufferLayout0 => ShaderRenderMode.ShaderRenderMode_DeferredShadingGBufferLayout0,
            SourceMode.ShaderRenderMode_DeferredShadingGBufferLayout1 => ShaderRenderMode.ShaderRenderMode_DeferredShadingGBufferLayout1,
            SourceMode.ShaderRenderMode_DeferredShadingEmissive => ShaderRenderMode.ShaderRenderMode_DeferredShadingEmissive,
            SourceMode.ShaderRenderMode_DeferredShadingUnlit => ShaderRenderMode.ShaderRenderMode_DeferredShadingUnlit,
            SourceMode.ShaderRenderMode_VelocityVector => ShaderRenderMode.ShaderRenderMode_VelocityVector,
            SourceMode.ShaderRenderMode_DistortionVector => ShaderRenderMode.ShaderRenderMode_DistortionVector,
            SourceMode.ShaderRenderMode_AmbientOcclusionVolume => ShaderRenderMode.ShaderRenderMode_AmbientOcclusionVolume,
            SourceMode.ShaderRenderMode_DebugMulti => ShaderRenderMode.ShaderRenderMode_DebugMulti,
            _ => null,
        };

        /// <summary>
        /// The source's instancing method as Frostbite 2 numbers it, null where Frostbite 2 has no such method. A world
        /// transform with two values of an instance after it is drawn by its transform alone (<see cref="AddWhole"/>).
        /// </summary>
        private static ShaderInstancingMethod? TargetInstancing(SourceInstancing p_Method) => p_Method switch
        {
            SourceInstancing.ShaderInstancingMethod_None => ShaderInstancingMethod.ShaderInstancingMethod_None,
            SourceInstancing.ShaderInstancingMethod_ObjectTransform4x3Half => ShaderInstancingMethod.ShaderInstancingMethod_ObjectTransform4x3Half,
            SourceInstancing.ShaderInstancingMethod_ObjectTransform4x3InstanceData4x1Half => ShaderInstancingMethod.ShaderInstancingMethod_ObjectTransform4x3InstanceData4x1Half,
            SourceInstancing.ShaderInstancingMethod_ObjectTransform4x3InstanceData4x2Half => ShaderInstancingMethod.ShaderInstancingMethod_ObjectTransform4x3InstanceData4x2Half,
            SourceInstancing.ShaderInstancingMethod_WorldTransform4x3Float or SourceInstancing.ShaderInstancingMethod_WorldTransform4x3FloatInstanceData4x2Half =>
                ShaderInstancingMethod.ShaderInstancingMethod_WorldTransform4x3Float,
            SourceInstancing.ShaderInstancingMethod_ObjectTranslationScaleHalf => ShaderInstancingMethod.ShaderInstancingMethod_ObjectTranslationScaleHalf,
            SourceInstancing.ShaderInstancingMethod_ObjectTranslationScaleHalfInstanceData4x1Half => ShaderInstancingMethod.ShaderInstancingMethod_ObjectTranslationScaleHalfInstanceData4x1Half,
            SourceInstancing.ShaderInstancingMethod_ObjectTranslationScaleHalfInstanceData4x2Half => ShaderInstancingMethod.ShaderInstancingMethod_ObjectTranslationScaleHalfInstanceData4x2Half,
            SourceInstancing.ShaderInstancingMethod_DxBuffer => ShaderInstancingMethod.ShaderInstancingMethod_DxBuffer,
            _ => null,
        };

        /// <summary>
        /// Whether Frostbite 2's meshes can have a layout of the source: it has no elements for the masks by which
        /// Frostbite 2013.2 breaks what is destroyed piece by piece.
        /// </summary>
        private bool HasLayout(uint p_Hash) =>
            m_From!.Declarations.FirstOrDefault(p_D => p_D.Hash == p_Hash)?.Desc.Elements.All(p_E => Enum.IsDefined(p_E.Usage)) ?? true;

        /// <summary>A declaration without the two values of an instance, or null if it does not end in them.</summary>
        private Declaration? WithoutInstanceData(uint p_Hash)
        {
            if (m_From!.Declarations.FirstOrDefault(p_D => p_D.Hash == p_Hash) is not { } s_Found)
                return null;

            const int c_InstanceUserData0 = 14;
            const byte c_InstanceDataSize = 16;
            var s_Declaration = BaseDatabase.Clone(s_Found);
            var s_Desc = s_Declaration.Desc;
            var s_First = s_Desc.Elements.FindIndex(p_E => (int)p_E.Usage == c_InstanceUserData0);
            if (s_First < 0 || s_First != s_Desc.Elements.Count - 2 || (int)s_Desc.Elements[s_First + 1].Usage != c_InstanceUserData0 + 1)
                return null;

            s_Desc.Streams[s_Desc.Elements[s_First].StreamIndex].Stride -= c_InstanceDataSize;
            s_Desc.Elements.RemoveRange(s_First, 2);
            s_Desc.UnusedElements.Clear();
            s_Declaration.Hash = s_Desc.Hash;
            return s_Declaration;
        }

        /// <summary>
        /// The state as Frostbite 2 draws in it, null where it does not (<see cref="CarriedStates.DrawsWhole"/>), at the
        /// one quality given. A decal is one of a see-through decal shader or in the source's decal layout, which writes
        /// the normal and the colour alike.
        /// </summary>
        private static BaseState? State(ShaderSolutionState p_State, uint p_Key, SurfaceShaderType p_Surface, uint p_Quality)
        {
            var s_Decal = p_Surface == SurfaceShaderType.SurfaceShaderType_TransparentDecal ||
                          p_State.GeometryDeclarationHash == DecalLayout.c_Source && p_State.OutdoorLightMultisampleCount <= 1;
            if (p_State.ColorScaleAndTechnique != 0 || p_State.PackedFlags != 0 || p_State.Quality != p_Quality ||
                p_State.TessellationShaderFragmentNameHash != 0 || p_State.VertexShaderFragmentNameHash != 0 ||
                TargetMode(p_State.RenderMode) is not { } s_Mode || !CarriedStates.DrawsWhole(s_Mode, s_Decal) ||
                TargetInstancing(p_State.Instancing) is not { } s_Instancing)
                return null;

            return new BaseState
            {
                SurfaceShaderNameHash = p_Key,
                GeometryDeclarationHash = p_State.GeometryDeclarationHash == DecalLayout.c_Source ? DecalLayout.Target.Hash : p_State.GeometryDeclarationHash,
                Mode = s_Mode,
                SkinningMethod = (ShaderSkinningMethod)p_State.Skinning,
                InstancingMethod = s_Instancing,
                ObjectLighting = (ShaderObjectLighting)p_State.Lighting,
                GeometrySpace = (ShaderGeometrySpace)p_State.Space,
                BoolPermutation = p_State.BoolPermutation,
                OutdoorLightEnable = p_State.OutdoorLightEnable,
                OutdoorLightShadowmapMethod = p_State.OutdoorLightShadowmapMethod,
                OutdoorLightShadowmapQuality = p_State.OutdoorLightShadowmapQuality,
                OutdoorLightTransparencyShadowmapEnable = p_State.OutdoorLightTransparencyShadowmapEnable,
                OutdoorLightMultisampleCount = p_State.OutdoorLightMultisampleCount,
            };
        }

        /// <summary>The kind of surface a solution draws: Frostbite 2 has no decals but see-through ones.</summary>
        private static SurfaceShaderType Surface(SurfaceShaderType p_Surface, BaseState p_State) =>
            p_State.GeometryDeclarationHash == DecalLayout.Target.Hash ? SurfaceShaderType.SurfaceShaderType_TransparentDecal : p_Surface;

        /// <summary>Whether the state draws in the screen's space rather than in the world's.</summary>
        private static bool OnScreen(ShaderSolutionState p_State) => p_State.Space == SourceSpace.ShaderGeometrySpace_Screen;

        /// <summary>The vertex shader, reading its instances, bones and fade as Frostbite 2 gives them, and a decal's vertices as it lays them out.</summary>
        private long? WholeVertex(VertexShaderPermutation p_Permutation, byte[] p_Bytecode, BaseState p_State, string p_Name)
        {
            var s_Ported = VertexShaderPort.Port(p_Bytecode,
                p_State.InstancingMethod == ShaderInstancingMethod.ShaderInstancingMethod_DxBuffer,
                p_State.SkinningMethod is not (ShaderSkinningMethod.ShaderSkinningMethod_None or ShaderSkinningMethod.ShaderSkinningMethod_Null),
                p_State.ObjectLighting switch
                {
                    ShaderObjectLighting.ShaderObjectLighting_LightProbe => 4,
                    ShaderObjectLighting.ShaderObjectLighting_LightMap => 2,
                    _ => 0,
                }, out var s_Failure);
            if (s_Ported == null)
            {
                m_Log.WriteLine($"  {p_Name}: {s_Failure} ({p_State.InstancingMethod}, {p_State.SkinningMethod}); not carried over.");
                return null;
            }

            if (Vertex(p_Permutation, p_Name) is not { } s_Index)
                return null;

            var s_Vertex = m_Into.VertexPermutations[(int)s_Index];
            if (p_State.GeometryDeclarationHash == DecalLayout.Target.Hash)
            {
                if (m_From!.Declarations.FirstOrDefault(p_D => p_D.Hash == DecalLayout.c_Source) is not { } s_Own ||
                    DecalLayout.Move(p_Permutation.Elements, s_Own.Desc, DecalLayout.Target) is not { } s_Elements)
                {
                    m_Log.WriteLine($"  {p_Name}: it reads a decal's vertices in another way; not carried over.");
                    return null;
                }

                s_Vertex.Elements = s_Elements;
            }

            s_Vertex.ShaderBytecode = s_Ported;
            s_Vertex.Guid = new RimeLib.Frostbite.Core.GUID(new Guid(System.Security.Cryptography.MD5.HashData(s_Ported)));
            return s_Index;
        }

        /// <summary>
        /// The solution's pixel shader as it is, and its constants. The level's reflection, which Frostbite 2's
        /// engine does not give a shader, is bound by name, with its scale and mips as the shader's own values.
        /// </summary>
        private (long Pixel, long Constants)? WholePixel(ShaderSolution p_Solution, BaseState p_State, SceneReflection? p_Reflection, string p_Name)
        {
            var s_From = p_Solution.PixelPermutation!;
            var s_Values = new SortedDictionary<int, Vec4>();
            foreach (var s_Function in s_From.ConstantFunction.Constants)
            {
                if ((uint)s_Function.Function == c_EnvmapMipCounts)
                    s_Values[s_Function.Index] = new Vec4 { x = c_SkyEnvmapMips, y = p_Reflection?.MipCount ?? 0 };
                else if ((uint)s_Function.Function == c_CustomEnvmapScaleAmbient)
                    s_Values[s_Function.Index] = new Vec4 { x = p_Reflection?.Scale ?? 0, y = p_Reflection?.Ambient ?? 0 };
            }

            var s_Reflections = s_From.TextureFunction.Textures.Where(p_T => (uint)p_T.Function == c_CustomEnvmap).ToList();
            if (s_Reflections.Count > 0 && p_Reflection == null)
            {
                m_Log.WriteLine($"  {p_Name}: it reflects the level, which has no reflection; not carried over.");
                return null;
            }

            if (s_Values.Count > 0 && (s_Values.Keys.Last() - s_Values.Keys.First() != s_Values.Count - 1 ||
                                       p_Solution.PixelConstants is not { ValueConstants.Length: 0 } || s_From.Constant is { ValueConstants.Length: > 0 }))
            {
                m_Log.WriteLine($"  {p_Name}: no room for the values of the reflection; not carried over.");
                return null;
            }

            var s_Pixel = new PixelPermutation();
            if (!Fill(s_Pixel, s_From, p_Name, p_F => (uint)p_F is c_CustomEnvmap or c_EnvmapMipCounts or c_CustomEnvmapScaleAmbient))
                return null;

            if (PixelShaderTranslation.OffWithoutMovie(s_From.ShaderBytecode) is var s_Off && s_Off != s_From.ShaderBytecode)
            {
                s_Pixel.ShaderBytecode = s_Off;
                s_Pixel.Guid = new RimeLib.Frostbite.Core.GUID(new Guid(System.Security.Cryptography.MD5.HashData(s_Off)));
            }

            if (Surface(p_Solution.SurfaceType, p_State) != p_Solution.SurfaceType)
            {
                if (DecalPixelShader.Cover(s_Pixel.ShaderBytecode, out var s_Failure) is not { } s_Covered)
                {
                    m_Log.WriteLine($"  {p_Name}: {s_Failure}; not carried over.");
                    return null;
                }

                s_Pixel.ShaderBytecode = s_Covered;
                s_Pixel.Guid = new RimeLib.Frostbite.Core.GUID(new Guid(System.Security.Cryptography.MD5.HashData(s_Pixel.ShaderBytecode)));
            }

            m_Into.PixelPermutations.Add(s_Pixel);
            var s_Constants = Constant(p_Solution.PixelConstants);
            if (s_Constants >= 0)
            {
                var s_Block = m_Into.Constants[(int)s_Constants];
                s_Block.Textures = s_Block.Textures.Concat(s_Reflections.Select(p_T => new RimeLib.Shader.Frostbite2_0.Frostbite.ShaderConstants.TextureConstant
                {
                    Index = p_T.Index, TextureType = TextureType.TextureType_Cube, Name = p_Reflection!.Texture,
                })).ToArray();
                if (s_Values.Count > 0)
                {
                    s_Block.ValueConstantsStart = (ushort)s_Values.Keys.First();
                    s_Block.ValueConstants = s_Values.Values.ToArray();
                }
            }

            return (m_Into.PixelPermutations.Count - 1, s_Constants);
        }

        /// <summary>The shader, its solutions paired with the template's in order, or nothing where they do not pair.</summary>
        public void Add(BaseInfo p_Info, BaseInfo p_Template, string p_Name)
        {
            var s_Path = m_From!.RenderPath;
            var s_Untessellated = p_Info.Solutions.Cast<ShaderSolution>()
                .Where(p_S => p_S.HullPermutation == null && p_S.DomainPermutation == null).ToList();
            if (p_Template.Solutions.Length == 1)
            {
                // A terrain decal also draws lit, with the sun, where Frostbite 2 only draws it into the g-buffer, and with a
                // tangent space in its vertices, which Frostbite 2's have none of.
                foreach (var s_Alike in new Func<ShaderSolution, bool>[]
                         {
                             p_S => p_S.State is ShaderSolutionState s_Own && TargetMode(s_Own.RenderMode) == p_Template.Solutions[0].State.Mode,
                             p_S => p_S.State.GeometryDeclarationHash == p_Template.Solutions[0].State.GeometryDeclarationHash,
                         })
                {
                    if (s_Untessellated.Count > 1)
                        s_Untessellated = s_Untessellated.Where(s_Alike).ToList();
                }
            }
            // Where this engine has one for each quality, the target, which has none, takes the one its scattering is taken at.
            if (s_Untessellated.Count > 1 && s_Untessellated.Select(p_S => ((ShaderSolutionState)p_S.State).Quality).Distinct().Count() == s_Untessellated.Count)
                s_Untessellated = s_Untessellated.Where(p_S => ((ShaderSolutionState)p_S.State).Quality == c_ScatteringQuality).ToList();

            if (p_Template.Solutions.Length > 1 && p_Template.Solutions.All(p_S => p_S.State.Mode is
                    ShaderRenderMode.ShaderRenderMode_DeferredShadingGBufferLayout0 or ShaderRenderMode.ShaderRenderMode_ZOnly))
            {
                Add3dTerrain(p_Info, p_Template, p_Name);
                return;
            }

            // A role is known only where each side has one solution: a 2d terrain shader's or a decal's.
            if (s_Untessellated.Count != 1 || p_Template.Solutions.Length != 1)
            {
                m_Log.WriteLine($"  {p_Name} ({s_Path}): {s_Untessellated.Count} solution(s) without tessellation, the template {p_Template.Solutions.Length}; " +
                    "solutions are paired only one to one, left out.");
                return;
            }

            var s_Key = RimeLib.Frostbite.Utils.HashQuickLowerCase(p_Name);
            var s_Solutions = new List<ushort>();
            foreach (var (s_Solution, s_TemplateSolution) in s_Untessellated.Zip(p_Template.Solutions))
            {
                if (Solution(s_Solution, s_TemplateSolution, s_Key, p_Name) is { } s_Index)
                    s_Solutions.Add(s_Index);
            }

            if (s_Solutions.Count == 0)
                return;

            var s_Info = new BaseInfo
            {
                Key = s_Key,
                SurfaceShaderType = p_Template.SurfaceShaderType,
                Flags = p_Info.Flags,
                BoolParameterCount = p_Info.BoolParameterCount,
                BoolParameterDefaultMask = p_Info.BoolParameterDefaultMask,
                BoolParameterRequiredMask = p_Info.BoolParameterRequiredMask,
                BoolParameterIds = (uint[])p_Info.BoolParameterIds.Clone(),
                StreamableTextures = StreamableTextures(p_Info, p_Name),
                StreamableExternalTextures = StreamableExternalTextures(p_Info, p_Name),
                SolutionIndices = s_Solutions,
            };
            m_Into.ShaderInfos.Add(s_Info);
        }

        // A 3d terrain shader's g-buffer solution in the source's packed state, and the bool parameter for radiosity.
        private const uint c_TerrainGBuffer = 0x00800300, c_EnlightenEnable = 8;
        private const string c_DestructionMaskEnable = "destructionMaskEnable";

        /// <summary>
        /// A 3d terrain shader with every state of the template's. Both engines draw the terrain's patches with the same
        /// vertex shader, so the template's is kept with the depth-only solutions; a g-buffer solution draws with the
        /// source's pixel shader and constants. The source tells tessellation and the sky's visibility apart, for which
        /// the one without is taken, and has no solution for a terrain without radiosity, which its shader is changed for.
        /// </summary>
        private void Add3dTerrain(BaseInfo p_Info, BaseInfo p_Template, string p_Name)
        {
            if (p_Info.BoolParameterCount != p_Template.BoolParameterCount || !p_Info.BoolParameterIds.SequenceEqual(p_Template.BoolParameterIds))
            {
                m_Log.WriteLine($"  {p_Name}: other bool parameters than the template's; left out.");
                return;
            }

            // The engine asks for the destruction mask as the terrain's layers say, for which every solution of the source
            // is alike; the template's level may have it the other way. The vertex shader is the same for both.
            var s_Mask = Array.IndexOf(p_Info.BoolParameterIds, RimeLib.Frostbite.Utils.HashQuickLowerCase(c_DestructionMaskEnable), 0, p_Info.BoolParameterCount) is var s_Bit and >= 0
                ? (byte)(1 << s_Bit) : (byte)0;
            var s_Masked = p_Info.Solutions.Any(p_S => (p_S.State.BoolPermutation & s_Mask) != 0);
            var s_States = new List<(BaseSolution Own, BaseState State)>();
            foreach (var s_Own in p_Template.Solutions)
            {
                var s_State = BaseDatabase.Clone(s_Own.State);
                s_State.BoolPermutation = (byte)(s_Masked ? s_State.BoolPermutation | s_Mask : s_State.BoolPermutation & ~s_Mask);
                if (s_States.All(p_S => p_S.State.Hash != s_State.Hash))
                    s_States.Add((s_Own, s_State));
            }

            var s_Pixels = new Dictionary<uint, (long Pixel, long Constants)>();
            foreach (var s_State in s_States.Select(p_S => p_S.State).Where(p_S => p_S.Mode == ShaderRenderMode.ShaderRenderMode_DeferredShadingGBufferLayout0))
            {
                if (s_Pixels.ContainsKey(s_State.BoolPermutation))
                    continue;

                var s_Source = p_Info.Solutions.Cast<ShaderSolution>().FirstOrDefault(p_S => p_S.State is ShaderSolutionState
                {
                    PackedState: c_TerrainGBuffer, PackedFlags: 0, Quality: 0,
                } s_Own && s_Own.BoolPermutation == (s_State.BoolPermutation | c_EnlightenEnable) && s_Own.GeometryDeclarationHash == s_State.GeometryDeclarationHash);
                if (s_Source?.PixelPermutation == null || s_Source.PixelConstants == null ||
                    TerrainPixel(s_Source, (s_State.BoolPermutation & c_EnlightenEnable) != 0, p_Name) is not { } s_Pixel)
                {
                    m_Log.WriteLine($"  {p_Name}: no pixel shader for bool permutation {s_State.BoolPermutation:X}; left out.");
                    return;
                }

                s_Pixels.Add(s_State.BoolPermutation, s_Pixel);
            }

            var s_Key = RimeLib.Frostbite.Utils.HashQuickLowerCase(p_Name);
            var s_Solutions = new List<ushort>();
            foreach (var (s_Own, s_State) in s_States)
            {
                s_State.SurfaceShaderNameHash = s_Key;
                if (m_Declarations.Add(s_State.GeometryDeclarationHash))
                    m_Into.Declarations.AddRange(m_From!.Declarations.Where(p_D => p_D.Hash == s_State.GeometryDeclarationHash).Select(BaseDatabase.Clone));

                var (s_Pixel, s_PixelConstants) = s_State.Mode == ShaderRenderMode.ShaderRenderMode_DeferredShadingGBufferLayout0
                    ? s_Pixels[s_State.BoolPermutation]
                    : (s_Own.PixelPermutation == null ? -1 : TemplatePermutation(s_Own.PixelPermutation, new PixelPermutation(), m_Into.PixelPermutations),
                        TemplateConstant(s_Own.PixelConstants));
                if (m_Into.Solutions.Count > ushort.MaxValue)
                    throw new TooManySolutionsException();
                m_Into.Solutions.Add(new BaseSolution
                {
                    StateHash = s_State.Hash,
                    Flags = s_Own.Flags,
                    SurfaceType = s_Own.SurfaceType,
                    BlendMode = s_Own.BlendMode,
                    AlphaRef = s_Own.AlphaRef,
                    VertexPermutationIndex = s_Own.VertexPermutation == null ? -1 : TemplatePermutation(s_Own.VertexPermutation, new BaseVertex
                    {
                        InputSignatureBytecode = s_Own.VertexPermutation.InputSignatureBytecode,
                        Elements = s_Own.VertexPermutation.Elements,
                    }, m_Into.VertexPermutations),
                    PixelPermutationIndex = s_Pixel,
                    VertexConstantsIndex = TemplateConstant(s_Own.VertexConstants),
                    PixelConstantsIndex = s_PixelConstants,
                    State = s_State,
                });
                s_Solutions.Add((ushort)(m_Into.Solutions.Count - 1));
            }

            m_Into.ShaderInfos.Add(new BaseInfo
            {
                Key = s_Key,
                SurfaceShaderType = p_Template.SurfaceShaderType,
                Flags = p_Template.Flags,
                BoolParameterCount = p_Template.BoolParameterCount,
                BoolParameterDefaultMask = p_Template.BoolParameterDefaultMask,
                BoolParameterRequiredMask = p_Template.BoolParameterRequiredMask,
                BoolParameterIds = (uint[])p_Template.BoolParameterIds.Clone(),
                StreamableTextures = StreamableTextures(p_Info, p_Name),
                StreamableExternalTextures = StreamableExternalTextures(p_Info, p_Name),
                SolutionIndices = s_Solutions,
            });
        }

        /// <summary>A 3d terrain solution's pixel shader and constants for Frostbite 2's g-buffer, null where it cannot be made.</summary>
        private (long Pixel, long Constants)? TerrainPixel(ShaderSolution p_Solution, bool p_Lit, string p_Name)
        {
            var s_Constants = Constant(p_Solution.PixelConstants);
            if (RadiosityPixel(p_Solution.PixelPermutation!.ShaderBytecode, m_Into.Constants[(int)s_Constants], p_Lit, p_Name) is not { } s_Bytecode ||
                Pixel(p_Solution.PixelPermutation, p_Name) is not { } s_Pixel)
                return null;

            m_Into.PixelPermutations[(int)s_Pixel].ShaderBytecode = s_Bytecode;
            m_Into.PixelPermutations[(int)s_Pixel].Guid = new RimeLib.Frostbite.Core.GUID(new Guid(System.Security.Cryptography.MD5.HashData(s_Bytecode)));
            return (s_Pixel, s_Constants);
        }

        /// <summary>
        /// A pixel shader lit by the terrain's radiosity, or with that left out, for Frostbite 2's g-buffer; null where it
        /// cannot be made. Its constants take what Frostbite 2 gives it for that.
        /// </summary>
        private byte[]? RadiosityPixel(byte[] p_Pixel, ShaderConstant s_Block, bool p_Lit, string p_Name)
        {
            string? s_Failure;
            byte[]? s_Bytecode;
            if (p_Lit)
            {
                // The engine writes the values one after another, so the added one's register is their count.
                var s_Transform = s_Block.ExternalValues.FirstOrDefault(p_V => p_V.Name == c_EnlightenTransform);
                if (s_Transform == null || s_Block.ConstantCount != s_Block.ExternalValues.Length || s_Block.ExternalValues.Any(p_V => p_V.ArraySize != 1))
                {
                    m_Log.WriteLine($"  {p_Name}: its constants have no place for '{c_EnlightenScale}'.");
                    return null;
                }

                s_Bytecode = TerrainPixelShaderPort.Lit(p_Pixel, s_Transform.Index - 1, s_Block.ConstantCount, out s_Failure);
                s_Block.ExternalValues =
                [
                    .. s_Block.ExternalValues,
                    new() { Name = c_EnlightenScale, Handle = RimeLib.Frostbite.Utils.HashQuickLowerCase(c_EnlightenScale), Index = ++s_Block.ConstantCount, ArraySize = 1, Size = 4 },
                ];
            }
            else
            {
                s_Bytecode = TerrainPixelShaderPort.Unlit(p_Pixel, out s_Failure);
                // The engine gives a terrain without radiosity no such textures; what is read of them is not used.
                foreach (var s_Texture in s_Block.ExternalTextures.Where(p_T => s_Irradiance.Contains(p_T.Name)))
                    s_Texture.Required = false;
            }

            if (s_Bytecode == null)
                m_Log.WriteLine($"  {p_Name}: {s_Failure}.");
            return s_Bytecode;
        }

        /// <summary>The solution's index in the target, drawn in the template solution's state; null where it uses what the target lacks.</summary>
        private ushort? Solution(ShaderSolution p_Solution, BaseSolution p_Template, uint p_Key, string p_Name)
        {
            if (p_Solution.GeometryPermutation != null)
            {
                m_Log.WriteLine($"  {p_Name}: a solution with a geometry shader; left out.");
                return null;
            }

            var s_Vertex = p_Solution.VertexPermutation == null ? null : Vertex((VertexShaderPermutation)p_Solution.VertexPermutation, p_Name);
            var s_Pixel = p_Solution.PixelPermutation == null ? null : Pixel(p_Solution.PixelPermutation, p_Name);
            if ((p_Solution.VertexPermutation != null && s_Vertex == null) || (p_Solution.PixelPermutation != null && s_Pixel == null))
                return null;

            var s_State = BaseDatabase.Clone(p_Template.State);
            s_State.SurfaceShaderNameHash = p_Key;
            s_State.BoolPermutation = p_Solution.State.BoolPermutation;
            if (s_State.GeometryDeclarationHash != p_Solution.State.GeometryDeclarationHash)
            {
                m_Log.WriteLine($"  {p_Name}: geometry declaration 0x{p_Solution.State.GeometryDeclarationHash:X8}, the template's 0x{s_State.GeometryDeclarationHash:X8}; left out.");
                return null;
            }

            if (m_Declarations.Add(s_State.GeometryDeclarationHash))
                m_Into.Declarations.AddRange(m_From!.Declarations.Where(p_D => p_D.Hash == s_State.GeometryDeclarationHash).Select(BaseDatabase.Clone));

            var s_Converted = new BaseSolution
            {
                StateHash = s_State.Hash,
                Flags = p_Template.Flags,
                SurfaceType = p_Template.SurfaceType,
                // What a decal writes of the g-buffer, the colour alone or the normal too, is its own.
                BlendMode = p_Template.SurfaceType == SurfaceShaderType.SurfaceShaderType_TransparentDecal ? p_Solution.BlendMode : p_Template.BlendMode,
                AlphaRef = p_Template.AlphaRef,
                VertexPermutationIndex = s_Vertex ?? -1,
                PixelPermutationIndex = s_Pixel ?? -1,
                VertexConstantsIndex = Constant(p_Solution.VertexConstants),
                PixelConstantsIndex = Constant(p_Solution.PixelConstants),
                State = s_State,
            };

            if (m_Into.Solutions.Count > ushort.MaxValue)
                throw new TooManySolutionsException();
            m_Into.Solutions.Add(s_Converted);
            return (ushort)(m_Into.Solutions.Count - 1);
        }

        private long? Vertex(VertexShaderPermutation p_Permutation, string p_Name)
        {
            var s_Vertex = new BaseVertex
            {
                InputSignatureBytecode = p_Permutation.InputSignatureBytecode,
                Elements = p_Permutation.Elements,
            };
            if (!Fill(s_Vertex, p_Permutation, p_Name))
                return null;

            m_Into.VertexPermutations.Add(s_Vertex);
            return m_Into.VertexPermutations.Count - 1;
        }

        private long? Pixel(Permutation p_Permutation, string p_Name)
        {
            var s_Pixel = new PixelPermutation();
            if (!Fill(s_Pixel, p_Permutation, p_Name))
                return null;

            m_Into.PixelPermutations.Add(s_Pixel);
            return m_Into.PixelPermutations.Count - 1;
        }

        /// <summary>Gives the permutation the source's bytecode and copies of its blocks; false where a function has no counterpart.</summary>
        /// <param name="p_Without">The functions to leave out.</param>
        private bool Fill(Permutation p_Into, Permutation p_From, string p_Name, Func<ShaderConstantFunction, bool>? p_Without = null)
        {
            var s_Functions = BaseDatabase.Clone(p_From.ConstantFunction);
            if (p_Without != null)
                s_Functions.Constants = s_Functions.Constants.Where(p_F => !p_Without(p_F.Function)).ToArray();
            foreach (var s_Function in s_Functions.Constants)
            {
                if (Function(s_Function.Function) is not { } s_Mapped)
                {
                    m_Log.WriteLine($"  {p_Name}: constant function {(uint)s_Function.Function} has no Frostbite 2 counterpart; solution left out.");
                    return false;
                }

                s_Function.Function = s_Mapped;
            }

            var s_Textures = BaseDatabase.Clone(p_From.TextureFunction);
            if (p_Without != null)
                s_Textures.Textures = s_Textures.Textures.Where(p_T => !p_Without(p_T.Function)).ToArray();
            foreach (var s_Texture in s_Textures.Textures)
            {
                if (Function(s_Texture.Function) is not { } s_Mapped)
                {
                    m_Log.WriteLine($"  {p_Name}: texture function {(uint)s_Texture.Function} has no Frostbite 2 counterpart; solution left out.");
                    return false;
                }

                s_Texture.Function = s_Mapped;
            }

            p_Into.Guid = p_From.Guid;
            p_Into.ShaderBytecode = p_From.ShaderBytecode;
            p_Into.InstructionCount = p_From.InstructionCount;
            p_Into.ConstantIndex = (int)Constant(p_From.Constant);
            m_Into.ConstantFunctions.Add(s_Functions);
            p_Into.ConstantFunctionIndex = m_Into.ConstantFunctions.Count - 1;
            m_Into.TextureFunctions.Add(s_Textures);
            p_Into.TextureFunctionIndex = m_Into.TextureFunctions.Count - 1;
            return true;
        }

        private static ShaderConstantFunction? Function(ShaderConstantFunction p_Function)
        {
            var s_Value = (uint)p_Function;
            if (s_Value <= c_LastSharedFunction)
                return p_Function;
            return s_Functions.TryGetValue(s_Value, out var s_Mapped) ? (ShaderConstantFunction)s_Mapped : null;
        }

        /// <summary>A copy of the block in the target, its textures named as there without a hash (Frostbite 2 stores none), -1 for none.</summary>
        private long Constant(ShaderConstant? p_Constant)
        {
            if (p_Constant == null)
                return -1;

            var s_Constant = BaseDatabase.Clone(p_Constant);
            foreach (var s_Texture in s_Constant.Textures)
            {
                s_Texture.Name = m_MoveName(s_Texture.Name);
                s_Texture.NameHash = 0;
            }

            foreach (var s_Value in s_Constant.ExternalValues)
            {
                if (!s_ExternalValues.TryGetValue(s_Value.Name, out var s_Name))
                    continue;

                s_Value.Name = s_Name;
                s_Value.Handle = RimeLib.Frostbite.Utils.HashQuickLowerCase(s_Name);
            }

            m_Into.Constants.Add(s_Constant);
            return m_Into.Constants.Count - 1;
        }

        /// <summary>
        /// The streamed textures by name: the source keeps the lowercase hash of the name, which the
        /// textures of the shader's constants carry with their names. Those named by none are left out.
        /// </summary>
        private BaseInfo.StreamableTexture[] StreamableTextures(BaseInfo p_Info, string p_Name)
        {
            var s_Names = p_Info.Solutions.SelectMany(p_S => new[] { p_S.VertexConstants, p_S.PixelConstants })
                .Where(p_C => p_C != null).SelectMany(p_C => p_C!.Textures)
                .GroupBy(p_T => p_T.NameHash).ToDictionary(p_G => p_G.Key, p_G => p_G.First().Name);

            var s_Result = new List<BaseInfo.StreamableTexture>();
            foreach (var s_Texture in p_Info.StreamableTextures.Cast<SurfaceShaderInfo.HashedStreamableTexture>())
            {
                if (!s_Names.TryGetValue(s_Texture.NameHash, out var s_Name))
                {
                    m_Log.WriteLine($"  {p_Name}: streamed texture 0x{s_Texture.NameHash:X8} is no texture of its constants; left out.");
                    continue;
                }

                s_Result.Add(new BaseInfo.StreamableTexture
                {
                    Name = m_MoveName(s_Name), CoordType = s_Texture.CoordType, VertexUsage = s_Texture.VertexUsage, Factor = s_Texture.Factor,
                });
            }

            return s_Result.ToArray();
        }

        /// <summary>
        /// The textures streamed through parameters, by the name of an external texture of the
        /// shader's constants whose hash the source keeps; those named by no such texture left out.
        /// </summary>
        private BaseInfo.StreamableExternalTexture[] StreamableExternalTextures(BaseInfo p_Info, string p_Name)
        {
            var s_Parameters = p_Info.Solutions.SelectMany(p_S => new[] { p_S.VertexConstants, p_S.PixelConstants })
                .Where(p_C => p_C != null).SelectMany(p_C => p_C!.ExternalTextures).Select(p_T => p_T.Name).Distinct()
                .SelectMany(p_N => new[] { (Hash: RimeLib.Frostbite.Utils.HashQuick(p_N), Name: p_N), (Hash: RimeLib.Frostbite.Utils.HashQuickLowerCase(p_N), Name: p_N) })
                .GroupBy(p_P => p_P.Hash).ToDictionary(p_G => p_G.Key, p_G => p_G.First().Name);

            var s_Result = new List<BaseInfo.StreamableExternalTexture>();
            foreach (var s_Texture in p_Info.StreamableExternalTextures.Cast<SurfaceShaderInfo.HashedStreamableExternalTexture>())
            {
                if (!s_Parameters.TryGetValue(s_Texture.ParameterNameHash, out var s_Parameter))
                {
                    m_Log.WriteLine($"  {p_Name}: streamed parameter texture 0x{s_Texture.ParameterNameHash:X8} names no external texture; left out.");
                    continue;
                }

                s_Result.Add(new BaseInfo.StreamableExternalTexture
                {
                    ParameterName = s_Parameter, ParameterId = s_Texture.ParameterId,
                    CoordType = s_Texture.CoordType, VertexUsage = s_Texture.VertexUsage, Factor = s_Texture.Factor,
                });
            }

            return s_Result.ToArray();
        }
    }
}

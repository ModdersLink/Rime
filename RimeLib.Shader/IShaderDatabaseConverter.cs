using System;
using System.Collections.Generic;
using System.IO;
using RimeLib.Frostbite;

namespace RimeLib.Shader
{
    /// <summary>A shader to convert: its name in the target, and the target's shader it draws like.</summary>
    /// <param name="Name">The shader asset's name in the target, as written.</param>
    /// <param name="TemplateKey">The key of the template shader in the template database.</param>
    public sealed record ConvertedShader(string Name, uint TemplateKey);

    /// <summary>
    /// A shader whose g-buffer pixel shader was translated into the target's: its name in the target, the source
    /// solution the translation was made from, the target's shader it is drawn as, and the translated bytecode for
    /// each of that template's solutions (by index, in the render path it was translated for). The template's
    /// vertex shader passes what a translation reads of the vertex besides its own outputs.
    /// </summary>
    /// <param name="Lightmapped">
    /// For a level with lightmaps, the translations onto the template's lightmapped pixel shaders in the target's other
    /// databases, each with the bytecode it replaces: a game's database has them only for what its own level lights so.
    /// </param>
    public sealed record TranslatedShader(string Name, uint SourceKey, int SourceSolution, uint TemplateKey,
        string RenderPath, IReadOnlyDictionary<int, TranslatedPixelShader> Pixels,
        IReadOnlyList<(byte[] Target, TranslatedPixelShader Pixel)>? Lightmapped = null)
    {
        /// <summary>The vertex declarations to give it solutions for; null for all its template has.</summary>
        public IReadOnlySet<uint>? Draws { get; init; }
    }

    /// <summary>A render path got more solutions than a shader database numbers.</summary>
    public sealed class TooManySolutionsException() : InvalidOperationException("More solutions than a shader database can index.");

    /// <summary>Converts shaders of this engine's shader databases to another engine's.</summary>
    public interface IShaderDatabaseConverter : IEngineInterface
    {
        /// <summary>
        /// Whether a pixel shader of this engine writes the g-buffer: all its targets, or the first ones with the packed
        /// normal, as plants and rubble do that leave their lighting to the engine's defaults. A transparent one writes light.
        /// </summary>
        bool WritesGBuffer(ShaderSolutionPixel p_Pixel);

        /// <summary>
        /// A shader database of the target's engine holding the given shaders of this engine's
        /// database, each under its name in the target. Each takes the type and solution states of
        /// its template, a shader of the target's engine drawn in the same role, solution for
        /// solution; its own bytecode, constants and textures are kept. Shaders whose solutions do
        /// not pair with their template's are left out and logged.
        /// </summary>
        /// <param name="p_Source">This engine's shaderdb resource.</param>
        /// <param name="p_Shaders">The shaders to convert, by key in the source.</param>
        /// <param name="p_Template">A shaderdb resource of the target's engine holding the templates.</param>
        /// <param name="p_MoveName">A texture's name as it is named in the target.</param>
        byte[] Convert(IReadableObject p_Source, IReadOnlyDictionary<uint, ConvertedShader> p_Shaders, IReadableObject p_Template, EngineType p_Target,
            Func<string, string> p_MoveName, TextWriter p_Log);

        /// <summary>
        /// A shader database of the target's engine holding each translated shader under its name: its template's
        /// solutions, states and vertex shaders, passing what a translation reads besides, with the translated pixel shaders in the solutions they were made
        /// for, bound by the source solution's constants - its textures and parameters - and the template's engine
        /// functions. The template's other solutions keep its own pixel shaders.
        /// </summary>
        /// <param name="p_Databases">What was read of the databases already, for the shaders and templates of every conversion it is given to.</param>
        /// <param name="p_Source">This engine's shaderdb resource, holding the translated shaders.</param>
        /// <param name="p_Template">A shaderdb resource of the target's engine holding the templates.</param>
        /// <param name="p_MoreTemplates">
        /// The target's other shaderdb resources holding the templates: their solutions for states the first has none
        /// for are added too, each with the translation of the first's solution whose pixel shader is the same, or its
        /// own lightmapped one's.
        /// </param>
        byte[] ConvertTranslated(SharedDatabases p_Databases, IReadableObject p_Source, IReadOnlyList<TranslatedShader> p_Shaders, IReadableObject p_Template,
            EngineType p_Target, Func<string, string> p_MoveName, TextWriter p_Log, IEnumerable<IReadableObject>? p_MoreTemplates = null, Func<uint, bool>? p_Used = null);

        /// <summary>
        /// A shader database of the target's engine holding each see-through shader under its name with its own
        /// vertex and pixel shaders, states, constants and textures: such a shader writes the colour on the screen
        /// itself, so it needs nothing of the target's but the same engine values. Solutions the target has no state
        /// for (another quality, a pass it does not draw) are left out; a shader with no solution left, or with one
        /// reading what the target does not have, is not in the result.
        /// </summary>
        /// <param name="p_Source">This engine's shaderdb resource, holding the shaders.</param>
        /// <param name="p_Reflection">The level's reflection, for shaders that take it from the engine; those are left out without one.</param>
        CarriedShaders ConvertWhole(IReadableObject p_Source, IReadOnlyList<CarriedShader> p_Shaders, SceneReflection? p_Reflection, EngineType p_Target,
            Func<string, string> p_MoveName, TextWriter p_Log);

        /// <summary>
        /// A g-buffer pixel shader of this engine rewritten for a solution of the target's engine: it reads what the
        /// target's vertex shader passes, and the vertex values that shader is made to pass besides, and writes the
        /// target's g-buffer, the light there as the target's own pixel shader reads it. Null with the reason where it
        /// does not translate.
        /// </summary>
        /// <param name="p_Source">The solution to translate, with the vertex shader drawn with it.</param>
        /// <param name="p_Target">The target's solution the translation is drawn in, with its vertex shader.</param>
        TranslatedPixelShader? Translate(ShaderSolutionPixel p_Source, ShaderSolutionPixel p_Target, out string? p_Failure);
    }
}

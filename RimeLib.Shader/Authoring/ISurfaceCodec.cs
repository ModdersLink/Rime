using System;
using System.Collections.Generic;
using RimeLib.Content.Mounting;
using RimeLib.Shader.Inspection;

namespace RimeLib.Shader.Authoring;

/// <summary>
/// How the engine moves the vertices of a mesh subset: not at all (a rigid mesh), by blending 1, 2 or 4 bones per
/// vertex (a skinned mesh), by hiding the destroyed parts of a composite mesh whose parts do not move,
/// or by moving each part of a composite mesh.
/// </summary>
public enum SubsetSkinning
{
    None,
    Bones1,
    Bones2,
    Bones4,
    StaticParts,
    MovableParts
}

/// <summary>A geometry declaration a mesh draws subsets with, and how it skins them. One mesh can draw a declaration with several skinnings.</summary>
public sealed record SubsetDeclaration(uint Hash, SubsetSkinning Skinning);

/// <summary>An existing surface shader a mesh would draw with, the declarations its subsets use and the bundles to search.</summary>
public sealed record SurfaceRequest(string Surface, IReadOnlyList<SubsetDeclaration> Declarations, IReadOnlyList<string> Bundles);

/// <summary>A mounted shader database: its resource name, the bundle it was read from (null when read from any) and its payload.</summary>
public sealed record ShaderDatabaseSource(string Name, string? Bundle, byte[] Data);

/// <summary>The shader databases that hold the surface, and every requirement it misses. Empty problems means it qualifies.</summary>
public sealed record SurfaceCheck(IReadOnlyList<string> Databases, IReadOnlyList<string> Problems);

/// <summary>
/// A new surface the asset owns: the surface asset's name (the shader key is its lowercase hash) and the expression that
/// gives its diffuse color, which the codec's color parameter multiplies. Without an expression the color parameter
/// alone is the color. Heat is how bright the surface of a vehicle is in a thermal view, from 0 to 1. A surface without it
/// looks as in the normal view. RunningAxis is the axis of the texture along the track of a vehicle: the picture then runs
/// with the track, one time for each turn that the game counts.
/// </summary>
public sealed record PrivateSurface(string Name, MaterialExpression? Expression = null, float? Heat = null, TextureAxis? RunningAxis = null);

/// <summary>
/// The surface of the dark edge of a scope's lens, for the subsets of the game's mesh that draw with these materials. The
/// vertex colors say how dark it is.
/// </summary>
public sealed record LensEdge(string Surface, string Mesh, IReadOnlyList<int> Materials);

/// <summary>An axis of a picture: across it, or down.</summary>
public enum TextureAxis { U, V }

/// <summary>
/// The surfaces to build, the declaration of every mesh subset that draws with them, the target bundles to take the
/// template from and the target level. The codec chooses the template, the target surface whose solutions the private
/// surfaces copy, by the kind of mesh the declarations come from. A reticle is see-through and glows in its color, and
/// the red channel of its texture is how solid it is. It needs no template. LensEdge is one more surface for the scope
/// that a reticle is for.
/// </summary>
public sealed record SurfaceDatabaseRequest(IReadOnlyList<PrivateSurface> Surfaces, IReadOnlyList<SubsetDeclaration> Declarations, IReadOnlyList<string> Bundles,
    string Level, bool IsReticle = false, LensEdge? LensEdge = null);

/// <summary>
/// A surface to write under a key, as copies of the source solutions its variants name. Textures names another texture for
/// textures of its pixel programs, by their lowercase names.
/// </summary>
public sealed record SurfaceEdit(uint Key, IReadOnlyList<VariantEdit> Variants, IReadOnlyDictionary<string, string>? Textures = null)
{
    /// <summary>What the surface shows where its source shows the texture.</summary>
    public string TextureFor(string p_Source) => Textures?.GetValueOrDefault(p_Source.ToLowerInvariant()) ?? p_Source;
}

/// <summary>
/// A copy of one source solution. Pixel replaces its pixel program, and PixelBindings the external values and textures
/// of its pixel solution block. Null keeps the source's, as every other stage and the state are kept. With Model the copy
/// is for a rigid model, when the source is for geometry of the terrain.
/// </summary>
public sealed record VariantEdit(SurfaceVariantSource Source, byte[]? Pixel = null, IReadOnlyList<ShaderBinding>? PixelBindings = null, ModelInstancing? Model = null);

/// <summary>How the engine draws a rigid model: alone, or with others that it reads from a buffer.</summary>
public enum ModelInstancing { None, Buffer }

/// <summary>A target surface whose records were copied into the output as a build input: what for, its name, the database and bundle it came from, and why it was chosen.</summary>
public sealed record SurfaceTemplate(string Role, string Name, string Database, string Bundle, string Reason);

/// <summary>A complete shader database (the IShaderDatabase resource payload) holding exactly the private surfaces, and the templates it was built from.</summary>
public sealed record SurfaceDatabase(byte[] Data, IReadOnlyList<SurfaceTemplate> Templates, IReadOnlyList<string> Warnings);

/// <summary>
/// An engine's surface shaders as <see cref="SurfaceModel"/>s: reading one out of a shader database, writing models back
/// as a database, and the rules a mesh's surfaces must meet. Every database Encode and Build write has each pixel
/// program regenerated from its recovered graph, or compiled from HLSL of Rime.
/// </summary>
public interface ISurfaceCodec : IEngineInterface
{
    /// <summary>The vector parameter that carries a material slot's color.</summary>
    string ColorParameter { get; }

    /// <summary>The texture parameter that carries a material slot's texture.</summary>
    string DiffuseParameter { get; }

    /// <summary>The skinning method (fb::ShaderSkinningMethod) MeshRenderer sets for a subset with this skinning.</summary>
    int SkinningMethod(SubsetSkinning p_Skinning);

    /// <summary>The key a database stores a surface under, from the surface's asset name.</summary>
    uint GetSurfaceKey(string p_Surface);

    /// <summary>Reads a stored surface key as text, false when the text is not a key of this engine.</summary>
    bool TryParseSurfaceKey(string p_Text, out uint p_Key);

    /// <summary>
    /// The shader databases mounted in the bundles, each read from its variant in that bundle, or every mounted one
    /// when <paramref name="p_Bundles"/> is null.
    /// </summary>
    IEnumerable<ShaderDatabaseSource> Databases(IEngineMounter p_Mounter, IReadOnlyList<string>? p_Bundles);

    /// <summary>
    /// The surface with the key <paramref name="p_Key"/> as the database resource <paramref name="p_Database"/> holds it, null when
    /// the database does not. Bindings are matched against each program's reflected interface where it names them.
    /// </summary>
    SurfaceModel? Decode(string p_Database, byte[] p_Data, uint p_Key, List<InspectionDiagnostic> p_Diagnostics);

    /// <summary>The surfaces with the keys, null for each that the database does not hold.</summary>
    IReadOnlyList<SurfaceModel?> Decode(string p_Database, byte[] p_Data, IEnumerable<uint> p_Keys, List<InspectionDiagnostic> p_Diagnostics);

    /// <summary>
    /// A database holding exactly the surfaces, each under its key, each with the table entry of the source surface its
    /// variants name in each render path. <paramref name="p_Template"/> is the database the sources were decoded from.
    /// Throws <see cref="BuildException"/> when a pixel program does not regenerate.
    /// </summary>
    byte[] Encode(IReadOnlyList<SurfaceEdit> p_Surfaces, byte[] p_Template);

    SurfaceCheck Check(IEngineMounter p_Mounter, SurfaceRequest p_Request);

    /// <summary>
    /// The private surfaces as copies of the template's solutions for the states the declarations draw with, with each
    /// expression lowered into the template's color pixel programs.
    /// </summary>
    SurfaceDatabase Build(IEngineMounter p_Mounter, SurfaceDatabaseRequest p_Request);
}

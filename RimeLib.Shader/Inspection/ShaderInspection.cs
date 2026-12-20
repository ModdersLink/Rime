using System.Collections.Generic;
using System.Text.Json.Serialization;
using RimeLib.Shader.Compilation;
using RimeLib.Shader.Generation;

namespace RimeLib.Shader.Inspection;

/// <summary>
/// What to inspect: a surface shader by its exact asset name or its stored key (<c>0x</c> and hex digits), optionally in one
/// database, one render path, one solution by its pool index in that database and path, one solution state and some stages
/// only. Recover asks for the value graph of each pixel program.
/// </summary>
public sealed record ShaderInspectionRequest(
    string? Surface = null,
    string? SurfaceKey = null,
    string? Database = null,
    string? Path = null,
    int? PoolIndex = null,
    string? State = null,
    IReadOnlyList<string>? Stages = null,
    bool Recover = true);

/// <summary>
/// A surface as one shader database holds it, the model <see cref="Authoring.ISurfaceCodec"/> decodes and encodes: its key,
/// the engine's table entry as named fields, the textures it streams, and every solution as its own variant.
/// inspect_shader reports it as it is.
/// </summary>
public sealed record SurfaceModel(
    string Database,
    string Key,
    IReadOnlyDictionary<string, string> Properties,
    IReadOnlyList<ShaderBinding> StreamedTextures,
    IReadOnlyList<SurfaceVariant> Variants);

/// <summary>
/// One solution of a surface: the database, render path, its index in the database's solution pool, its position in the
/// surface's solution list, its state hash and state fields (enum values by their engine names). Two variants stay
/// separate even when their programs are byte-identical. Source names the exact solution for a writer.
/// </summary>
public sealed record SurfaceVariant(
    string Id,
    string Database,
    string Path,
    int Solution,
    int Ordinal,
    string StateHash,
    IReadOnlyDictionary<string, string> State,
    IReadOnlyList<StageModel> Stages)
{
    [JsonIgnore]
    public SurfaceVariantSource Source { get; init; }
}

/// <summary>
/// The solution a variant was read from: its database resource, its render path as the engine numbers it, the key of the
/// surface that lists it and its index in that render path's solution pool. Several surfaces and states can share one
/// solution, and several solutions one program.
/// </summary>
public readonly record struct SurfaceVariantSource(string Database, int RenderPath, uint Surface, int Solution);

/// <summary>
/// One stage of a variant: the permutation it uses (pool index and stored identifier), the program it runs (the SHA-256 of
/// the bytecode, which names an <see cref="InspectedProgram"/>), and the bindings the engine supplies for it.
/// </summary>
public sealed record StageModel(
    string Stage,
    int Permutation,
    string PermutationGuid,
    uint InstructionCount,
    string Program,
    IReadOnlyList<ShaderBinding> Bindings)
{
    [JsonIgnore]
    public byte[] Bytecode { get; init; } = [];
}

/// <summary>
/// An engine record that supplies a value, texture or sampler to a stage, as stored: its kind, the record block it is in
/// (Block and BlockIndex), its position there, its slot and name, and its remaining fields. Values holds raw 32-bit
/// words, Floats the same words as numbers where they are finite. Register is the program register the record reaches
/// and Evidence says how that was established; Register is null where it was not.
/// </summary>
public sealed record ShaderBinding(
    string Kind,
    string Block,
    int BlockIndex,
    int Entry,
    int Slot,
    string? Name,
    IReadOnlyDictionary<string, string>? Fields,
    IReadOnlyList<uint>? Values,
    IReadOnlyList<double?>? Floats,
    string? Register,
    string Evidence);

/// <summary>
/// A program, once per distinct bytecode: the variants that run it, its container chunks, its interface as reflected,
/// every instruction and declaration with its byte range, and the value graph where recovery ran.
/// Covered equals the program chunk size when every token decoded. Editing says whether a pixel program regenerates and
/// lists the edits generate_surface accepts on it.
/// </summary>
public sealed record InspectedProgram(
    string Id,
    string Stage,
    string Profile,
    int Size,
    IReadOnlyList<string> Variants,
    IReadOnlyList<DxbcChunk> Chunks,
    DxbcChunk? Program,
    int Covered,
    ShaderProgram? Interface,
    IReadOnlyList<DxbcInstruction> Instructions,
    ShaderGraph? Graph,
    IReadOnlyList<InspectionDiagnostic> Diagnostics,
    ShaderEditing? Editing = null);

/// <summary>A problem or an unsupported case, with the variant, program and instruction it concerns where known.</summary>
public sealed record InspectionDiagnostic(
    string Code,
    string Message,
    string? Variant = null,
    string? Program = null,
    int? Instruction = null);

/// <summary>The result of inspect_shader.</summary>
public sealed record ShaderInspection(
    ShaderInspectionRequest Request,
    IReadOnlyList<SurfaceModel> Surfaces,
    IReadOnlyList<InspectedProgram> Programs,
    IReadOnlyList<InspectionDiagnostic> Diagnostics);

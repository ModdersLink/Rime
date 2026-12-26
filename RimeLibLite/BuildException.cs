using System;

namespace RimeLib;

/// <summary>
/// Why a build or command failed: a machine code, and where, as far as known: the asset slot and request field, the
/// surface, the expression node and its pin, the line in the node's code, and the compiler profile and draw state of a
/// shader program.
/// </summary>
public sealed record BuildError(string Code, string Message, string? Slot = null, string? Field = null, string? Surface = null,
    string? Node = null, string? Pin = null, int? Line = null, string? Profile = null, string? State = null)
{
    public const string InvalidInput = "invalid_input";
    public const string InvalidExpression = "invalid_expression";
    public const string Unsupported = "unsupported";
    public const string NotFound = "not_found";
    public const string Refused = "refused";
    public const string TargetNotMounted = "target_not_mounted";
    public const string OverrideInvalid = "override_invalid";
    public const string DependencyMissing = "dependency_missing";
    public const string DependencyAmbiguous = "dependency_ambiguous";
    public const string IncompatibleReports = "incompatible_reports";
    public const string ReadbackFailed = "readback_failed";
    public const string TooLarge = "too_large";
    public const string TextureUnavailable = "texture_unavailable";
    public const string ShaderCompilerUnavailable = "shader_compiler_unavailable";
    public const string ShaderCompile = "shader_compile";
    public const string ShaderGeneration = "shader_generation";
    public const string ShaderRegeneration = "shader_regeneration";
    public const string TemplateMissing = "template_missing";
    public const string TemplateAmbiguous = "template_ambiguous";
    public const string TemplateInvalid = "template_invalid";
}

/// <summary>A build failure the caller can act on, described by its <see cref="BuildError"/>.</summary>
public sealed class BuildException(BuildError p_Error) : Exception(p_Error.Message)
{
    public BuildException(string p_Code, string p_Message, string? Slot = null, string? Field = null, string? Surface = null,
        string? Node = null, string? Pin = null, int? Line = null, string? Profile = null, string? State = null)
        : this(new BuildError(p_Code, p_Message, Slot, Field, Surface, Node, Pin, Line, Profile, State))
    {
    }

    public BuildError Error { get; } = p_Error;
}

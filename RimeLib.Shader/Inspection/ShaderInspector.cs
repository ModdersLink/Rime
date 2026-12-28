using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using RimeLib.Content.Mounting;
using RimeLib.Shader.Authoring;
using RimeLib.Shader.Compilation;
using RimeLib.Shader.Generation;

namespace RimeLib.Shader.Inspection;

/// <summary>Reads a surface shader out of the mounted shader databases, read-only.</summary>
public static class ShaderInspector
{
    /// <summary>The seeds each pixel program is evaluated on to decide whether it regenerates.</summary>
    const int c_Seeds = 4;

    public static ShaderInspection Inspect(IEngineMounter p_Mounter, ISurfaceCodec p_Codec, ShaderInspectionRequest p_Request)
    {
        if (p_Request.PoolIndex is < 0)
            throw new BuildException(BuildError.InvalidInput, "poolIndex must not be negative.");
        if (p_Request.PoolIndex != null && (string.IsNullOrWhiteSpace(p_Request.Database) || string.IsNullOrWhiteSpace(p_Request.Path)))
            throw new BuildException(BuildError.InvalidInput, "poolIndex needs the database and path it indexes.");

        var s_Key = Key(p_Codec, p_Request.Surface, p_Request.SurfaceKey);
        var s_Label = p_Request.Surface ?? p_Request.SurfaceKey;

        var s_Diagnostics = new List<InspectionDiagnostic>();
        var s_Surfaces = new List<SurfaceModel>();
        foreach (var (_, s_Surface) in Holding(p_Mounter, p_Codec, p_Request.Database, s_Key, s_Diagnostics))
            s_Surfaces.Add(s_Surface with { Variants = s_Surface.Variants.Where(p_Variant => Selected(p_Request, p_Variant)).Select(p_Variant => p_Variant with
            {
                Stages = p_Variant.Stages.Where(p_Stage => p_Request.Stages == null
                    || p_Request.Stages.Contains(p_Stage.Stage, StringComparer.OrdinalIgnoreCase)).ToList(),
            }).ToList() });

        if (s_Surfaces.Sum(p_Surface => p_Surface.Variants.Count) == 0)
            throw new BuildException(BuildError.NotFound, s_Surfaces.Count == 0
                ? $"No mounted shader database holds {s_Label}."
                : $"{s_Label} has no solution with the requested path, pool index and state.");

        return new ShaderInspection(p_Request, s_Surfaces, Programs(s_Surfaces, p_Request.Recover), s_Diagnostics);
    }

    /// <summary>The key of the surface a request names by exactly one of its asset name and its stored key.</summary>
    public static uint Key(ISurfaceCodec p_Codec, string? p_Surface, string? p_SurfaceKey)
    {
        if (string.IsNullOrWhiteSpace(p_Surface) == string.IsNullOrWhiteSpace(p_SurfaceKey))
            throw new BuildException(BuildError.InvalidInput, "The request must name the surface by exactly one of surface and surfaceKey.");
        if (!string.IsNullOrWhiteSpace(p_Surface))
            return p_Codec.GetSurfaceKey(p_Surface);
        if (!p_Codec.TryParseSurfaceKey(p_SurfaceKey!, out var s_Key))
            throw new BuildException(BuildError.InvalidInput, $"{p_SurfaceKey} is not a surface key. Use 0x and up to 8 hex digits.");

        return s_Key;
    }

    /// <summary>
    /// The surface in each mounted database (or the one named) that holds it, with that database. A database that cannot
    /// be read adds a diagnostic and is skipped.
    /// </summary>
    public static List<(ShaderDatabaseSource Database, SurfaceModel Surface)> Holding(IEngineMounter p_Mounter, ISurfaceCodec p_Codec, string? p_Database,
        uint p_Key, List<InspectionDiagnostic> p_Diagnostics)
    {
        var s_Holding = new List<(ShaderDatabaseSource, SurfaceModel)>();
        foreach (var s_Database in p_Codec.Databases(p_Mounter, null))
        {
            if (p_Database != null && !string.Equals(p_Database, s_Database.Name, StringComparison.OrdinalIgnoreCase))
                continue;

            try
            {
                if (p_Codec.Decode(s_Database.Name, s_Database.Data, p_Key, p_Diagnostics) is { } s_Surface)
                    s_Holding.Add((s_Database, s_Surface));
            }
            catch (InvalidDataException s_Error)
            {
                p_Diagnostics.Add(new InspectionDiagnostic("unreadable_database", $"{s_Database.Name}: {s_Error.Message}"));
            }
        }

        return s_Holding;
    }

    static bool Selected(ShaderInspectionRequest p_Request, SurfaceVariant p_Variant)
    {
        if (p_Request.Path != null && !string.Equals(p_Request.Path, p_Variant.Path, StringComparison.OrdinalIgnoreCase))
            return false;
        if (p_Request.PoolIndex != null && p_Request.PoolIndex != p_Variant.Solution)
            return false;
        if (p_Request.State == null)
            return true;

        var s_State = p_Request.State.StartsWith("0x", StringComparison.OrdinalIgnoreCase) ? p_Request.State[2..] : p_Request.State;
        return ulong.TryParse(s_State, System.Globalization.NumberStyles.HexNumber, null, out var s_Hash) && p_Variant.StateHash == $"0x{s_Hash:x16}";
    }

    /// <summary>Each distinct program once, decoded, with the variants that run it, recovered where it is a pixel program.</summary>
    static List<InspectedProgram> Programs(List<SurfaceModel> p_Surfaces, bool p_Recover)
    {
        var s_Programs = new List<InspectedProgram>();
        var s_Stages = p_Surfaces.SelectMany(p_S => p_S.Variants).SelectMany(p_V => p_V.Stages.Select(p_Stage => (Variant: p_V.Id, Stage: p_Stage)));
        foreach (var s_Group in s_Stages.GroupBy(p_S => p_S.Stage.Program))
        {
            var s_Stage = s_Group.First().Stage;
            var s_Variants = s_Group.Select(p_S => p_S.Variant).Distinct().ToList();
            var s_Local = new List<InspectionDiagnostic>();

            DxbcProgram? s_Decoded = null;
            try
            {
                s_Decoded = DxbcInstructions.Read(s_Stage.Bytecode);
            }
            catch (InvalidDataException s_Error)
            {
                s_Local.Add(new InspectionDiagnostic("undecodable_program", s_Error.Message, Program: s_Group.Key));
            }

            ShaderProgram? s_Interface = null;
            try
            {
                s_Interface = ShaderProgram.Read(s_Stage.Bytecode);
            }
            catch (Exception s_Error) when (s_Error is InvalidOperationException or InvalidDataException)
            {
                s_Local.Add(new InspectionDiagnostic("no_interface", s_Error.Message, Program: s_Group.Key));
            }

            ShaderGraph? s_Graph = null;
            ShaderEditing? s_Editing = null;
            if (p_Recover && s_Decoded is { Stage: "ps" } && s_Interface != null)
            {
                s_Graph = ShaderGraphRecovery.Recover(s_Decoded);
                s_Graph = s_Graph with { Groups = ShaderGroups.Find(s_Graph.Nodes, s_Graph.Outputs) };
                s_Editing = ShaderGraphEditing.Capabilities(s_Graph, GraphRegeneration.Regenerate(s_Interface, s_Graph, c_Seeds));
                s_Local.AddRange(s_Graph.Diagnostics.Select(p_D => p_D with { Program = s_Group.Key }));
            }

            if (s_Decoded != null && s_Decoded.Covered != s_Decoded.Program.Size)
                s_Local.Add(new InspectionDiagnostic("trailing_bytes",
                    $"{s_Decoded.Program.Size - s_Decoded.Covered} byte(s) of the program chunk follow the declared program length.", Program: s_Group.Key));

            s_Programs.Add(new InspectedProgram(s_Group.Key, s_Stage.Stage, s_Decoded?.Profile ?? "unknown", s_Stage.Bytecode.Length, s_Variants,
                s_Decoded?.Chunks ?? [], s_Decoded?.Program, s_Decoded?.Covered ?? 0, s_Interface, s_Decoded?.Instructions ?? [], s_Graph, s_Local, s_Editing));
        }

        return s_Programs;
    }
}

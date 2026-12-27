using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Threading.Tasks;
using RimeLib.Frostbite.Core;
using RimeLib.Shader.Authoring;
using RimeLib.Shader.Frostbite2_0.Frostbite;
using RimeLib.Shader.Generation;

namespace RimeLib.Shader.Frostbite2_0;

/// <summary>
/// The last step of every shader database Rime writes: each pixel program is replaced by the one Rime compiles from its
/// recovered graph, so no program of the game's own compiler ships. A permutation keeps its constants and functions,
/// which the regenerated program reads through the same registers.
/// A reticle needs none of this: Rime compiles all its programs from its own HLSL.
/// </summary>
public static class PixelRegeneration
{
    /// <summary>The seeds each regenerated program is evaluated on against its graph.</summary>
    public const int Seeds = 4;

    /// <summary>Regenerated programs by the SHA-256 of the program they replace, for the life of the process.</summary>
    static readonly ConcurrentDictionary<string, byte[]> s_Regenerated = new();

    /// <summary>The same across runs; one that does not regenerate is kept as nothing, and tried again for its reason.</summary>
    static readonly KeptResults s_Kept = new("pixel-programs", typeof(PixelRegeneration));

    /// <summary>Has a program Rime compiled written as it is, in this build and in later ones that take it over from the kept results.</summary>
    public static void Keep(byte[] p_Bytecode) => s_Regenerated[Id(p_Bytecode)] = s_Kept.Get(p_Bytecode, () => p_Bytecode);

    public static string Id(byte[] p_Bytecode) => Convert.ToHexString(SHA256.HashData(p_Bytecode)).ToLowerInvariant();

    /// <summary>
    /// Regenerates every pixel permutation of the container in place, each distinct program once. Programs in
    /// <paramref name="p_Produced"/> (by <see cref="Id"/>) were compiled by Rime in this build and are kept. Throws
    /// <see cref="BuildException"/> shader_regeneration, naming every program that does not regenerate, and then
    /// changes nothing.
    /// </summary>
    public static void Run(ShaderDatabaseContainer p_Container, IReadOnlySet<string>? p_Produced = null)
    {
        var s_Permutations = p_Container.Databases.Values.SelectMany(p_D => p_D.PixelPermutations).Where(p_P => p_P.ShaderBytecode.Length > 0)
            .GroupBy(p_P => Id(p_P.ShaderBytecode)).Where(p_G => p_Produced?.Contains(p_G.Key) != true).ToList();

        var s_Problems = new ConcurrentBag<string>();
        var s_Results = new ConcurrentDictionary<string, byte[]>();
        Parallel.ForEach(s_Permutations, p_Group =>
        {
            if (s_Regenerated.TryGetValue(p_Group.Key, out var s_Known))
            {
                s_Results[p_Group.Key] = s_Known;
                return;
            }

            var s_Program = p_Group.First().ShaderBytecode;
            var s_Bytecode = s_Kept.Get(s_Program, () => GraphRegeneration.Regenerate(s_Program, Seeds) is { Succeeded: true } s_Made ? s_Made.Bytecode! : []);
            if (s_Bytecode.Length == 0)
            {
                s_Problems.Add($"{p_Group.Key}: {GraphRegeneration.Regenerate(s_Program, Seeds)?.Problem ?? "not a pixel program"}");
                return;
            }

            s_Regenerated[p_Group.Key] = s_Results[p_Group.Key] = s_Bytecode;
            s_Regenerated[Id(s_Bytecode)] = s_Bytecode;
        });

        if (!s_Problems.IsEmpty)
            throw new BuildException(BuildError.ShaderRegeneration,
                $"{s_Problems.Count} pixel program(s) do not regenerate: {string.Join("; ", s_Problems.OrderBy(p_P => p_P, StringComparer.Ordinal))}");

        foreach (var s_Group in s_Permutations)
        {
            var s_Bytecode = s_Results[s_Group.Key];
            var s_Guid = new GUID(new Guid(SHA256.HashData(s_Bytecode).AsSpan(0, 16)));
            var s_Count = (uint)Compilation.ShaderProgram.Read(s_Bytecode).InstructionCount;
            foreach (var s_Permutation in s_Group)
            {
                s_Permutation.ShaderBytecode = s_Bytecode;
                s_Permutation.Guid = s_Guid;
                s_Permutation.InstructionCount = s_Count;
            }
        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using RimeLib.Content.Mounting;

namespace RimeLib.Cmd;

internal static class LevelSuperbundles
{
    /// <summary>Mounts the superbundles of levels with all that every level can use, and leaves out what is mounted.</summary>
    public static void MountLevels(this IEngineMounter p_Mounter, IEnumerable<string> p_Levels)
    {
        // The large sizes of the textures are in the superbundles with chunks
        var s_Needed = p_Mounter.GetAvailableSuperbundles().Where(p_Name => p_Name.Contains("chunks", StringComparison.OrdinalIgnoreCase))
            .Concat(p_Mounter.GetSharedSuperbundles())
            .Concat(p_Levels)
            .Except(p_Mounter.GetMountedSuperbundles(), StringComparer.OrdinalIgnoreCase)
            .ToList();

        foreach (var s_Superbundle in s_Needed)
            p_Mounter.MountSuperbundle(s_Superbundle, true).GetAwaiter().GetResult();
    }
}

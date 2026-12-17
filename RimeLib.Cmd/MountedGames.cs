using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Runtime.CompilerServices;
using RimeLib.Content.Mounting;
using RimeLib.Frostbite;
using RimeLib.Serialization;
using RimeLib.Serialization.Types;

namespace RimeLib.Cmd
{
    /// <summary>
    /// The game types (RimeLib.Serialization.&lt;internal name&gt;) a mounted game reads with, as mount_game's
    /// Game argument named them (PLAN_MULTIGAME.md, phase 5).
    /// </summary>
    internal static class MountedGames
    {
        private static readonly ConditionalWeakTable<IEngineMounter, GameTypes> s_Games = new();

        /// <summary>Loads a game's types and checks they are for this engine; says why not to the writer.</summary>
        public static bool TryLoad(string p_Game, EngineType p_Engine, TextWriter p_Writer, [NotNullWhen(true)] out GameTypes? p_Types)
        {
            if (!GameTypes.TryLoad(p_Game, out p_Types))
            {
                p_Writer.WriteLine($"There are no types for {p_Game}: {GameTypes.AssemblyName(p_Game)} is missing. generate_types makes it.");
                return false;
            }

            if (p_Types.Engine != p_Engine)
            {
                p_Writer.WriteLine($"{p_Game}'s types are for {p_Types.Engine}, not {p_Engine}.");
                p_Types = null;
                return false;
            }

            return true;
        }

        /// <summary>Reads a partition with a game's types.</summary>
        public static DatabasePartitionBase Read(this IPartitionConverter p_Converter, string p_Name, IObjectVariant p_Variant, IContainerTypeResolver p_Types) =>
            p_Converter.FromPartitionObject(p_Name, p_Variant, p_Types);

        /// <summary>Reads a mounted game's partition with the types mount_game named.</summary>
        public static DatabasePartitionBase Read(this IPartitionConverter p_Converter, IEngineMounter p_Game, string p_Name, IObjectVariant p_Variant) =>
            p_Converter.Read(p_Name, p_Variant, TypesOf(p_Game));

        public static void Set(IEngineMounter p_Mounter, GameTypes p_Types) => s_Games.AddOrUpdate(p_Mounter, p_Types);

        public static GameTypes? Of(IEngineMounter p_Mounter) => s_Games.TryGetValue(p_Mounter, out var s_Types) ? s_Types : null;

        /// <summary>The types a mounted game reads with, as mount_game named them; the engines have none of their own.</summary>
        /// <exception cref="InvalidOperationException">The game was mounted without them, which mount_game no longer allows.</exception>
        public static GameTypes TypesOf(IEngineMounter p_Mounter) =>
            Of(p_Mounter) ?? throw new System.InvalidOperationException($"'{p_Mounter.GetGamePath()}' has no game types: mount it with its internal name (mount_game <path> <engine> <auto_mount> Warsaw).");

        /// <summary>The mounted game's types; says how to name them when mount_game was given none.</summary>
        public static bool Require(IEngineMounter p_Mounter, TextWriter p_Writer, [NotNullWhen(true)] out GameTypes? p_Types)
        {
            p_Types = Of(p_Mounter);
            if (p_Types == null)
                p_Writer.WriteLine($"This needs the game's types: mount '{p_Mounter.GetGamePath()}' with its internal name (mount_game <path> <engine> <auto_mount> Warsaw).");
            return p_Types != null;
        }
    }
}

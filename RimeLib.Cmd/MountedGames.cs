using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Linq;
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

        // The internal name mount_game was given, with types or (for extraction only) without.
        private static readonly ConditionalWeakTable<IEngineMounter, string> s_Names = new();

        public static void SetName(IEngineMounter p_Mounter, string p_Game) => s_Names.AddOrUpdate(p_Mounter, p_Game);

        /// <summary>The internal name the game was mounted with.</summary>
        public static string? NameOf(IEngineMounter p_Mounter) => s_Names.TryGetValue(p_Mounter, out var s_Name) ? s_Name : null;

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
        /// <exception cref="GameTypesMissingException">The game was mounted before it had types, for extraction only.</exception>
        public static GameTypes TypesOf(IEngineMounter p_Mounter) =>
            Of(p_Mounter) ?? throw new GameTypesMissingException(NoTypes(p_Mounter));

        private static string NoTypes(IEngineMounter p_Mounter) =>
            $"'{p_Mounter.GetGamePath()}' was mounted without game types, for extraction only: run extract_ebx_types and generate_types, then mount it again.";

        /// <summary>The mounted game's types; says how to name them when mount_game was given none.</summary>
        public static bool Require(IEngineMounter p_Mounter, TextWriter p_Writer, [NotNullWhen(true)] out GameTypes? p_Types)
        {
            p_Types = Of(p_Mounter);
            if (p_Types == null)
                p_Writer.WriteLine(NoTypes(p_Mounter));
            return p_Types != null;
        }
    }

    /// <summary>
    /// A command needs the types of a game mounted without them (for extraction only); the command fails
    /// with the message instead of ending the session.
    /// </summary>
    internal sealed class GameTypesMissingException(string p_Message) : System.InvalidOperationException(p_Message);
}

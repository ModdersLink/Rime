using System;
using System.Collections.Generic;
using System.Linq;

namespace RimeLib.Content.Building
{
    /// <summary>
    /// What a cas build may do with content sourced from the game: data mounted from the player's
    /// install, as opposed to data the mod authored (new or modified partitions, generated resources,
    /// files). Only cas builds honour anything but <see cref="Embed"/>.
    /// </summary>
    public enum GameContentMode
    {
        /// <summary>Ref what the catalog holds, ship everything else inline (the historical behaviour).</summary>
        Embed,

        /// <summary>
        /// Every game-sourced ebx/res/chunk is written as a sha1 ref to the game's own catalogs, retail
        /// inline entries included. A game entry that cannot be ref'd fails the build, listing each one;
        /// nothing is written.
        /// </summary>
        RefsOnly,

        /// <summary>As <see cref="RefsOnly"/>, but a game entry that cannot be ref'd is left out of the bundle and reported.</summary>
        RefsOnlyDrop,
    }

    /// <summary>
    /// Content the mod built from game data rather than authored itself (e.g. converted from another
    /// game). It is memory-backed like mod content, but its bytes are still the game's, so a refs-only
    /// build treats it as game content that has no catalog ref.
    /// </summary>
    public interface IGameDerived
    {
        /// <summary>Where the bytes came from; null when the object is mod-authored after all.</summary>
        string? GameSource { get; }
    }

    /// <summary>A game-sourced entry a refs-only build could not write as a ref.</summary>
    public sealed record GameContentEntry(string Bundle, string Kind, string Name, long Size, string Source, string Reason)
    {
        public override string ToString() => $"{Kind,-5} {Name}  size={Size}  source={Source}  ({Reason})  in {Bundle}";
    }

    /// <summary>What a refs-only build wrote, for the caller to print.</summary>
    public sealed class GameContentReport
    {
        /// <summary>Game entries written as sha1 refs.</summary>
        public int GameRefs { get; set; }

        /// <summary>Of those, retail entries that were stored inline and are now refs.</summary>
        public int InlineMadeRefs { get; set; }

        /// <summary>
        /// Retail dbx entries stored inline, written as bare refs like every other retail dbx entry (the
        /// engine never fetches dbx, and no catalog holds any dbx blob).
        /// </summary>
        public int DbxInlineMadeRefs { get; set; }

        /// <summary>Mod-authored ebx that is byte-identical to a game partition, written as a ref.</summary>
        public int ModIdenticalToGame { get; set; }

        /// <summary>Mod-authored entries shipped inline.</summary>
        public int ModInline { get; set; }

        public long ModInlineBytes { get; set; }

        /// <summary>Game entries that could not be ref'd (failed or dropped).</summary>
        public List<GameContentEntry> Rejected { get; } = new();

        /// <summary>
        /// What each bundle of a cas build holds, per kind (ebx, res, chunk): entries written as sha1 refs
        /// and entries carried inline, with their stored sizes. Inline bytes ship in the superbundle and
        /// load with the bundle; refs read the player's own install.
        /// </summary>
        public SortedDictionary<string, SortedDictionary<string, ContentTally>> Bundles { get; } = new(StringComparer.OrdinalIgnoreCase);

        public void Count(string p_Bundle, string p_Kind, long p_Size, bool p_Inline)
        {
            if (!Bundles.TryGetValue(p_Bundle, out var s_Kinds))
                Bundles[p_Bundle] = s_Kinds = new SortedDictionary<string, ContentTally>(StringComparer.Ordinal);
            if (!s_Kinds.TryGetValue(p_Kind, out var s_Tally))
                s_Kinds[p_Kind] = s_Tally = new ContentTally();

            if (p_Inline)
            {
                s_Tally.Inline++;
                s_Tally.InlineBytes += p_Size;
            }
            else
            {
                s_Tally.Refs++;
                s_Tally.RefBytes += p_Size;
            }
        }
    }

    /// <summary>One kind of entry in one bundle: how many are refs and how many inline, and their stored bytes.</summary>
    public sealed class ContentTally
    {
        public int Refs { get; set; }
        public long RefBytes { get; set; }
        public int Inline { get; set; }
        public long InlineBytes { get; set; }

        public override string ToString() => $"{Refs} ref'd ({RefBytes} bytes), {Inline} inline ({InlineBytes} bytes)";
    }

    /// <summary>A refs-only build found game content it could only have shipped as bytes.</summary>
    public sealed class GameContentEmbedException : Exception
    {
        public IReadOnlyList<GameContentEntry> Entries { get; }

        public GameContentEmbedException(IReadOnlyList<GameContentEntry> p_Entries)
            : base(Describe(p_Entries))
        {
            Entries = p_Entries;
        }

        private static string Describe(IReadOnlyList<GameContentEntry> p_Entries)
        {
            var s_Lines = new List<string>
            {
                $"refs-only: {p_Entries.Count} game-sourced entr{(p_Entries.Count == 1 ? "y" : "ies")} " +
                $"({p_Entries.Sum(p_E => p_E.Size)} bytes) are not in the game's catalogs and would have been embedded. " +
                "Nothing was written. Remove them, or build with refsonlydrop to leave them out:"
            };
            s_Lines.AddRange(p_Entries.Select(p_E => "  " + p_E));
            return string.Join(Environment.NewLine, s_Lines);
        }
    }
}

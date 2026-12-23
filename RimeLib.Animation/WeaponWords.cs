using System.Collections.Generic;
using System.Linq;

namespace RimeLib.Animation;

/// <summary>
/// The words that the editor and Blender show for the <see cref="AnimationWeaponClip.Action"/> and the
/// <see cref="AnimationWeaponClip.Attachment"/> of a weapon clip, in the order to list them. Movements are the actions of the
/// soldier's own movement, such as a vault. Few weapons need motions of their own for these, so a list shows them last, in one
/// group that starts closed.
/// </summary>
public sealed record WeaponWords(OrderedDictionary<string, string> Actions, OrderedDictionary<string, string> Attachments, List<string> Movements)
{
    private static readonly OrderedDictionary<string, string> c_Stances = new() { ["stand"] = "standing", ["crouch"] = "crouching", ["prone"] = "prone", ["crawl"] = "crawling" };

    /// <summary>
    /// The clips of a view in the order to list them, each with a label such as "Grenade launcher: Reload, prone". The
    /// third-person controllers reach a few first-person clips as well, which are not in that list. A clip without an
    /// action has the name of its controller. Clips with the same label and length get a number.
    /// </summary>
    public List<(AnimationWeaponClip Clip, string Label)> Labels(AnimationInspection p_Inspection, string p_View)
    {
        var s_Seen = new Dictionary<string, int>();

        return p_Inspection.Weapons[0].Clips
            .Where(p_Clip => p_Clip.Views.Contains(p_View) && (p_View == "firstPerson" || !p_Clip.Views.Contains("firstPerson")))
            .OrderBy(p_Clip => p_Clip.Attachment == null ? -1 : Attachments.IndexOf(p_Clip.Attachment))
            .ThenBy(p_Clip => p_Clip.Action == null ? Actions.Count : Actions.IndexOf(p_Clip.Action))
            .ThenBy(p_Clip => p_Clip.Stance == null ? -1 : c_Stances.IndexOf(p_Clip.Stance))
            .Select(p_Clip =>
            {
                var s_Label = Label(p_Clip.Action, p_Clip.Attachment, p_Clip.Stance, p_Inspection.Nodes[p_Clip.Controller].Name ?? p_Clip.Controller);
                var s_Key = $"{s_Label} {p_Clip.Seconds:0.00}";
                var s_Count = s_Seen[s_Key] = s_Seen.GetValueOrDefault(s_Key) + 1;
                return (p_Clip, s_Count == 1 ? s_Label : $"{s_Label}, {s_Count}");
            })
            .ToList();
    }

    public string Label(string? p_Action, string? p_Attachment, string? p_Stance, string p_Name)
    {
        var s_Label = p_Action == null ? p_Name : Actions[p_Action];
        if (p_Attachment != null)
            s_Label = $"{Attachments[p_Attachment]}: {s_Label}";

        return p_Stance == null ? s_Label : $"{s_Label}, {c_Stances[p_Stance]}";
    }
}

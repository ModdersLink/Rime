using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using RimeLib.Animation.Authoring;
using RimeLib.Animation.Frostbite;

namespace RimeLib.Animation.Frostbite2_0.Authoring;

public partial class WeaponMotionBuilder
{
    /// <summary>The sounds of the markers of a motion.</summary>
    List<MotionSound> Sounds(WeaponMotion p_Motion, float p_Ticks, string? p_Unlock)
    {
        var s_Sounds = new List<MotionSound>();

        foreach (var s_Marker in p_Motion.Markers ?? [])
        {
            var s_Text = s_Marker.Name?.Trim() ?? "";
            if (!s_Text.StartsWith(MotionMarker.Sound.TrimEnd(':'), StringComparison.OrdinalIgnoreCase))
                continue;

            var s_Name = s_Text.StartsWith(MotionMarker.Sound, StringComparison.OrdinalIgnoreCase) ? s_Text[MotionMarker.Sound.Length..].Trim() : "";
            if (s_Name.Length == 0)
            {
                m_Warnings.Add($"The marker '{s_Text}' in {p_Motion.Name} plays nothing. Write '{MotionMarker.Sound} name'.");
                continue;
            }

            var s_Ticks = Ticks(s_Marker.Time);
            if (s_Ticks < 0 || s_Ticks > p_Ticks)
                throw new InvalidDataException($"Its marker '{s_Text}' is outside the motion. Move the marker.");

            if (p_Unlock == null)
                throw new InvalidDataException("It has sounds at marks, and the request does not name the unlock of the weapon.");

            var s_Event = unchecked((int)RimeLib.Frostbite.Utils.HashQuickLowerCase($"{p_Unlock}/{s_Name}"));
            s_Sounds.Add(new MotionSound(s_Name, s_Event, BeforeEnd(s_Ticks, p_Ticks) / AnimationBankWriter.TicksPerSecond));
        }

        return s_Sounds;
    }

    /// <summary>The time of a tag. A sequence can end before a tag at its very end runs.</summary>
    static float BeforeEnd(float p_Time, float p_Ticks) => MathF.Min(p_Time, p_Ticks - 1);

    /// <summary>A tag that sends the event of a sound to the entities of the soldier.</summary>
    Guid SoundTag(MotionSound p_Sound)
    {
        var s_Monitored = Record("MonitoredTag");
        s_Monitored["Time"] = (float)Ticks(p_Sound.Time);
        s_Monitored["Duration"] = 1f;

        var s_Tag = Add("FbTagAsset", $"{MotionMarker.Sound} {p_Sound.Name}");
        s_Tag["__base"] = s_Monitored;
        s_Tag["FbTagId"] = p_Sound.Event;
        return Key(s_Tag);
    }
}

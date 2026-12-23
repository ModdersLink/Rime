using System;
using System.Collections.Generic;
using System.Linq;
using RimeLib.Animation.Authoring;

namespace RimeLib.Animation.Frostbite2_0.Authoring;

/// <summary>
/// The motion of a single shot in third person. The game adds it to the pose of the soldier, does not blend when it starts or
/// ends, and plays the "cycle" motion below it when the round leaves. So the difference fades out while the game blends into
/// that motion. A shot that leaves after a delay sends the signal to fire a second time when it leaves. The game would start the
/// motion again if it could leave the motion by then.
/// </summary>
public partial class WeaponMotionBuilder
{
    /// <summary>0.1 s, three updates of a server with 30 per second. The second signal of a shot can be late by that much.</summary>
    const int c_LateSignal = 6;

    /// <summary>The time of the marker "Release" in ticks, or null without one.</summary>
    static int? ReleaseTicks(WeaponMotion p_Motion) => (p_Motion.Markers ?? [])
        .Where(p_Marker => p_Marker.Is(MotionMarker.Release))
        .Select(p_Marker => (int?)System.Math.Max(0, Ticks(p_Marker.Time))).Max();

    /// <summary>The tick after which nothing of the motion shows, when it has a marker "Release".</summary>
    static int? FadeEnd(WeaponMotion p_Motion, float p_CycleBlend) =>
        p_CycleBlend > 0 && ReleaseTicks(p_Motion) is { } s_Release ? s_Release + (int)MathF.Ceiling(p_CycleBlend) : null;

    /// <summary>
    /// The motion over the pose that it plays over in the game. With a marker "Release" the motion lasts long enough, and fades if
    /// a "cycle" motion follows.
    /// </summary>
    WeaponMotion Shot(WeaponMotion p_Motion, float[] p_Base, float p_CycleBlend)
    {
        var s_End = FadeEnd(p_Motion, p_CycleBlend);
        var s_Last = s_End ?? ReleaseTicks(p_Motion) + c_LateSignal + 1 ?? 0;
        var s_Frames = System.Math.Max(p_Motion.Frames, 1 + (int)MathF.Ceiling(s_Last * p_Motion.Rate / AnimationBankWriter.TicksPerSecond));
        var s_Samples = new List<float>();

        for (var s_Frame = 0; s_Frame < s_Frames; s_Frame++)
        {
            var s_Left = s_End - s_Frame * AnimationBankWriter.TicksPerSecond / p_Motion.Rate;
            var s_Weight = s_Left == null ? 1 : System.Math.Clamp(s_Left.Value / p_CycleBlend, 0, 1);

            for (var s_Joint = 0; s_Joint < p_Motion.Joints.Length; s_Joint++)
            {
                var s_Pose = JointTransform.FromSample(p_Base.AsSpan(s_Joint * JointTransform.SampleSize, JointTransform.SampleSize));
                var s_At = p_Motion.SampleAt(s_Joint, System.Math.Min(s_Frame, p_Motion.Frames - 1));
                var s_Own = JointTransform.FromSample(p_Motion.Samples.AsSpan(s_At, JointTransform.SampleSize));
                s_Samples.AddRange(s_Pose.Add(s_Own.Over(s_Pose), s_Weight).ToSample());
            }
        }

        return p_Motion with { Frames = s_Frames, Samples = s_Samples.ToArray(), Base = p_Base };
    }

    /// <summary>
    /// The times of a single shot. The game leaves the motion at its end, or when it has faded. An earlier time, at which the
    /// next shot can start the motion again, waits until this shot left.
    /// </summary>
    Retiming RetimeShot(WeaponMotion p_Motion, AnimationSequence p_Times, float p_Ticks, float p_Factor, float p_CycleBlend)
    {
        var s_End = System.Math.Min(FadeEnd(p_Motion, p_CycleBlend) ?? int.MaxValue, (int)p_Ticks - 1);
        var s_First = ReleaseTicks(p_Motion) + c_LateSignal ?? 0;
        var s_Leave = p_Times.Leave.Select(p_Leave => Ticks(p_Leave.Seconds)).ToHashSet();
        var s_Old = s_Leave.DefaultIfEmpty().Max();

        foreach (var s_Marker in (p_Motion.Markers ?? []).Where(p_Marker => p_Marker.Name?.Trim().StartsWith(MotionMarker.Sound, StringComparison.OrdinalIgnoreCase) == true
                     && Ticks(p_Marker.Time) > s_End))
            m_Warnings.Add($"The marker '{s_Marker.Name}' in {p_Motion.Name} plays nothing, because the game has left the motion by then.");

        return new Retiming(p_Factor, [], s_Leave.ToDictionary(p_Leave => p_Leave, p_Leave => p_Leave == s_Old ? s_End
            : System.Math.Min(s_End, System.Math.Max(s_First, (int)MathF.Round(p_Leave * p_Factor))))) { End = s_Old };
    }
}

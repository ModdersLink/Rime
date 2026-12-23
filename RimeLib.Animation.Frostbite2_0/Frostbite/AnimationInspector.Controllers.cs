using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using RimeLib.Animation;
using RimeLib.Animation.Authoring;
using RimeLib.Content.Mounting;

namespace Rimelib.Animation.Frostbite2_0.Frostbite
{
    /// <summary>
    /// A clip controller of the loaded banks, its clip, the slot names of its target and its stored keys.
    /// </summary>
    internal sealed record LoadedClip(ant.ClipControllerAsset Controller, ant.AnimationAsset Animation, List<string> Slots, ClipSamples Samples)
    {
        public float EndFrame => Controller.NumTicks * Controller.FPSScale;
    }

    /// <summary>
    /// A clip controller with its label in the lists for the author. The sequences are those that play the clip by themselves
    /// for the weapon. The masters are the sequences that give a blend array its time, when this is the first clip of the array
    /// or has no sequence of its own. The engine runs their tags and none of the tags below the array. Below is the pose, by joint, to
    /// which the game adds a clip that corrects the arms of the soldier who stands still, the motion of a single shot in third
    /// person or a movement of the soldier in first person. The motions of the author change that pose. It is null for every other clip. Played says whether the weapon can reach
    /// the clip, FirstPerson whether it does so in first person, and Action what the weapon does then. CycleBlend is only for the
    /// motion of a single shot in third person: the ticks in which the game blends into the "cycle" motion that follows, or 0.
    /// </summary>
    internal sealed record LoadedController(string Label, LoadedClip Clip, List<LoadedSequence> Sequences, List<LoadedSequence> Masters,
        bool Played, bool FirstPerson, string? Action, Dictionary<string, JointTransform>? Below, float? CycleBlend);

    public partial class AnimationInspector
    {
        /// <summary>
        /// Reads clip controllers by their node ids. The reader throws an InvalidDataException for one that is not in a loaded
        /// bank or whose clip cannot be read. Additive are the additive clips that the game can play over the weapon, such as a
        /// walk that many weapons share.
        /// </summary>
        internal static (Func<string, LoadedController> Read, IEnumerable<LoadedClip> Additive) ControllerReader(IEngineMounter p_Mounter,
            AnimationInspectionRequest p_Request, IReadOnlyList<WeaponMotion> p_Motions)
        {
            var s_Run = new Inspection(p_Mounter, p_Request);

            if (s_Run.Run(out var s_Error) is not { } s_Inspection)
                throw new InvalidDataException(s_Error);

            return (p_Id => s_Run.Controller(s_Inspection, p_Id, p_Motions), s_Run.Additive());
        }

        private sealed partial class Inspection
        {
            public LoadedController Controller(AnimationInspection p_Inspection, string p_Id, IReadOnlyList<WeaponMotion> p_Motions)
            {
                var s_Record = ClipController(p_Id);
                var s_Clip = ReadClip(s_Record);
                var s_Use = p_Inspection.Weapons.FirstOrDefault()?.Clips.FirstOrDefault(p_Clip => p_Clip.Controller == p_Id);

                return new LoadedController(Label(p_Inspection, s_Record), s_Clip, Sequences(m_Played, s_Record), Sequences(m_Masters, s_Record),
                    p_Inspection.Weapons.Count == 0 || s_Use != null, s_Use?.Views.Contains("firstPerson") == true, s_Use?.Action,
                    s_Clip.Animation.Additive ? Below(p_Inspection, s_Record, s_Use, p_Motions) : null, s_Use != null && IsSingleShot(s_Use) ? m_CycleBlend : null);
            }

            /// <summary>Only the static bank stays loaded, so a weapon can replace only its controllers.</summary>
            public IEnumerable<LoadedClip> Additive() => m_Reached
                .Where(p_Controller => p_Controller.Object.InstanceId.IsStaticReference
                                       && Single(((ant.ClipControllerAsset)p_Controller.Object).Anim)?.Object is ant.AnimationAsset { Additive: true })
                .OrderBy(p_Controller => p_Controller.Id, StringComparer.Ordinal).Select(ReadClip);

            private Record ClipController(string p_Id) => m_ById.TryGetValue(p_Id, out var s_Record) && s_Record.Object is ant.ClipControllerAsset
                ? s_Record
                : throw new InvalidDataException($"'{p_Id}' is no clip controller of the loaded banks.");

            private static string Label(AnimationInspection p_Inspection, Record p_Controller)
            {
                if (p_Inspection.Weapons.FirstOrDefault()?.Clips.FirstOrDefault(p_Clip => p_Clip.Controller == p_Controller.Id) is not { } s_Clip)
                {
                    var s_Name = p_Controller.Object.ObjectName;
                    var (s_Action, s_Attachment, s_Stance) = WeaponActions.Of(s_Name, s_Name);
                    return WeaponActions.English.Label(s_Action, s_Attachment, s_Stance, s_Name);
                }

                var s_View = s_Clip.Views.Contains("firstPerson") ? "firstPerson" : "thirdPerson";
                return WeaponActions.English.Labels(p_Inspection, s_View).First(p_Entry => p_Entry.Clip == s_Clip).Label;
            }

            private Dictionary<string, JointTransform>? Below(AnimationInspection p_Inspection, Record p_Controller, AnimationWeaponClip? p_Use,
                IReadOnlyList<WeaponMotion> p_Motions)
            {
                var s_IsMovement = p_Use != null && IsMovement(p_Controller, RecordOf(p_Use.Chooser));
                var s_View = s_IsMovement ? "firstPerson" : "thirdPerson";

                if (p_Inspection.Weapons.FirstOrDefault() is not { } s_Weapon || p_Inspection.Actors.FirstOrDefault(p_Actor => p_Actor.View == s_View)?.Actor is not { } s_Actor)
                    return null;

                var s_Rig = ReadRig(RecordOf(s_Actor));
                var s_Standing = Standing(s_Rig, s_View, s_Weapon);
                Dictionary<string, JointTransform> ByJoint(JointTransform[] p_Pose) => s_Rig.Index.ToDictionary(p_Joint => p_Joint.Key, p_Joint => p_Pose[p_Joint.Value]);

                if (s_IsMovement)
                    return ByJoint(Hold(s_Rig, s_Standing, s_Weapon, c_StandingChoosers[s_View], p_Motions));

                if (p_Use != null && IsSingleShot(p_Use))
                    return ByJoint(Hold(s_Rig, s_Standing, s_Weapon, c_StanceChoosers[p_Use.Stance!], p_Motions));

                return Single(((ant.ClipControllerAsset)p_Controller.Object).Target) == s_Standing.ArmTarget ? ByJoint(s_Standing.Below) : null;
            }
        }
    }
}

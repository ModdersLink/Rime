using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Numerics;
using RimeLib.Animation;
using RimeLib.Animation.Authoring;
using RimeLib.Animation.EA.Types;
using RimeLib.Content.Mounting;

namespace Rimelib.Animation.Frostbite2_0.Frostbite
{
    public partial class AnimationInspector
    {
        public WeaponPose? ReadWeaponPose(IEngineMounter p_Mounter, AnimationInspectionRequest p_Request, string p_View,
            IReadOnlyList<string> p_Controllers, out AnimationInspection? p_Inspection, out string? p_Error)
        {
            var s_Run = Run(p_Mounter, p_Request, out p_Error);
            p_Inspection = s_Run.Result;

            if (p_Inspection == null)
                return null;

            try
            {
                return s_Run.WeaponPose(p_Inspection, p_View, p_Controllers);
            }
            catch (InvalidDataException s_Error)
            {
                p_Error = s_Error.Message;
                return null;
            }
        }

        private sealed partial class Inspection
        {
            // The controllers that make up the pose of a soldier who stands still, in the order the layers of the view's
            // root controller apply them. The other layers change nothing while the soldier stands still at the hip.
            private static readonly Dictionary<string, string[]> c_StandingChoosers = new()
            {
                ["firstPerson"] = ["Wep_AttachmentIdlePoseNoAddonChooser"],
                ["thirdPerson"] = ["3P_Loco_StandIdleChooser", "3P_Wep_IK_StandPose_NoAddon_Chooser", "3P_Wep_WeaponAssembler_NoAddon_Chooser"],
            };

            // The same for every stance in third person. A crouching soldier has the arms of one who stands. One who crawls moves
            // all the time, so his pose is one moment of it.
            private static readonly Dictionary<string, string[]> c_StanceChoosers = new()
            {
                ["stand"] = c_StandingChoosers["thirdPerson"],
                ["crouch"] = ["3P_Loco_CrouchIdleChooser", "3P_Wep_IK_StandPose_NoAddon_Chooser", "3P_Wep_WeaponAssembler_NoAddon_Chooser"],
                ["prone"] = ["3P_Loco_ProneIdleChooser", "3P_Wep_IK_PronePose_NoAddon_Chooser", "3P_Wep_WeaponAssembler_NoAddon_Chooser"],
                ["crawl"] = ["3P_Loco_CrawlFwdChooser", "3P_Wep_IK_CrawlPose_NoAddon_Chooser", "3P_Wep_WeaponAssembler_NoAddon_Chooser"],
            };

            private static readonly Dictionary<string, string> c_ClipTargets = new()
            {
                ["firstPerson"] = "1P_Upperbody_DOF",
                ["thirdPerson"] = "UpperBodyFullWeaponParts",
            };

            private sealed record Rig(List<AnimationJoint> Joints, Dictionary<string, int> Index);

            /// <summary>
            /// The pose of the soldier in a stance. In third person a clip that corrects the arms for the weapon is part of it. The
            /// clips for the other stances and for sprinting have the same target and play in its place, so the pose below them is
            /// <see cref="Below"/>, the one without a correction.
            /// </summary>
            private sealed record StandingPose(JointTransform[] Pose, JointTransform[] Below, Record? ArmTarget)
            {
                /// <summary>The pose that an additive clip adds to.</summary>
                public JointTransform[] Under(Record? p_Target) => p_Target != null && p_Target == ArmTarget ? Below : Pose;
            }

            private StandingPose Standing(Rig p_Rig, string p_View, AnimationWeapon p_Weapon) => Pose(p_Rig, c_StandingChoosers[p_View], p_Weapon);

            private StandingPose Pose(Rig p_Rig, string[] p_Choosers, AnimationWeapon p_Weapon)
            {
                var s_Pose = Transforms(p_Rig);
                var s_Below = Transforms(p_Rig);
                var s_Choices = Choices(p_Weapon);
                Record? s_ArmTarget = null;

                foreach (var s_Chooser in p_Choosers)
                {
                    var s_Clip = ReadClip(ChosenClip(s_Chooser, s_Choices));
                    Apply(p_Rig, s_Pose, s_Clip, s_Clip.EndFrame);

                    if (s_Clip.Animation.Additive)
                        s_ArmTarget = Single(s_Clip.Controller.Target);
                    else
                        Apply(p_Rig, s_Below, s_Clip, s_Clip.EndFrame);
                }

                return new StandingPose(s_Pose, s_Below, s_ArmTarget);
            }

            private bool IsSingleShot(AnimationWeaponClip p_Clip) => RecordOf(p_Clip.Chooser).Object is ant.ContextDatabaseAsset;

            /// <summary>
            /// The pose of a soldier who holds the weapon, to which the game adds the motion of a single shot in third person and the
            /// soldier's movement in first person. A motion of the author takes the place of the game's clip, as it does in the game.
            /// </summary>
            private JointTransform[] Hold(Rig p_Rig, StandingPose p_Standing, AnimationWeapon p_Weapon, string[] p_Choosers, IReadOnlyList<WeaponMotion> p_Motions)
            {
                var s_Pose = Transforms(p_Rig);
                var s_Choices = Choices(p_Weapon);

                foreach (var s_Chooser in p_Choosers)
                {
                    var s_Controller = ChosenClip(s_Chooser, s_Choices);
                    var s_Clip = ReadClip(s_Controller);
                    var s_Before = (JointTransform[])s_Pose.Clone();
                    Apply(p_Rig, s_Pose, s_Clip, s_Clip.EndFrame);

                    if (p_Motions.Where(p_Motion => p_Motion.Controller == s_Controller.Id).MaxBy(p_Motion => p_Motion.Rounds ?? 0) is not { } s_Own)
                        continue;

                    foreach (var s_Joint in JointsOf(p_Rig, s_Clip.Slots).Intersect(s_Own.Joints))
                    {
                        var i = p_Rig.Index[s_Joint];
                        var s_Value = JointTransform.FromSample(s_Own.Samples.AsSpan(
                            s_Own.SampleAt(Array.IndexOf(s_Own.Joints, s_Joint), s_Own.Frames - 1), JointTransform.SampleSize));
                        s_Pose[i] = s_Clip.Animation.Additive ? s_Before[i].Add(s_Value.Over(p_Standing.Below[i])) : s_Value;
                    }
                }

                return s_Pose;
            }

            public WeaponPose WeaponPose(AnimationInspection p_Inspection, string p_View, IReadOnlyList<string> p_Controllers)
            {
                if (!c_StandingChoosers.ContainsKey(p_View))
                    throw new InvalidDataException($"'{p_View}' is not firstPerson or thirdPerson.");

                if (p_Inspection.Weapons.FirstOrDefault() is not { } s_Weapon)
                    throw new InvalidDataException($"'{m_Request.Subject}' selects no weapon animations.");

                if (p_Inspection.Actors.FirstOrDefault(p_Actor => p_Actor.View == p_View)?.Actor is not { } s_Actor)
                    throw new InvalidDataException($"The character has no {p_View} actor.");

                var s_Rig = ReadRig(RecordOf(s_Actor));
                var s_Standing = Standing(s_Rig, p_View, s_Weapon);
                var s_Joints = s_Rig.Joints.Select((p_Joint, i) => p_Joint with { Pose = s_Standing.Pose[i] }).ToList();
                var s_Target = m_ById.Values.FirstOrDefault(p_Record => p_Record.Object is ant.LayoutHierarchyAsset && p_Record.Object.ObjectName == c_ClipTargets[p_View])
                    ?? throw new InvalidDataException($"The animation banks have no layout '{c_ClipTargets[p_View]}'.");

                var s_Clips = p_Controllers.Select(p_Id =>
                {
                    var s_Controller = ClipController(p_Id);
                    var s_Use = s_Weapon.Clips.FirstOrDefault(p_Clip => p_Clip.Controller == p_Id);
                    var s_Under = s_Use != null && IsSingleShot(s_Use)
                        ? Pose(s_Rig, c_StanceChoosers[s_Use.Stance!], s_Weapon).Pose
                        : s_Standing.Under(Single(((ant.ClipControllerAsset)s_Controller.Object).Target));
                    var s_IsMovement = s_Use != null && IsMovement(s_Controller, RecordOf(s_Use.Chooser));
                    return JointClip(s_Rig, s_Under, s_Controller, s_IsMovement ? FreeHand(s_Rig, s_Under, s_Controller, s_Weapon) : null);
                }).ToList();
                return new WeaponPose(s_Joints, JointsOf(s_Rig, ClipSampler.Slots(Layouts(s_Target))), s_Clips)
                {
                    Stances = p_View == "thirdPerson" && p_Controllers.Count == 0 ? Stances(s_Rig, s_Weapon) : null,
                    StanceClips = s_Standing.ArmTarget == null ? [] : s_Weapon.Clips.Where(p_Clip => p_Clip.Stance != null
                        && Single(((ant.ClipControllerAsset)RecordOf(p_Clip.Controller).Object).Target) == s_Standing.ArmTarget).Select(p_Clip => p_Clip.Controller).ToHashSet(),
                    AimedCamera = p_View == "firstPerson" && p_Controllers.Count == 0 ? AimedCamera(s_Rig, s_Standing.Pose, s_Weapon) : null
                };
            }

            private JointTransform? AimedCamera(Rig p_Rig, JointTransform[] p_Hold, AnimationWeapon p_Weapon)
            {
                if (p_Weapon.Clips.FirstOrDefault(p_Clip => p_Clip.Action == "aim" && p_Clip.Attachment == null) is not { } s_Aim)
                    return null;

                var s_Clip = ReadClip(ClipController(s_Aim.Controller));
                var s_Pose = (JointTransform[])p_Hold.Clone();
                Apply(p_Rig, s_Pose, s_Clip, s_Clip.EndFrame);

                var s_Camera = InModel("CameraJoint");
                var s_Weapon = InModel("Wep_Root");
                var s_ToWeapon = Quaternion.Conjugate(s_Weapon.Rotation);
                return new JointTransform(s_ToWeapon * s_Camera.Rotation, Vector3.Transform(s_Camera.Translation - s_Weapon.Translation, s_ToWeapon), Vector3.One);

                JointTransform InModel(string p_Joint)
                {
                    var s_Result = new JointTransform(Quaternion.Identity, Vector3.Zero, Vector3.One);

                    for (var i = p_Rig.Index[p_Joint]; i >= 0; i = p_Rig.Joints[i].Parent)
                    {
                        s_Result = new JointTransform(s_Pose[i].Rotation * s_Result.Rotation,
                            s_Pose[i].Translation + Vector3.Transform(s_Result.Translation, s_Pose[i].Rotation), Vector3.One);
                    }

                    return s_Result;
                }
            }

            /// <summary>The poses of the stances that the weapon has. Some equipment has no motion for a soldier who crawls.</summary>
            private Dictionary<string, StancePose> Stances(Rig p_Rig, AnimationWeapon p_Weapon)
            {
                var s_Choices = Choices(p_Weapon);

                return c_StanceChoosers.Where(p_Stance => p_Stance.Value.All(p_Chooser => FindClip(p_Chooser, s_Choices) != null))
                    .ToDictionary(p_Stance => p_Stance.Key, p_Stance =>
                    {
                        var s_Pose = Pose(p_Rig, p_Stance.Value, p_Weapon);
                        return new StancePose(s_Pose.Below, s_Pose.Pose);
                    });
            }

            /// <summary>
            /// The pose below a movement in first person, by its frame. The game lays the pose of the weapon over the idle of the
            /// rifle through a mask, and a signal of the movement picks the mask: while the left hand is on the ground or on a
            /// wall, it comes from the rifle. Null when the pose of the weapon counts for both hands all the time.
            /// </summary>
            private Func<int, JointTransform[]>? FreeHand(Rig p_Rig, JointTransform[] p_Hold, Record p_Movement, AnimationWeapon p_Weapon)
            {
                if (Sequences(m_Played, p_Movement).FirstOrDefault(p_Sequence => p_Sequence.FreeHands.Count > 0) is not { } s_Sequence
                    || HandMasks(p_Movement) is not var (s_Layers, s_Masks)
                    || Single(s_Layers.ControllerAssets[0])?.Object is not ant.IndexChooserControllerAsset s_Chooser)
                    return null;

                var s_Rifle = ReadClip(ChosenClip(s_Chooser.ObjectName, Choices(p_Weapon)));
                var s_Idle = Transforms(p_Rig);
                Apply(p_Rig, s_Idle, s_Rifle, s_Rifle.EndFrame);
                var s_TicksPerFrame = 1 / ((ant.ClipControllerAsset)p_Movement.Object).FPSScale;
                var s_Weights = s_Masks.Masks.Select(p_Mask => MaskWeights((ant.BlendMaskListAsset)Single(p_Mask)!.Object)).ToList();
                var s_Tags = m_ById.Values.Where(p_Record => p_Record.Object is ant.FloatGameStateTag && s_Sequence.FreeHands.Contains(p_Record.Stored)).Select(p_Record => (ant.FloatGameStateTag)p_Record.Object).OrderBy(p_Tag => p_Tag.Time).ToList();

                return p_Frame =>
                {
                    var s_Signal = s_Sequence.Defaults[s_Sequence.FreeHands[0]];

                    foreach (var s_Tag in s_Tags.Where(p_Tag => p_Tag.Time <= p_Frame * s_TicksPerFrame))
                        s_Signal = SignalCurve.At(s_Tag, p_Frame * s_TicksPerFrame);

                    var s_Next = s_Masks.Values.FindIndex(p_Value => p_Value >= s_Signal) is >= 0 and var s_Found ? s_Found : s_Masks.Values.Count - 1;
                    var s_Last = System.Math.Max(s_Next - 1, 0);
                    var s_Part = s_Next == s_Last ? 0 : System.Math.Clamp((s_Signal - s_Masks.Values[s_Last]) / (s_Masks.Values[s_Next] - s_Masks.Values[s_Last]), 0f, 1f);
                    var s_Pose = (JointTransform[])s_Idle.Clone();

                    foreach (var (s_Slot, s_To) in s_Weights[s_Next])
                    {
                        if (!p_Rig.Index.TryGetValue(s_Slot.Joint, out var i))
                            continue;

                        var s_Weight = s_Weights[s_Last].GetValueOrDefault(s_Slot) * (1 - s_Part) + s_To * s_Part;
                        s_Pose[i] = With(s_Pose[i], s_Slot.Kind, s_Slot.Kind == ClipChannelKind.Rotation
                            ? Quaternion.Slerp(s_Idle[i].Rotation, p_Hold[i].Rotation, s_Weight).AsVector4()
                            : Vector4.Lerp(Value(s_Idle[i], s_Slot.Kind), Value(p_Hold[i], s_Slot.Kind), s_Weight));
                    }

                    return s_Pose;
                };
            }

            /// <summary>The nearest layers in which a movement plays, when a signal picks the mask of the weapon's pose there.</summary>
            private (ant.LayersControllerAsset Layers, ant.BlendMaskArrayControllerAsset Masks)? HandMasks(Record p_Movement)
            {
                var s_Seen = new HashSet<Record> { p_Movement };
                var s_Queue = new Queue<Record>(s_Seen);

                while (s_Queue.TryDequeue(out var s_Record))
                {
                    if (s_Record.Object is ant.LayersControllerAsset s_Layers)
                    {
                        if (s_Layers.BlendMaskControllers.Select(p_Mask => Single(p_Mask) is { } s_Mask ? FirstOpen(s_Mask) : null)
                                .Select(p_Mask => p_Mask?.Object).OfType<ant.BlendMaskArrayControllerAsset>()
                                .FirstOrDefault(p_Mask => Single(p_Mask.ValueAsset)?.Object is ant.FloatAsset { ObjectName: c_HandSignal }) is { } s_Masks)
                            return (s_Layers, s_Masks);

                        continue;
                    }

                    foreach (var (s_User, _) in m_Users.GetValueOrDefault(s_Record.Key) ?? [])
                    {
                        if (s_Seen.Add(s_User))
                            s_Queue.Enqueue(s_User);
                    }
                }

                return null;
            }

            /// <summary>What a chooser takes without a condition, or the record itself. "Vault, up" has one mask for both hands before those with the signal.</summary>
            private Record? FirstOpen(Record p_Mask)
            {
                if (p_Mask.Object is not ant.BlendMaskChooserControllerAsset s_Chooser)
                    return p_Mask;

                return s_Chooser.EntryAssetList.Select(p_Entry => Single(p_Entry)?.Object).OfType<ant.SignalChooserEntryAsset>()
                    .FirstOrDefault(p_Entry => p_Entry.TrueSignals.Count == 0 && p_Entry.FalseSignals.Count == 0) is { } s_Open ? Single(s_Open.ControllerAsset) : null;
            }

            /// <summary>How much of a layer a mask lets through, by channel.</summary>
            private Dictionary<(string Joint, ClipChannelKind Kind), float> MaskWeights(ant.BlendMaskListAsset p_Mask)
            {
                var s_Weights = new Dictionary<(string, ClipChannelKind), float>();

                foreach (var (s_Layout, s_Default) in p_Mask.DefaultDofSetKeys.Zip(p_Mask.DefaultValues))
                {
                    if (Single(s_Layout)?.Object is ant.LayoutAsset s_Part)
                        Add(s_Part, _ => s_Default);
                }

                foreach (var s_Mask in p_Mask.MaskKeys.Select(p_Key => Single(p_Key)?.Object).OfType<ant.BlendMaskAsset>())
                {
                    if (Single(s_Mask.DofSetKey)?.Object is ant.LayoutAsset s_Part)
                        Add(s_Part, i => i < s_Mask.Values.Count ? s_Mask.Values[i] : 0f);
                }

                return s_Weights;

                void Add(ant.LayoutAsset p_Layout, Func<int, float> p_Value)
                {
                    foreach (var (s_Slot, i) in ClipSampler.Slots([p_Layout]).Select((p_Name, p_Index) => (ClipSampler.Channel(p_Name), p_Index)))
                        s_Weights[(s_Slot.Joint, s_Slot.Kind)] = p_Value(i);
                }
            }

            private JointClip JointClip(Rig p_Rig, JointTransform[] p_Under, Record p_Controller, Func<int, JointTransform[]>? p_Below)
            {
                var s_Clip = ReadClip(p_Controller);
                var s_Joints = JointsOf(p_Rig, s_Clip.Slots);
                var s_Last = (int)MathF.Round(s_Clip.EndFrame);
                var s_Frames = new JointTransform[s_Last + 1][];
                // The game holds the end of a clip that lasts one tick. The one that lowers the weapon starts with an empty frame.
                var s_IsPose = s_Clip.Controller.NumTicks <= 1;

                for (var s_Frame = 0; s_Frame <= s_Last; ++s_Frame)
                {
                    var s_Pose = p_Below?.Invoke(s_Frame) ?? (JointTransform[])p_Under.Clone();
                    Apply(p_Rig, s_Pose, s_Clip, s_IsPose ? s_Last : s_Frame);
                    s_Frames[s_Frame] = s_Joints.Select(p_Joint => s_Pose[p_Rig.Index[p_Joint]]).ToArray();
                }

                var s_Base = s_Clip.Animation.Additive ? s_Joints.Select(p_Joint => p_Under[p_Rig.Index[p_Joint]]).ToArray() : null;
                return new JointClip(p_Controller.Id, c_TicksPerSecond * s_Clip.Controller.FPSScale, s_Joints, s_Frames, s_Base);
            }

            private LoadedClip ReadClip(Record p_Controller)
            {
                var s_Controller = (ant.ClipControllerAsset)p_Controller.Object;

                if (Single(s_Controller.Anim)?.Object is not ant.AnimationAsset s_Animation || Single(s_Controller.Target) is not { } s_Target
                    || Single(s_Animation.ChannelToDofAsset)?.Object is not ant.ChannelToDofAsset s_Map)
                    throw new InvalidDataException($"The clip of {p_Controller.Id} {s_Controller.ObjectName} is in no loaded bank.");

                var s_Slots = ClipSampler.Slots(Layouts(s_Target));
                return new LoadedClip(s_Controller, s_Animation, s_Slots, ClipSampler.Read(s_Animation, s_Map, s_Slots));
            }

            private List<ant.LayoutAsset> Layouts(Record p_Target) =>
                ((ant.LayoutHierarchyAsset)p_Target.Object).LayoutAssets
                .Select(p_Layout => Single(p_Layout)?.Object as ant.LayoutAsset ?? throw new InvalidDataException($"A layout of {p_Target.Id} is in no loaded bank."))
                .ToList();

            private static List<string> JointsOf(Rig p_Rig, List<string> p_Slots) =>
                p_Slots.Select(ClipSampler.Channel)
                    .Where(p_Channel => p_Channel.Kind != ClipChannelKind.Float && p_Rig.Index.ContainsKey(p_Channel.Joint))
                    .Select(p_Channel => p_Channel.Joint)
                    .Distinct()
                    .ToList();

            /// <summary>
            /// Writes a clip's frame into a pose as its clip node does: a slot of the target without a channel takes the rig's
            /// default, and an additive clip adds to the pose below it.
            /// </summary>
            private static void Apply(Rig p_Rig, JointTransform[] p_Pose, LoadedClip p_Clip, float p_Frame)
            {
                if (!p_Clip.Animation.Additive)
                {
                    foreach (var s_Slot in p_Clip.Slots.Select(ClipSampler.Channel))
                    {
                        if (p_Rig.Index.TryGetValue(s_Slot.Joint, out var i))
                            p_Pose[i] = With(p_Pose[i], s_Slot.Kind, Value(p_Rig.Joints[i].Pose, s_Slot.Kind));
                    }
                }

                var s_Values = ClipSampler.At(p_Clip.Samples, p_Frame + p_Clip.Animation.TrimOffset);

                for (var c = 0; c < s_Values.Length; ++c)
                {
                    var (s_Joint, s_Kind) = p_Clip.Samples.Channels[c];

                    if (!p_Rig.Index.TryGetValue(s_Joint, out var i))
                        continue;

                    var s_Value = s_Values[c];

                    if (p_Clip.Animation.Additive)
                    {
                        s_Value = s_Kind == ClipChannelKind.Rotation
                            ? (p_Pose[i].Rotation * new Quaternion(s_Value.X, s_Value.Y, s_Value.Z, s_Value.W)).AsVector4()
                            : Value(p_Pose[i], s_Kind) + s_Value;
                    }

                    p_Pose[i] = With(p_Pose[i], s_Kind, s_Value);
                }
            }

            private static Vector4 Value(JointTransform p_Pose, ClipChannelKind p_Kind) => p_Kind switch
            {
                ClipChannelKind.Rotation => p_Pose.Rotation.AsVector4(),
                ClipChannelKind.Translation => new Vector4(p_Pose.Translation, 0),
                ClipChannelKind.Scale => new Vector4(p_Pose.Scale, 0),
                _ => default,
            };

            private static JointTransform With(JointTransform p_Pose, ClipChannelKind p_Kind, Vector4 p_Value) => p_Kind switch
            {
                ClipChannelKind.Rotation => p_Pose with { Rotation = Quaternion.Normalize(p_Value.AsQuaternion()) },
                ClipChannelKind.Translation => p_Pose with { Translation = p_Value.AsVector3() },
                ClipChannelKind.Scale => p_Pose with { Scale = p_Value.AsVector3() },
                _ => p_Pose,
            };

            private static JointTransform[] Transforms(Rig p_Rig) => p_Rig.Joints.Select(p_Joint => p_Joint.Pose).ToArray();

            /// <summary>The joints of an actor's rig, with the default pose of the rig.</summary>
            private Rig ReadRig(Record p_Actor)
            {
                var s_Record = Reachable<ant.RigAsset>(p_Actor) ?? throw new InvalidDataException($"The rig of actor {p_Actor.Id} is in no loaded bank.");
                var s_Asset = (ant.RigAsset)s_Record.Object;

                if (Single(s_Asset.Skeleton)?.Object is not ant.SkeletonAsset s_Skeleton)
                    throw new InvalidDataException($"The skeleton of rig {s_Record.Id} is in no loaded bank.");

                var s_Index = new Dictionary<string, int>();
                var s_Poses = Enumerable.Repeat(new JointTransform(Quaternion.Identity, Vector3.Zero, Vector3.One), s_Skeleton.Joints.Count).ToArray();

                for (var i = 0; i < s_Skeleton.Joints.Count; ++i)
                    s_Index[s_Skeleton.Joints[i].JointName] = i;

                var s_Values = s_Asset.DefaultVector4Values.Select(p_Value => (p_Value.DofName, p_Value.Value))
                    .Concat(s_Asset.DefaultVector3Values.Select(p_Value => (p_Value.DofName, (AntVector4)p_Value.Value)));

                foreach (var (s_Name, s_Value) in s_Values)
                {
                    // A default is named after its layout as well: "LeftArm.LeftForeArm.q".
                    var s_Channel = ClipSampler.Channel(s_Name[(s_Name.IndexOf('.') + 1)..]);

                    if (s_Index.TryGetValue(s_Channel.Joint, out var i))
                        s_Poses[i] = With(s_Poses[i], s_Channel.Kind, new Vector4(s_Value.X, s_Value.Y, s_Value.Z, s_Value.W));
                }

                return new Rig(s_Skeleton.Joints.Select((p_Joint, i) => new AnimationJoint(p_Joint.JointName, p_Joint.ParentIndex, s_Poses[i])).ToList(), s_Index);
            }

            /// <summary>The clip controller that a chooser plays for the weapon.</summary>
            private Record ChosenClip(string p_Chooser, Dictionary<uint, int> p_Choices) => FindClip(p_Chooser, p_Choices)
                ?? throw new InvalidDataException($"The chooser '{p_Chooser}' has no clip for this weapon.");

            private Record? FindClip(string p_Chooser, Dictionary<uint, int> p_Choices)
            {
                foreach (var s_Record in m_ById.Values)
                {
                    if (s_Record.Object is ant.IndexChooserControllerAsset s_Chooser && s_Chooser.ObjectName == p_Chooser
                        && TryChoose(s_Chooser, p_Choices, out var s_Branch) && s_Branch != null
                        && Reachable<ant.ClipControllerAsset>(s_Branch) is { } s_Clip)
                        return s_Clip;
                }

                return null;
            }

            /// <summary>The nearest record of a type that a record is or refers to.</summary>
            private Record? Reachable<T>(Record p_Record) where T : AntObject
            {
                var s_Seen = new HashSet<Record> { p_Record };
                var s_Queue = new Queue<Record>(s_Seen);

                while (s_Queue.TryDequeue(out var s_Record))
                {
                    if (s_Record.Object is T)
                        return s_Record;

                    foreach (var s_Import in s_Record.Imports)
                    {
                        if (Targets(s_Import) is [var s_Target] && s_Seen.Add(s_Target))
                            s_Queue.Enqueue(s_Target);
                    }
                }

                return null;
            }
        }
    }
}

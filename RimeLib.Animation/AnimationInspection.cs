using System.Collections.Generic;
using RimeLib.Content.Mounting;
using RimeLib.Frostbite;

namespace RimeLib.Animation
{
    /// <summary>
    /// What to inspect: the level that configures the animation projects, the partition to start from, how far to
    /// follow references and users, and further packages whose records to list, such as a bundle package the
    /// subject does not name. With the game configuration the game loaded, the inspection first mounts the bundles
    /// the game would load for the subject and packages. Without it, it reads only what is already mounted. With a
    /// character partition, the inspection also finds the character's view animatables and tells which of them each
    /// weapon clip binds to.
    /// </summary>
    public sealed record AnimationInspectionRequest(string Level, string Subject, int Depth = 2, List<string>? Packages = null,
        string? Configuration = null, string? Character = null);

    /// <summary>
    /// The animation data a partition refers to, read from the mounted game. Everything here is static data. It lists
    /// candidates and their users and never says which branch the game takes at runtime. <see cref="WeaponWords"/> is there
    /// when the subject selects a weapon.
    /// </summary>
    public sealed record AnimationInspection(
        AnimationInspectionRequest Request,
        List<AnimationProject> Projects,
        List<AnimationPackage> Packages,
        List<AnimationReference> References,
        SortedDictionary<string, AnimationNode> Nodes,
        List<AnimationActor> Actors,
        List<AnimationWeapon> Weapons,
        WeaponWords? WeaponWords,
        List<string> Notes);

    /// <summary>
    /// An animatable component of the character that the character entity registers for a view, firstPerson or
    /// thirdPerson. <see cref="Instance"/> is the AntAnimatableComponentData, <see cref="Actor"/> and <see cref="Root"/>
    /// the nodes of its actor and root controller, null when they do not resolve.
    /// </summary>
    public sealed record AnimationActor(string View, string Instance, int AssetId, string? Actor, string? Root);

    /// <summary>
    /// A WeaponAsset the subject selects, with the packed id of the first subject reference that resolves to it, the
    /// enumerator values the game writes for it to the specific weapon and weapon class game states, and the clip
    /// controllers the character's view roots reach through the weapon's branch of the specific weapon choosers.
    /// </summary>
    public sealed record AnimationWeapon(string Node, int? AssetId, int? Value, int? ClassValue, List<AnimationWeaponClip> Clips);

    /// <summary>
    /// A clip controller of a weapon. <see cref="AssetId"/> is the packed id AnimationManager resolves to it, null when
    /// no id provably does, or when it only adds to a pose that nothing gives. <see cref="Chooser"/> is the specific weapon chooser it was found under. <see cref="Views"/>
    /// lists the views whose root controller reaches it. <see cref="Layers"/> lists the layers it plays in, of the
    /// outermost layers controller on each path from a view's root controller. <see cref="Action"/> is what the weapon does
    /// in the clip, such as reload, <see cref="Attachment"/> the attachment it is for and <see cref="Stance"/> stand, crouch,
    /// prone or crawl. They come from the names of the records and are null when a name does not tell.
    /// <see cref="Sequences"/> lists the sequences that time the clip. <see cref="AddedIn"/> is the packed id of the
    /// layers controller that adds an additive clip to a pose of the weapon and does not choose between clips. It is null
    /// for every other clip.
    /// </summary>
    public sealed record AnimationWeaponClip(string Controller, int? AssetId, string Chooser, float Seconds, List<string> Views, List<AnimationClipLayer> Layers,
        string? Action, string? Attachment, string? Stance, List<AnimationSequence> Sequences, int? AddedIn = null);

    /// <summary>
    /// A sequence that times a clip. Its length and its branch times do not depend on the clip. All times are seconds
    /// of the clip. The sequence plays at most <see cref="Start"/> to <see cref="End"/>. A state transition of a branch
    /// in <see cref="Enter"/> starts the sequence at that time, any other transition at its start. A transition of a
    /// branch in <see cref="Leave"/> can leave the sequence in that window. <see cref="AimFrom"/> is the time from which
    /// a soldier whom other players see aims again. It is null when the sequence does not turn the aim down.
    /// <see cref="AssetId"/> is the packed id AnimationManager resolves to the sequence. It is null when no id provably does, for
    /// a sequence that only times the clip and for the times of a new motion.
    /// </summary>
    public sealed record AnimationSequence(string Id, float Start, float End, List<AnimationBranch> Enter, List<AnimationBranch> Leave, float? AimFrom = null,
        int? AssetId = null);

    /// <summary>
    /// A branch of a sequence, such as FireBranch_1P. <see cref="Length"/> is 0 for a point in time. <see cref="Into"/> is
    /// the time at which a transition of a leaving branch enters the same sequence again, null when none does. It is
    /// before <see cref="Seconds"/> for a part that repeats.
    /// </summary>
    public sealed record AnimationBranch(string Name, float Seconds, float Length, float? Into = null);

    /// <summary>
    /// A layer that plays a weapon clip: <see cref="Index"/> into the ControllerAssets of the layers controller
    /// <see cref="Layers"/>, whose node is <see cref="Node"/>. <see cref="LayersAssetId"/> is the packed id of the layers
    /// controller, null when no id provably resolves to it.
    /// </summary>
    public sealed record AnimationClipLayer(string View, string Layers, int? LayersAssetId, int Index, string Node);

    /// <summary>A project of the level. <see cref="Active"/> is false for a project that a later entry with the same id replaces.</summary>
    public sealed record AnimationProject(int ProjectId, string Partition, string Name, int SceneOpAssetId, int Slots, bool Active);

    /// <summary>
    /// A package slot of a project that this inspection needed. <see cref="OrdinalLimit"/> is the number of leading
    /// records whose registration ordinal equals their stream index, null when the bank did not load.
    /// </summary>
    public sealed record AnimationPackage(
        int ProjectId,
        int Slot,
        string Name,
        string PackagingType,
        bool PartitionFound,
        string? Source,
        bool Loaded,
        string? Error,
        bool StaticBank,
        int Objects,
        int? OrdinalLimit,
        string? OrdinalNote,
        List<string> Contents);

    /// <summary>
    /// One animation reference held by the subject partition: a packed asset id, an enumeration or a package.
    /// <see cref="Kind"/> is antRef, antEnumeration, noEnumeration, package or bundlePackage. A bundlePackage only
    /// loads with a bundle of the level. Its bank is loaded for key lookups and its records are not listed.
    /// </summary>
    public sealed record AnimationReference(
        string Instance,
        string InstanceType,
        string Path,
        string Kind,
        int? AssetId,
        int? ProjectId,
        int? Slot,
        int? Index,
        int? EnumerationValue,
        string? Enumerator,
        string? Package,
        List<AnimationOwner> Owners,
        AnimationResolution Resolution);

    /// <summary>An instance of the subject that points at the instance holding a reference.</summary>
    public sealed record AnimationOwner(string Instance, string InstanceType, string Path);

    /// <summary>
    /// How a reference resolved. <see cref="Status"/> is resolved, null, reserved, ambiguous or unresolved.
    /// <see cref="Via"/> is ordinal, staticKey or bundleKey. <see cref="Nodes"/> holds the target, or every
    /// candidate when the result is ambiguous.
    /// </summary>
    public sealed record AnimationResolution(string Status, string? Via, string? Reason, List<string> Nodes);

    /// <summary>
    /// A record of a loaded bank, identified by project, slot and stream index together. The key is the full
    /// 16-byte object key as hex. Names can repeat and are never used to identify a record. <see cref="Users"/> is
    /// filled only where the inspection followed users; <see cref="UserCount"/> counts them in all loaded banks.
    /// </summary>
    public sealed record AnimationNode(
        int ProjectId,
        int Slot,
        string Package,
        int Index,
        string Key,
        string Type,
        string? Name,
        AnimationClip? Clip,
        List<AnimationLink> Refs,
        int UserCount,
        List<AnimationLink> Users);

    /// <summary>
    /// A reference from one record to another by key. In <see cref="AnimationNode.Refs"/> the field is the owner's field,
    /// <see cref="Expects"/> the type the field declares and the resolution its target. In <see cref="AnimationNode.Users"/>
    /// the field is the user's field and the resolution names the user. <see cref="Type"/> and <see cref="Name"/>
    /// describe the record at the other end when there is exactly one. Key-only imports do not prove the runtime
    /// target or its interface.
    /// </summary>
    public sealed record AnimationLink(string Field, string Key, string? Expects, string? Type, string? Name, AnimationResolution Resolution);

    /// <summary>
    /// A clip's header and whether Rime can read its payload. <see cref="Payload"/> is decoded, or failed with the
    /// reason in <see cref="PayloadDetail"/>. <see cref="Frames"/> counts the keys, or the frames of a Curve clip.
    /// </summary>
    public sealed record AnimationClip(
        string Codec,
        uint AnimId,
        ushort EndFrame,
        float TrimOffset,
        bool Additive,
        bool? Cycle,
        string Payload,
        string? PayloadDetail,
        int? Frames);

    /// <summary>Inspects the animation projects, packages and references of the mounted game.</summary>
    public interface IAnimationInspector : IEngineInterface
    {
        /// <summary>The inspection, or null with the reason when the level or subject cannot be read.</summary>
        AnimationInspection? Inspect(IEngineMounter p_Mounter, AnimationInspectionRequest p_Request, out string? p_Error);

        /// <summary>
        /// Inspects a weapon of the request's character and reads how the soldier of <paramref name="p_View"/> holds it,
        /// with the clips of the given clip controller nodes.
        /// </summary>
        WeaponPose? ReadWeaponPose(IEngineMounter p_Mounter, AnimationInspectionRequest p_Request, string p_View,
            IReadOnlyList<string> p_Controllers, out AnimationInspection? p_Inspection, out string? p_Error);
    }
}

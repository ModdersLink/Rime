using RimeLib.Animation;
using RimeLib.Content.Mounting;
using RimeLib.Frostbite;

namespace RimeLib.Toolkit.Authoring;

/// <summary>
/// The soldier and the weapon to export for an artist: the level and game configuration that provide them, the
/// partition of the SoldierWeaponBlueprint and the view (firstPerson or thirdPerson). <see cref="Clips"/> names clip
/// controllers to export the motions of, in place of the model.
/// </summary>
public sealed record WeaponReferenceRequest(string Level, string Subject, string View, string? Configuration = null,
    string Character = "characters/soldiers/mpsoldier", List<string>? Clips = null);

/// <summary>
/// The soldier and the weapon. <see cref="Model"/> is a glb with one skeleton that poses the soldier standing still
/// with the weapon at the hip. The rest pose of the weapon's joints is the weapon's own space at the origin.
/// <see cref="ClipJoints"/> lists the joints that a new motion of this view has to provide, and <see cref="Clips"/> all
/// motions the game plays for the weapon in this view. <see cref="WeaponWords"/> has the words of their labels.
/// <see cref="Stances"/> is there in third person together with the model. <see cref="Version"/> is <see cref="CurrentVersion"/>.
/// </summary>
public sealed record WeaponReference(int Version, string Weapon, string View, WeaponReferenceCamera Camera, List<string> ClipJoints,
    List<WeaponReferenceClip> Clips, WeaponWords WeaponWords, List<string> Notes, byte[]? Model, WeaponReferenceStances? Stances)
{
    /// <summary>
    /// Raise it with VERSION of the Blender add-on and WeaponReceive.VERSION of MapEditor when what they send to each other for a
    /// weapon or a vehicle changes: this report, <see cref="VehicleReference"/>, or the models and motions that
    /// <see cref="AssetBuild"/> reads.
    /// </summary>
    public const int CurrentVersion = 1;
}

/// <summary>
/// The poses of a soldier by his stance: stand, crouch, prone and crawl. A pose has one sample for each of
/// <see cref="Joints"/>, as in <see cref="WeaponReferenceMotion"/>.
/// </summary>
public sealed record WeaponReferenceStances(List<string> Joints, Dictionary<string, WeaponReferenceStance> Poses);

/// <summary>
/// <see cref="Ready"/> is the pose with the weapon as the game shows it. <see cref="Below"/> is the same without the game's
/// motion that holds the weapon. The game shows another motion in its place as: turn = below * inverse(below of stand) *
/// turn of the motion, place = below - below of stand + place of the motion.
/// </summary>
public sealed record WeaponReferenceStance(List<float> Below, List<float> Ready);

/// <summary>
/// The camera of a view: the joint it follows and its vertical field of view in degrees at the hip and aimed.
/// <see cref="Aimed"/> is in first person the sample of the joint in the space of Wep_Root while the player aims with the iron sights.
/// </summary>
public sealed record WeaponReferenceCamera(string Joint, float FieldOfView, float AimedFieldOfView, float[]? Aimed);

/// <summary>
/// A motion of the weapon. <see cref="Label"/> is what to call it in a list, <see cref="Name"/> what the game calls it.
/// <see cref="Action"/>, <see cref="Attachment"/> and <see cref="Sequences"/> are those of
/// <see cref="AnimationWeaponClip"/>. <see cref="Motion"/> is there when the request names its controller.
/// <see cref="Stance"/> is the stance of the soldier who plays it, and <see cref="AddsToStance"/> says that the game adds it
/// to the pose of that stance, as <see cref="WeaponReferenceStance"/> describes.
/// </summary>
public sealed record WeaponReferenceClip(string Controller, int? AssetId, string Label, string? Name, float Seconds, bool Additive, string? Action, string? Attachment,
    List<AnimationSequence> Sequences, WeaponReferenceMotion? Motion, string? Stance, bool AddsToStance);

/// <summary>
/// The frames of a motion for the joints it drives. A sample is eight numbers relative to the parent joint: rotation
/// xyzw, translation and scale. <see cref="Samples"/> has one for each joint of each frame. For a clip that adds to the
/// pose below it the samples include that pose, and <see cref="Base"/> has it, one sample for each joint.
/// </summary>
public sealed record WeaponReferenceMotion(float Rate, int Frames, List<string> Joints, List<float> Samples, List<float>? Base);

/// <summary>Exports a soldier with a weapon from the mounted game.</summary>
public interface IWeaponReferenceExporter : IEngineInterface
{
    WeaponReference Export(IEngineMounter p_Mounter, WeaponReferenceRequest p_Request);
}

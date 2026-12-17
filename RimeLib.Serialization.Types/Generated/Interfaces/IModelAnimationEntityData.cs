///////////////////////////////////////////////////////////////
//                                                           //
// This is an automatically generated file.                  //
// Do *NOT* modify unless you really know what you're doing. //
//                                                           //
///////////////////////////////////////////////////////////////

using System.Collections.Generic;
using RimeLib.Frostbite.Core;
using RimeLib.Serialization;

namespace RimeLib.Serialization.Types;

/// <summary>ModelAnimationEntityData, in Havana, Venice, Warsaw.</summary>
public interface IModelAnimationEntityData : IEntityData
{
	LinearTransform AnimationEntitySpace { get; set; }
	bool AnimationEntitySpaceActive { get; set; }
	int AnimationIndex { get; set; }
	CtrRef<IAntAnimationSetAsset> AnimationSet { get; set; }
	/// <summary>In Venice.</summary>
	bool ApplyPreTransformation { get; set; }
	/// <summary>In Venice.</summary>
	bool ApplyRotationCompensation { get; set; }
	bool AutoStart { get; set; }
	GameplayBones BoneToPlace { get; set; }
	/// <summary>In Venice.</summary>
	string ConnectBoneName { get; set; }
	string DefaultAnimation { get; set; }
	bool DisableCulling { get; set; }
	bool EnableJointWorldTransformOutput { get; set; }
	float ExternalTime { get; set; }
	int InstanceSeed { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	List<int> JointOutputFieldHashes { get; set; }
	/// <summary>In Venice.</summary>
	List<int> JointOutputPropertyIds { get; set; }
	ModelAnimationUpdateOrder JointWorldTransformUpdateOrder { get; set; }
	bool Looping { get; set; }
	ModelAnimationTransformType ModelAnimationTransformType { get; set; }
	bool PlayFirstFrame { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float PlaybackSpeed { get; set; }
	Realm Realm { get; set; }
	bool ResetAfterStop { get; set; }
	/// <summary>In Venice.</summary>
	string RootMeshBoneName { get; set; }
	bool ShowDebugTransforms { get; set; }
	/// <summary>In Venice.</summary>
	string TrajectoryBoneName { get; set; }
}

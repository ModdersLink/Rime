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

/// <summary>AntAnimatableComponentData, in Havana, Venice, Warsaw.</summary>
public interface IAntAnimatableComponentData : IComponentData
{
	bool AnimationControlledFromStart { get; set; }
	IAntAnimationHandlerData AnimationData { get; set; }
	bool AutoActivate { get; set; }
	bool ForceDisableCulling { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	JointOutputModeEnum JointOutputMode { get; set; }
	/// <summary>In Venice.</summary>
	CtrRef<ISkinnedMeshAsset> Mesh { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	List<IAntAnimatableComponentMeshData> MeshDatas { get; set; }
	Realm Realm { get; set; }
	SubRealm SubRealm { get; set; }
}

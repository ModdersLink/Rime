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

/// <summary>WarpAnimationEntityData, in Havana, Venice, Warsaw.</summary>
public interface IWarpAnimationEntityData : IEntityData
{
	int AnimationEntitySpacePriority { get; set; }
	GameplayBones BoneToAlign { get; set; }
	LinearTransform ConnectTransform { get; set; }
	bool ExternalConnectTransform { get; set; }
	bool ForceAnimationTransform { get; set; }
	bool RequireAnimationWeight { get; set; }
	IWarpAnimationBinding WarpBinding { get; set; }
}

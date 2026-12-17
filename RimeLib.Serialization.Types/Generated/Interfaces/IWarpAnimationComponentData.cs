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

/// <summary>WarpAnimationComponentData, in Venice, Warsaw.</summary>
public interface IWarpAnimationComponentData : IComponentData
{
	/// <summary>In Venice, Warsaw.</summary>
	int AnimationEntitySpacePriority { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	GameplayBones BoneToAlign { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	ICannedAnimationBinding CannedAnimBinding { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	LinearTransform ConnectTransform { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool ExternalConnectTransform { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool ForceAnimationTransform { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool RequireAnimationWeight { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	IWarpAnimationBinding WarpBinding { get; set; }
}

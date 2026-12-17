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

/// <summary>InteractionEntityData, in Havana, Venice, Warsaw.</summary>
public interface IInteractionEntityData : ISpatialEntityData
{
	bool AllowInteractionViaRemoteEntry { get; set; }
	/// <summary>In Havana.</summary>
	float AllowedOcclusionRadius { get; set; }
	/// <summary>In Venice.</summary>
	RefArray<IGameObjectData> Components { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float DisplayWithinRadius { get; set; }
	bool Enabled { get; set; }
	uint MaxUses { get; set; }
	CtrRef<ISoundAsset> PreInteractionSoundEffect { get; set; }
	/// <summary>In Venice.</summary>
	sbyte RuntimeComponentCount { get; set; }
	bool TestIfOccluded { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool UseDisplayWithinRadius { get; set; }
	float UseWithinAngle { get; set; }
	/// <summary>In Havana.</summary>
	bool UseWithinAngleOnlyOnStart { get; set; }
	float UseWithinRadius { get; set; }
}

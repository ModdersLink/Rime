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

/// <summary>SoldierResupplyRequestInteractionData, in Havana.</summary>
public interface ISoldierResupplyRequestInteractionData : ISoldierInteractionData
{
	/// <summary>In Havana.</summary>
	float InteractionTime { get; set; }
	/// <summary>In Havana.</summary>
	float SecondsBetweenGives { get; set; }
	/// <summary>In Havana.</summary>
	float SecondsBetweenTakes { get; set; }
	/// <summary>In Havana.</summary>
	int TargetRequiredAmmo { get; set; }
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> TargetRequiredWeapon { get; set; }
}

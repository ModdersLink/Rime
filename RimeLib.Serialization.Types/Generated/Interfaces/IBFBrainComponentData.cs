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

/// <summary>BFBrainComponentData, in Havana, Warsaw.</summary>
public interface IBFBrainComponentData : IGameComponentData
{
	/// <summary>In Havana.</summary>
	bool ChargeTacticDisabled { get; set; }
	/// <summary>In Havana.</summary>
	bool CombatRepositionTacticDisabled { get; set; }
	/// <summary>In Havana.</summary>
	bool CoverTacticDisabled { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool HoldFire { get; set; }
	/// <summary>In Havana.</summary>
	bool SearchAreaDisabled { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float Suppression { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	Vec3 TargetPositionOverride { get; set; }
}

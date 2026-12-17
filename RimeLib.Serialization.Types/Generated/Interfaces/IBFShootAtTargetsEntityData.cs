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

/// <summary>BFShootAtTargetsEntityData, in Havana, Warsaw.</summary>
public interface IBFShootAtTargetsEntityData : IBFParameterEntityData
{
	/// <summary>In Havana.</summary>
	bool AllowCrouch { get; set; }
	/// <summary>In Havana.</summary>
	bool AlwaysHaveLOF { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	AICombatIntensity CombatIntensity { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool CycleTargets { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool DisableOnSoldierEngaged { get; set; }
	/// <summary>In Havana.</summary>
	bool ForceLethalDamage { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool RandomTargetOrder { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	AI2ShootType ShootType { get; set; }
	/// <summary>In Havana.</summary>
	bool SkipHumanIfNoLOF { get; set; }
}

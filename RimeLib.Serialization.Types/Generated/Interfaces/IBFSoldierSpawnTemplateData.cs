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

/// <summary>BFSoldierSpawnTemplateData, in Havana, Warsaw.</summary>
public interface IBFSoldierSpawnTemplateData : IBFNamedCharacterSpawnTemplateData
{
	/// <summary>In Havana.</summary>
	string BehaviorTreeGuid { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	string DebugDisplayName { get; set; }
	/// <summary>In Havana.</summary>
	bool IsNonCombatant { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IAntEnumeration> Projectile { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<ISoldierTactics> Tactics { get; set; }
}

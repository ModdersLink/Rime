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

/// <summary>DOTGiverComponentData, in Havana, Warsaw.</summary>
public interface IDOTGiverComponentData : IGameComponentData
{
	/// <summary>In Havana, Warsaw.</summary>
	float AoEDuration { get; set; }
	/// <summary>In Warsaw.</summary>
	bool AoEIgnoreObstructed { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool AoEInfiniteDuration { get; set; }
	/// <summary>In Warsaw.</summary>
	float AoEMaxOcclusionRaycastRadius { get; set; }
	/// <summary>In Warsaw.</summary>
	Vec3 AoEOcclusionRaycastStartOffset { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float AoERadius { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool DamageAll { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool DamageBangers { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool DamageCharacters { get; set; }
	/// <summary>In Havana.</summary>
	bool DamageFriendlyWhenFFEnabled { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool DamageVehicles { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool DoTDontDamageShielded { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float DoTDuration { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float DoTSuppressionValue { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	int DoTTickDamage { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float DoTTickDuration { get; set; }
	/// <summary>In Havana.</summary>
	SuppressionEnum SuppressionType { get; set; }
}

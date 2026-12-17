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

/// <summary>ArtilleryStrikeEntityData, in Venice, Warsaw.</summary>
public interface IArtilleryStrikeEntityData : ISpatialEntityData
{
	/// <summary>In Venice.</summary>
	RefArray<IGameObjectData> Components { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float DurationOfArtilleryStrike { get; set; }
	/// <summary>In Venice.</summary>
	bool Enabled { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool FollowSoldier { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float HeightOffsetWhenFollowingSoldier { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float MaxDelayBetweenProjectiles { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float MaxDelayBetweenStrikes { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	uint MaxProjectilesPerStrike { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float MinDelayBetweenProjectiles { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float MinDelayBetweenStrikes { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	uint MinProjectilesPerStrike { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float MinRadiusToSoldier { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	CtrRef<IMissileEntityData> MissileData { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float MissileSpawnRadius { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	uint NumberOfStrikes { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float RadiusWhenFollowingSoldier { get; set; }
	/// <summary>In Venice.</summary>
	sbyte RuntimeComponentCount { get; set; }
}

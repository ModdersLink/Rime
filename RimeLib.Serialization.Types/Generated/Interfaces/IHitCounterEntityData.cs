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

/// <summary>HitCounterEntityData, in Havana.</summary>
public interface IHitCounterEntityData : IEntityData, IDataBusPeer
{
	/// <summary>In Havana.</summary>
	TeamId AssassinsTeam { get; set; }
	/// <summary>In Havana.</summary>
	float BigObjectiveDisplayDuration { get; set; }
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> DefaultIconBehavior { get; set; }
	/// <summary>In Havana.</summary>
	int DistanceLayer1 { get; set; }
	/// <summary>In Havana.</summary>
	int DistanceLayer2 { get; set; }
	/// <summary>In Havana.</summary>
	int DistanceLayer3 { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	/// <summary>Inherited from two bases; this one name reaches both.</summary>
	new uint Flags { get; set; }
	/// <summary>In Havana.</summary>
	TeamId HVTTeam { get; set; }
	/// <summary>In Havana.</summary>
	float IconHudPixelOffsetY { get; set; }
	/// <summary>In Havana.</summary>
	string IconName { get; set; }
	/// <summary>In Havana.</summary>
	Vec3 IconOffset { get; set; }
	/// <summary>In Havana.</summary>
	bool IconRelativeToNameTag { get; set; }
	/// <summary>In Havana.</summary>
	int RoundsToWin { get; set; }
	/// <summary>In Havana.</summary>
	float StatusUpdateTime { get; set; }
	/// <summary>In Havana.</summary>
	float TimeLeftLayer1 { get; set; }
	/// <summary>In Havana.</summary>
	float TimeLeftLayer2 { get; set; }
	/// <summary>In Havana.</summary>
	float TimeLeftLayer3 { get; set; }
	/// <summary>In Havana.</summary>
	float TotalRoundTime { get; set; }
}

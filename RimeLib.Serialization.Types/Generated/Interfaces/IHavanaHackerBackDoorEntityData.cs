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

/// <summary>HavanaHackerBackDoorEntityData, in Havana.</summary>
public interface IHavanaHackerBackDoorEntityData : IEntityData, IDataBusPeer
{
	/// <summary>In Havana.</summary>
	Vec3 ARMarkerOffset { get; set; }
	/// <summary>In Havana.</summary>
	float AutoTriggerDelayTime { get; set; }
	/// <summary>In Havana.</summary>
	HackerBackDoorType BackDoorType { get; set; }
	/// <summary>In Havana.</summary>
	bool CanManuallyDeactivate { get; set; }
	/// <summary>In Havana.</summary>
	float CoolDownTime { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	/// <summary>Inherited from two bases; this one name reaches both.</summary>
	new uint Flags { get; set; }
	/// <summary>In Havana.</summary>
	bool IsTogglableType { get; set; }
	/// <summary>In Havana.</summary>
	Vec3 PositionOffset { get; set; }
	/// <summary>In Havana.</summary>
	Vec3 PositionOffsetWhenZoomedIn { get; set; }
	/// <summary>In Havana.</summary>
	Vec3 PositionOffsetWhenZoomedOut { get; set; }
	/// <summary>In Havana.</summary>
	Realm Realm { get; set; }
	/// <summary>In Havana.</summary>
	bool ShouldAutoTrigger { get; set; }
	/// <summary>In Havana.</summary>
	float TriggerRadiusFallback { get; set; }
}

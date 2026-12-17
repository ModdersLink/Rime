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

/// <summary>TabletCommanderEntityData, in Havana, Warsaw.</summary>
public interface ITabletCommanderEntityData : IEntityData, IDataBusPeer
{
	/// <summary>In Havana, Warsaw.</summary>
	float EoRTime { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	/// <summary>Inherited from two bases; this one name reaches both.</summary>
	new uint Flags { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	int ObliterationTargetsArmedBitmask { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	int ObliterationTargetsDestroyedBitmask { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	Realm Realm { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float RoundTimeLimit { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float Team1CarrierHealthPercent { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	int Team1CarrierState { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float Team2CarrierHealthPercent { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	int Team2CarrierState { get; set; }
}

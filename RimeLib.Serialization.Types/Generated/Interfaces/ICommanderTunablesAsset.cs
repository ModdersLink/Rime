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

/// <summary>CommanderTunablesAsset, in Havana.</summary>
public interface ICommanderTunablesAsset : IAsset
{
	/// <summary>In Havana.</summary>
	RefArray<IDataContainer> BackDoorTunables { get; set; }
	/// <summary>In Havana.</summary>
	RefArray<IDataContainer> DDOSTunables { get; set; }
	/// <summary>In Havana.</summary>
	RefArray<IDataContainer> HotSpotTunables { get; set; }
	/// <summary>In Havana.</summary>
	RefArray<IDataContainer> LogicBombTunables { get; set; }
	/// <summary>In Havana.</summary>
	RefArray<IDataContainer> OverclockTunables { get; set; }
	/// <summary>In Havana.</summary>
	RefArray<IDataContainer> PingTunables { get; set; }
	/// <summary>In Havana.</summary>
	RefArray<IDataContainer> RerouteTunables { get; set; }
	/// <summary>In Havana.</summary>
	RefArray<IDataContainer> TraceTunables { get; set; }
	/// <summary>In Havana.</summary>
	RefArray<IDataContainer> UpgradeTunables { get; set; }
	/// <summary>In Havana.</summary>
	RefArray<IDataContainer> VehicleDropTunables { get; set; }
}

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

/// <summary>TeleportAreaEntityData, in Havana, Warsaw.</summary>
public interface ITeleportAreaEntityData : IEntityData, IDataBusPeer
{
	/// <summary>In Havana, Warsaw.</summary>
	/// <summary>Inherited from two bases; this one name reaches both.</summary>
	new uint Flags { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool TeleportBangers { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool TeleportPickups { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool TeleportProjectiles { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool TeleportSoldiers { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool TeleportVehicles { get; set; }
}

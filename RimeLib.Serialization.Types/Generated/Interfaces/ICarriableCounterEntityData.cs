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

/// <summary>CarriableCounterEntityData, in Havana.</summary>
public interface ICarriableCounterEntityData : IEntityData, IDataBusPeer
{
	/// <summary>In Havana.</summary>
	bool AllowKnifeWhileRestricted { get; set; }
	/// <summary>In Havana.</summary>
	int CarriablesNeeded { get; set; }
	/// <summary>In Havana.</summary>
	int CarryingWeaponSlotIndex { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	/// <summary>Inherited from two bases; this one name reaches both.</summary>
	new uint Flags { get; set; }
	/// <summary>In Havana.</summary>
	int MaxCarrying { get; set; }
	/// <summary>In Havana.</summary>
	bool VisibleInMinimap { get; set; }
}

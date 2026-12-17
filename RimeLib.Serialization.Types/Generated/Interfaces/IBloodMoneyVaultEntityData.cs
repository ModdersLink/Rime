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

/// <summary>BloodMoneyVaultEntityData, in Havana.</summary>
public interface IBloodMoneyVaultEntityData : IEntityData, IDataBusPeer
{
	/// <summary>In Havana, Warsaw.</summary>
	/// <summary>Inherited from two bases; this one name reaches both.</summary>
	new uint Flags { get; set; }
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> HandfullOfMoneyMesh { get; set; }
	/// <summary>In Havana.</summary>
	string PackingIconName { get; set; }
	/// <summary>In Havana.</summary>
	float PackingIconPulseTime { get; set; }
	/// <summary>In Havana.</summary>
	string PackingIconText { get; set; }
	/// <summary>In Havana.</summary>
	IAntRef PackingSignal { get; set; }
	/// <summary>In Havana.</summary>
	bool ShowPersistentCashCarryingHudText { get; set; }
	/// <summary>In Havana.</summary>
	TeamId Team { get; set; }
}

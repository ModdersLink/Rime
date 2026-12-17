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

/// <summary>EventOrderGateEntityData, in Havana.</summary>
public interface IEventOrderGateEntityData : IEntityData, IDataBusPeer
{
	/// <summary>In Havana.</summary>
	bool AssertOnOutOfOrderIn { get; set; }
	/// <summary>In Havana.</summary>
	bool DisableOnOpen { get; set; }
	/// <summary>In Havana.</summary>
	bool Enabled { get; set; }
	/// <summary>In Havana.</summary>
	uint EventCount { get; set; }
	/// <summary>In Havana.</summary>
	List<uint> EventCountdowns { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	/// <summary>Inherited from two bases; this one name reaches both.</summary>
	new uint Flags { get; set; }
	/// <summary>In Havana.</summary>
	Realm Realm { get; set; }
	/// <summary>In Havana.</summary>
	List<int> SourceHashes { get; set; }
}

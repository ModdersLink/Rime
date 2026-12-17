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

/// <summary>LocalTeamFilterData, in Havana.</summary>
public interface ILocalTeamFilterData : IEntityData, IDataBusPeer
{
	/// <summary>In Havana, Warsaw.</summary>
	/// <summary>Inherited from two bases; this one name reaches both.</summary>
	new uint Flags { get; set; }
	/// <summary>In Havana.</summary>
	bool IsControllable { get; set; }
	/// <summary>In Havana.</summary>
	Realm Realm { get; set; }
	/// <summary>In Havana.</summary>
	TeamId TeamId { get; set; }
}

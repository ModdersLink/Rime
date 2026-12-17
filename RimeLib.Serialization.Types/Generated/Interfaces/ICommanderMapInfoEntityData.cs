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

/// <summary>CommanderMapInfoEntityData, in Havana, Warsaw.</summary>
public interface ICommanderMapInfoEntityData : IEntityData, IDataBusPeer
{
	/// <summary>In Havana, Warsaw.</summary>
	List<string> ExclusiveToGameModes { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	/// <summary>Inherited from two bases; this one name reaches both.</summary>
	new uint Flags { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool IsActiveByDefault { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool IsLevolution { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool IsMinimapPatch { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	Realm Realm { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	string Tag { get; set; }
}

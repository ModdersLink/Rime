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

/// <summary>HackerUpgradeTunablesMap, in Havana.</summary>
public interface IHackerUpgradeTunablesMap : IDataContainer
{
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> Tunables { get; set; }
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> Unlockable { get; set; }
}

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

/// <summary>HackerRerouteTunablesMap, in Havana.</summary>
public interface IHackerRerouteTunablesMap : IDataContainer
{
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> Tunables { get; set; }
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> Unlockable { get; set; }
}

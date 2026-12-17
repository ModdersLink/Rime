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

/// <summary>FactionUnlockAsset, in Havana.</summary>
public interface IFactionUnlockAsset : IGatedUnlock
{
	/// <summary>In Havana.</summary>
	List<IFactionUnlockInfo> FactionUnlockList { get; set; }
}

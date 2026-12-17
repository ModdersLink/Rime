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

/// <summary>BattlepackData, in Havana, Warsaw.</summary>
public interface IBattlepackData : IUnlockAssetBase, IDataContainerPolicyAsset
{
	/// <summary>In Havana, Warsaw.</summary>
	string Key { get; set; }
	/// <summary>In Havana.</summary>
	string SPBattlepackCalendarLicense { get; set; }
}

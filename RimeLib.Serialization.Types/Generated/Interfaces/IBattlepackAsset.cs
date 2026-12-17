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

/// <summary>BattlepackAsset, in Havana, Warsaw.</summary>
public interface IBattlepackAsset : IAsset
{
	/// <summary>In Havana, Warsaw.</summary>
	List<IBasicUnlockInfo> BattlepackInfos { get; set; }
	/// <summary>In Havana.</summary>
	List<uint> BattlepackItemUnlockIdentifiers { get; set; }
	/// <summary>In Warsaw.</summary>
	RefArray<IBoostData> Boosts { get; set; }
	/// <summary>In Havana.</summary>
	List<IBasicPoolInfo> PoolInfos { get; set; }
	/// <summary>In Warsaw.</summary>
	List<uint> PremiumIds { get; set; }
	/// <summary>In Warsaw.</summary>
	List<IBasicUnlockInfo> UnlockInfos { get; set; }
	/// <summary>In Warsaw.</summary>
	List<uint> VeteranIds { get; set; }
	/// <summary>In Warsaw.</summary>
	List<uint> WeaponIds { get; set; }
}

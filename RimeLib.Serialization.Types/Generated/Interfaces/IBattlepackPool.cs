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

/// <summary>BattlepackPool, in Warsaw.</summary>
public interface IBattlepackPool : IAsset
{
	/// <summary>In Warsaw.</summary>
	BattlepackItemType BattlepackItemType { get; set; }
	/// <summary>In Warsaw.</summary>
	RefArray<IUnlockAssetBase> BattlepackItems { get; set; }
	/// <summary>In Warsaw.</summary>
	RefArray<IBoostData> Boosts { get; set; }
	/// <summary>In Warsaw.</summary>
	string Description { get; set; }
	/// <summary>In Warsaw.</summary>
	string Key { get; set; }
	/// <summary>In Warsaw.</summary>
	string Label { get; set; }
	/// <summary>In Warsaw.</summary>
	RarenessLevel RarenessLevel { get; set; }
}

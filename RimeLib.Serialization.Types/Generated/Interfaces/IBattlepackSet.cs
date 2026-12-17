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

/// <summary>BattlepackSet, in Warsaw.</summary>
public interface IBattlepackSet : IAsset
{
	/// <summary>In Warsaw.</summary>
	string Description { get; set; }
	/// <summary>In Warsaw.</summary>
	string Key { get; set; }
	/// <summary>In Warsaw.</summary>
	string Label { get; set; }
	/// <summary>In Warsaw.</summary>
	RefArray<IBattlepackSlot> Slots { get; set; }
}

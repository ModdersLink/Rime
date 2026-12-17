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

/// <summary>BattlepackPoolList, in Warsaw.</summary>
public interface IBattlepackPoolList : IAsset
{
	/// <summary>In Warsaw.</summary>
	RefArray<IBattlepackPool> Pools { get; set; }
}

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

/// <summary>BattlepackRow, in Warsaw.</summary>
public interface IBattlepackRow : IAsset
{
	/// <summary>In Warsaw.</summary>
	int Chance { get; set; }
	/// <summary>In Warsaw.</summary>
	CtrRef<IBattlepackPool> Pool { get; set; }
}

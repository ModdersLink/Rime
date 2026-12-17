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

/// <summary>BattlepackTable, in Warsaw.</summary>
public interface IBattlepackTable : IAsset
{
	/// <summary>In Warsaw.</summary>
	RefArray<IBattlepackGroup> Groups { get; set; }
	/// <summary>In Warsaw.</summary>
	string tableName { get; set; }
}

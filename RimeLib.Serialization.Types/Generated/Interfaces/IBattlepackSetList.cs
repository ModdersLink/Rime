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

/// <summary>BattlepackSetList, in Warsaw.</summary>
public interface IBattlepackSetList : IAsset
{
	/// <summary>In Warsaw.</summary>
	RefArray<IBattlepackSet> Sets { get; set; }
}

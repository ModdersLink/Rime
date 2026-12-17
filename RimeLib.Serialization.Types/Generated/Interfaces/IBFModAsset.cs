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

/// <summary>BFModAsset, in Havana.</summary>
public interface IBFModAsset : IAsset
{
	/// <summary>In Havana.</summary>
	string License { get; set; }
	/// <summary>In Havana.</summary>
	BFModMask MaskBit { get; set; }
	/// <summary>In Havana.</summary>
	string ModName { get; set; }
}

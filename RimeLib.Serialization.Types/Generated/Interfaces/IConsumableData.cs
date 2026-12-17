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

/// <summary>ConsumableData, in Havana.</summary>
public interface IConsumableData : IAsset
{
	/// <summary>In Havana.</summary>
	uint Identifier { get; set; }
	/// <summary>In Havana.</summary>
	string ItemKey { get; set; }
	/// <summary>In Havana.</summary>
	int SellPrice { get; set; }
}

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

/// <summary>BoostKitData, in Havana.</summary>
public interface IBoostKitData : IEbxSerializable
{
	/// <summary>In Havana.</summary>
	string ItemKey { get; set; }
	/// <summary>In Havana.</summary>
	uint KitIndex { get; set; }
}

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

/// <summary>Consumable, in Venice.</summary>
public interface IConsumable : IEbxSerializable
{
	/// <summary>In Venice.</summary>
	ConsumableGroup Group { get; set; }
	/// <summary>In Venice.</summary>
	GUID Instance { get; set; }
}

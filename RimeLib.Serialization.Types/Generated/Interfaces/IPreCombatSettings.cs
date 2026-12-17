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

/// <summary>PreCombatSettings, in Havana.</summary>
public interface IPreCombatSettings : IEbxSerializable
{
	/// <summary>In Havana.</summary>
	bool AggressivePointOfInterest { get; set; }
	/// <summary>In Havana.</summary>
	float OverrideAlertTime { get; set; }
}

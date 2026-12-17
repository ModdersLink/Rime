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

/// <summary>DodgeEvasionSettings, in Havana.</summary>
public interface IDodgeEvasionSettings : IEbxSerializable
{
	/// <summary>In Havana.</summary>
	float DodgeTypeBookingBlockingCone { get; set; }
	/// <summary>In Havana.</summary>
	float DodgeTypeBookingValidTime { get; set; }
	/// <summary>In Havana.</summary>
	float MaxDodgeReactTime { get; set; }
	/// <summary>In Havana.</summary>
	float MaxDodgeRemainInCrouchTime { get; set; }
	/// <summary>In Havana.</summary>
	float MinDodgeRemainInCrouchTime { get; set; }
}

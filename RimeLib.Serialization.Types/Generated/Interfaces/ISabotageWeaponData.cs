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

/// <summary>SabotageWeaponData, in Havana.</summary>
public interface ISabotageWeaponData : IWeaponData
{
	/// <summary>In Havana.</summary>
	float ArmDelay { get; set; }
	/// <summary>In Havana.</summary>
	GadgetTypeEnum GadgetType { get; set; }
	/// <summary>In Havana.</summary>
	float IconRange { get; set; }
	/// <summary>In Havana.</summary>
	float InteractionAngle { get; set; }
	/// <summary>In Havana.</summary>
	float RechargeDelay { get; set; }
}

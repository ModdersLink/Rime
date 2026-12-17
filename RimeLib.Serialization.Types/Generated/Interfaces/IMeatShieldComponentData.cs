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

/// <summary>MeatShieldComponentData, in Havana.</summary>
public interface IMeatShieldComponentData : IGameComponentData
{
	/// <summary>In Havana.</summary>
	float AdditionalWeaponDeployTimeEnd { get; set; }
	/// <summary>In Havana.</summary>
	float AdditionalWeaponDeployTimeGrab { get; set; }
	/// <summary>In Havana.</summary>
	IMeatShieldBinding Binding { get; set; }
	/// <summary>In Havana.</summary>
	float GrabMinCosAngle { get; set; }
	/// <summary>In Havana.</summary>
	float MaxDamageAbsorption { get; set; }
	/// <summary>In Havana.</summary>
	float MaxGrabRange { get; set; }
	/// <summary>In Havana.</summary>
	float MaxHoldTime { get; set; }
}

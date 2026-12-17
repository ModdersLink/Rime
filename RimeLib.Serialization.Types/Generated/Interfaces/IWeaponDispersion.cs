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

/// <summary>WeaponDispersion, in Havana, Warsaw.</summary>
public interface IWeaponDispersion : IEbxSerializable
{
	/// <summary>In Havana, Warsaw.</summary>
	IFiringDispersionData CrouchDispersion { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float DecreasePerSecond { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float JumpDispersionAngle { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float MoveDispersionAngle { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float MoveZoomedDispersionAngle { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IFiringDispersionData ProneDispersion { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float ProneTransitionDispersionAngle { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IFiringDispersionData StandDispersion { get; set; }
}

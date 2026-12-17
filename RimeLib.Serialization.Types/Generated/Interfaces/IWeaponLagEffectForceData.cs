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

/// <summary>WeaponLagEffectForceData, in Havana, Venice, Warsaw.</summary>
public interface IWeaponLagEffectForceData : IEbxSerializable
{
	Vec3 OffsetForce { get; set; }
	Vec3 RotationForce { get; set; }
}

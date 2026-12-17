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

/// <summary>GunSwayLagData, in Havana, Venice, Warsaw.</summary>
public interface IGunSwayLagData : IEbxSerializable
{
	float MoveForwardModifier { get; set; }
	float MoveStrafeModifier { get; set; }
	float ReleaseModifier { get; set; }
	float RotatePitchModifier { get; set; }
	float RotateYawModifier { get; set; }
}

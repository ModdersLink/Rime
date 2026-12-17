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

/// <summary>AimingWorldSpaceLockEfficiencyData, in Havana, Warsaw.</summary>
public interface IAimingWorldSpaceLockEfficiencyData : IEbxSerializable
{
	/// <summary>In Havana, Warsaw.</summary>
	float EfficiencyPitch { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float EfficiencyPitchZoom { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float EfficiencyYaw { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float EfficiencyYawZoom { get; set; }
}

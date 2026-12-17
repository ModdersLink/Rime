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

/// <summary>WaterAmbientFoamEffectSpawner, in Havana, Warsaw.</summary>
public interface IWaterAmbientFoamEffectSpawner : IEbxSerializable
{
	/// <summary>In Havana, Warsaw.</summary>
	float CoolDownTime { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IEffectBlueprint> Effect { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float FarDistance { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float HorizontalVelocityScale { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float NearDistance { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float Randomness { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float Threshold { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float VerticalVelocityScale { get; set; }
}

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

/// <summary>EffectWithSpeedRange, in Havana, Warsaw.</summary>
public interface IEffectWithSpeedRange : IEbxSerializable
{
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IEffectBlueprint> Effect { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float MaxSpeed { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float MinSpeed { get; set; }
}

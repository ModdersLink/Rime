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

/// <summary>LocalWindForceComponentBaseData, in Havana, Warsaw.</summary>
public interface ILocalWindForceComponentBaseData : IGameComponentData
{
	/// <summary>In Havana, Warsaw.</summary>
	float ForceAsInstantVelocity { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float Hardness { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float MicroVariation { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float Strength { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float Variation { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float VariationRate { get; set; }
}

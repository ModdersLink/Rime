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

/// <summary>LocalWindForceEntityBaseData, in Havana, Warsaw.</summary>
public interface ILocalWindForceEntityBaseData : ISpatialEntityData, IDataBusPeer
{
	/// <summary>In Havana, Warsaw.</summary>
	/// <summary>Inherited from two bases; this one name reaches both.</summary>
	new uint Flags { get; set; }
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

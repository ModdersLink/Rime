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

/// <summary>WindComponentData, in Havana, Venice, Warsaw.</summary>
public interface IWindComponentData : IComponentData
{
	/// <summary>In Havana.</summary>
	float AdditiveWindStrength { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	List<uint> PropertyOverrideMasks { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	List<string> PropertyOverrides { get; set; }
	Realm Realm { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float TurbulenceMultiplier { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float TurbulenceScale { get; set; }
	float WindDirection { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float WindMicroVariationMultiplier { get; set; }
	float WindStrength { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float WindVariationMultiplier { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float WindVariationRateMultiplier { get; set; }
}

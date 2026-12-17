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

/// <summary>QualityScalableFloat, in Havana, Warsaw.</summary>
public interface IQualityScalableFloat : IEbxSerializable
{
	/// <summary>In Havana, Warsaw.</summary>
	float High { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float Low { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float Medium { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float Ultra { get; set; }
}

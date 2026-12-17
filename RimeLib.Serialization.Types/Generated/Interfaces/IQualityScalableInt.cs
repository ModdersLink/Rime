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

/// <summary>QualityScalableInt, in Havana, Warsaw.</summary>
public interface IQualityScalableInt : IEbxSerializable
{
	/// <summary>In Havana, Warsaw.</summary>
	int High { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	int Low { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	int Medium { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	int Ultra { get; set; }
}

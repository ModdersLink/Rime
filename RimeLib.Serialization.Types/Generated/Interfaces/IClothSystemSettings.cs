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

/// <summary>ClothSystemSettings, in Warsaw.</summary>
public interface IClothSystemSettings : IDataContainer
{
	/// <summary>In Warsaw.</summary>
	QualityLevel ClothSystemQualityLevel { get; set; }
	/// <summary>In Warsaw.</summary>
	float DefaultActivationRadius { get; set; }
}

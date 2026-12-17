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

/// <summary>ColorTintData, in Venice, Warsaw.</summary>
public interface IColorTintData : IEbxSerializable
{
	/// <summary>In Venice, Warsaw.</summary>
	Vec3 Brightness { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	Vec3 Contrast { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float Hue { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	Vec3 Saturation { get; set; }
}

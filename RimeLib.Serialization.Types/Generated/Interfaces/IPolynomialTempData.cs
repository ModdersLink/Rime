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

/// <summary>PolynomialTempData, in Havana, Venice, Warsaw.</summary>
public interface IPolynomialTempData : IEbxSerializable
{
	Vec4 Coefficients { get; set; }
	float MaxClamp { get; set; }
	float MinClamp { get; set; }
	float ScaleValue { get; set; }
}

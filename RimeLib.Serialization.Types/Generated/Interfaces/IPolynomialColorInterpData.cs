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

/// <summary>PolynomialColorInterpData, in Havana, Venice, Warsaw.</summary>
public interface IPolynomialColorInterpData : IEvaluatorData
{
	Vec4 Coefficients { get; set; }
	Vec3 Color0 { get; set; }
	Vec3 Color1 { get; set; }
}

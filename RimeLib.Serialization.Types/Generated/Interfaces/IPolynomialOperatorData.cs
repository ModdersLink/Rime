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

/// <summary>PolynomialOperatorData, in Havana, Venice, Warsaw.</summary>
public interface IPolynomialOperatorData : IEvaluatorData
{
	IPolynomialTempData FirstOperand { get; set; }
	float MaxClampResult { get; set; }
	float MinClampResult { get; set; }
	PolynomialOperation Operation { get; set; }
	IPolynomialTempData SecondOperand { get; set; }
}

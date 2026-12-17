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

/// <summary>RotateVectorData, in Havana, Venice, Warsaw.</summary>
public interface IRotateVectorData : IEvaluatorData
{
	float Angle { get; set; }
	bool InputAffectsPhi { get; set; }
	bool RotateWithinPlane { get; set; }
}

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

/// <summary>CameraProximityEvaluatorData, in Havana, Venice, Warsaw.</summary>
public interface ICameraProximityEvaluatorData : IEvaluatorData
{
	float ForwardOffset { get; set; }
	float InnerRadius { get; set; }
	Vec3 InnerRadiusDirection { get; set; }
	Vec3 Offset { get; set; }
	Vec3 Size { get; set; }
}

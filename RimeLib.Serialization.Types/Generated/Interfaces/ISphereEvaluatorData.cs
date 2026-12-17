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

/// <summary>SphereEvaluatorData, in Havana, Venice, Warsaw.</summary>
public interface ISphereEvaluatorData : IEvaluatorData
{
	Vec3 Pivot { get; set; }
	float Radius { get; set; }
	Vec3 Scale { get; set; }
}

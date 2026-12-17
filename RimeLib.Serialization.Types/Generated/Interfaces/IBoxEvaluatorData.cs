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

/// <summary>BoxEvaluatorData, in Havana, Venice, Warsaw.</summary>
public interface IBoxEvaluatorData : IEvaluatorData
{
	Vec3 Dimensions { get; set; }
	Vec3 Pivot { get; set; }
}

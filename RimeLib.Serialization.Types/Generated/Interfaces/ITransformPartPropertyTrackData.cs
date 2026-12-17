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

/// <summary>TransformPartPropertyTrackData, in Havana, Venice, Warsaw.</summary>
public interface ITransformPartPropertyTrackData : IPropertyTrackData
{
	float EvaluatorFps { get; set; }
	bool IsStatic { get; set; }
	uint KeyCount { get; set; }
	uint KeyStartIndex { get; set; }
	CurveInfinityType PostInfinity { get; set; }
	CurveInfinityType PreInfinity { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	ResourceRef Resource { get; set; }
	/// <summary>In Venice.</summary>
	string ResourceName { get; set; }
	TransformPart TransformPart { get; set; }
	List<ITransformPartPropertyKey> Values { get; set; }
	bool Weighted { get; set; }
}

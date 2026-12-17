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

/// <summary>MultiPointLinePoint, in Havana.</summary>
public interface IMultiPointLinePoint : IEbxSerializable
{
	/// <summary>In Havana.</summary>
	float CurveScale { get; set; }
	/// <summary>In Havana.</summary>
	bool IsRegionBoundary { get; set; }
	/// <summary>In Havana.</summary>
	MultiPointLineType LineType { get; set; }
	/// <summary>In Havana.</summary>
	Vec2 Point { get; set; }
}

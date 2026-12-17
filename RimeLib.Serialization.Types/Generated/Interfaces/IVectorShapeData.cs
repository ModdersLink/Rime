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

/// <summary>VectorShapeData, in Havana, Venice, Warsaw.</summary>
public interface IVectorShapeData : IBaseShapeData
{
	bool AllowRoll { get; set; }
	bool IsClosed { get; set; }
	/// <summary>In Venice.</summary>
	List<Vec3> Normals { get; set; }
	List<Vec3> Points { get; set; }
	float Tension { get; set; }
}

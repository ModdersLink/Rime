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

/// <summary>EnlightenLightProbeSet, in Venice.</summary>
public interface IEnlightenLightProbeSet : IEbxSerializable
{
	/// <summary>In Venice.</summary>
	float BlendDistance { get; set; }
	/// <summary>In Venice.</summary>
	AxisAlignedBox BoundingBox { get; set; }
	/// <summary>In Venice.</summary>
	IPrecomputeCache Cache { get; set; }
	/// <summary>In Venice.</summary>
	List<int> InputSystems { get; set; }
	/// <summary>In Venice.</summary>
	List<Vec3> Positions { get; set; }
	/// <summary>In Venice.</summary>
	int Priority { get; set; }
	/// <summary>In Venice.</summary>
	uint SizeX { get; set; }
	/// <summary>In Venice.</summary>
	uint SizeY { get; set; }
	/// <summary>In Venice.</summary>
	uint SizeZ { get; set; }
	/// <summary>In Venice.</summary>
	bool StaticProbeSet { get; set; }
	/// <summary>In Venice.</summary>
	int SystemId { get; set; }
	/// <summary>In Venice.</summary>
	LinearTransform Transform { get; set; }
	/// <summary>In Venice.</summary>
	List<uint> ValidIndices { get; set; }
}

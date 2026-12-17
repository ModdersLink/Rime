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

/// <summary>GameSplineEntityData, in Venice, Warsaw.</summary>
public interface IGameSplineEntityData : ISpatialEntityData
{
	/// <summary>In Warsaw.</summary>
	byte ClientRuntimeComponentCount { get; set; }
	/// <summary>In Warsaw.</summary>
	byte ClientRuntimeTransformationCount { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	RefArray<IGameObjectData> Components { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool Enabled { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	List<Vec3> LocalPoints { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	List<Vec3> Normals { get; set; }
	/// <summary>In Venice.</summary>
	sbyte RuntimeComponentCount { get; set; }
	/// <summary>In Warsaw.</summary>
	byte ServerRuntimeComponentCount { get; set; }
	/// <summary>In Warsaw.</summary>
	byte ServerRuntimeTransformationCount { get; set; }
	/// <summary>In Venice.</summary>
	GameSplineType SplineType { get; set; }
}

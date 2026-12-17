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

/// <summary>PathfindingObjectCategoryRepresentation, in Venice.</summary>
public interface IPathfindingObjectCategoryRepresentation : IEbxSerializable
{
	/// <summary>In Venice.</summary>
	CtrRef<IPathfindingObjectCategoryAsset> Category { get; set; }
	/// <summary>In Venice.</summary>
	PathfindingRepresentation Representation { get; set; }
}

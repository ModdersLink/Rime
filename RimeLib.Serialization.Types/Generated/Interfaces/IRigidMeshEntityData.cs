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

/// <summary>RigidMeshEntityData, in Venice.</summary>
public interface IRigidMeshEntityData : ISpatialEntityData
{
	/// <summary>In Venice.</summary>
	CtrRef<IRigidMeshAsset> Mesh { get; set; }
}

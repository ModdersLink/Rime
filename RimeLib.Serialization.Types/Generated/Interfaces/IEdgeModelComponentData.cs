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

/// <summary>EdgeModelComponentData, in Havana, Venice, Warsaw.</summary>
public interface IEdgeModelComponentData : IDestructionEdgeModelComponentData
{
	uint MaxInstanceCount { get; set; }
	RefArray<IRigidMeshAsset> RigidMeshes { get; set; }
}

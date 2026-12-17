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

/// <summary>DestructionVolumeData, in Havana, Venice, Warsaw.</summary>
public interface IDestructionVolumeData : IDataContainer
{
	CtrRef<IDestructionVolumeAsset> Asset { get; set; }
	AxisAlignedBox BoundingBox { get; set; }
	List<Vec4> Impacts { get; set; }
	List<uint> PartToImpactIndices { get; set; }
}

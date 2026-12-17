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

/// <summary>MaterialPropertyTerrainData, in Havana, Venice, Warsaw.</summary>
public interface IMaterialPropertyTerrainData : IPhysicsMaterialRelationPropertyData
{
	CtrRef<IEffectBlueprint> DestructionEffect { get; set; }
	Vec3 DirtTriggerColor { get; set; }
	float DirtTriggerFactor { get; set; }
}

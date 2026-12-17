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

/// <summary>MaterialRelationEffectData, in Havana, Venice, Warsaw.</summary>
public interface IMaterialRelationEffectData : IPhysicsMaterialRelationPropertyData
{
	/// <summary>In Havana, Warsaw.</summary>
	bool EnableInheritedVelocity { get; set; }
	RefArray<IObjectBlueprint> ImpactDebris { get; set; }
	float ImpactEffectMaxSpreadAngle { get; set; }
	bool MirrorImpactDirection { get; set; }
}

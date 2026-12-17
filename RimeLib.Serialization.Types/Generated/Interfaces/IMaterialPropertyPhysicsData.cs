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

/// <summary>MaterialPropertyPhysicsData, in Havana, Venice, Warsaw.</summary>
public interface IMaterialPropertyPhysicsData : IPhysicsMaterialRelationPropertyData
{
	float DynamicFrictionModifier { get; set; }
	float Resistance { get; set; }
	float RestitutionModifier { get; set; }
	float StaticFrictionModifier { get; set; }
}

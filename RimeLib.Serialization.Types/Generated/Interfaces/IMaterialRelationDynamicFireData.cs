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

/// <summary>MaterialRelationDynamicFireData, in Havana, Warsaw.</summary>
public interface IMaterialRelationDynamicFireData : IPhysicsMaterialRelationPropertyData
{
	/// <summary>In Havana, Warsaw.</summary>
	bool CanSetFire { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	uint CellDamageRadius { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float FireDamage { get; set; }
}

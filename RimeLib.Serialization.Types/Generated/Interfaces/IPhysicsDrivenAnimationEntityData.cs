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

/// <summary>PhysicsDrivenAnimationEntityData, in Havana, Venice, Warsaw.</summary>
public interface IPhysicsDrivenAnimationEntityData : IEntityData
{
	int AnimationEntitySpacePriority { get; set; }
	IPhysicsDrivenAnimationEntityBinding Binding { get; set; }
	Realm Realm { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool UseSpineXFor1p { get; set; }
}

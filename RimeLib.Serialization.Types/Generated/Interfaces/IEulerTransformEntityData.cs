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

/// <summary>EulerTransformEntityData, in Havana, Venice, Warsaw.</summary>
public interface IEulerTransformEntityData : IEntityData
{
	ModifierEuler Euler { get; set; }
	/// <summary>In Venice.</summary>
	float In { get; set; }
	/// <summary>In Venice.</summary>
	Vec3 In1 { get; set; }
	Realm Realm { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float Rotation { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	Vec3 Trans { get; set; }
}

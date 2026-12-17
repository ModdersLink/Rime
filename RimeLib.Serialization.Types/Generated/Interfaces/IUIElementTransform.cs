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

/// <summary>UIElementTransform, in Havana, Warsaw.</summary>
public interface IUIElementTransform : IEbxSerializable
{
	/// <summary>In Havana, Warsaw.</summary>
	string PropertyName { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	Vec3 Rotation { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	Vec3 RotationPivot { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float Z { get; set; }
}

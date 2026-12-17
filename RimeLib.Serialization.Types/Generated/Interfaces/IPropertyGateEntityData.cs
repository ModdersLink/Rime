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

/// <summary>PropertyGateEntityData, in Havana, Venice, Warsaw.</summary>
public interface IPropertyGateEntityData : IEntityData
{
	bool BoolIn { get; set; }
	bool Default { get; set; }
	/// <summary>In Havana.</summary>
	bool FireOnlyIfHackDetected { get; set; }
	float FloatIn { get; set; }
	int IntIn { get; set; }
	Realm Realm { get; set; }
	LinearTransform TransformIn { get; set; }
	Vec3 Vec3In { get; set; }
	Vec4 Vec4In { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool WritePropertyOnOpenGate { get; set; }
}

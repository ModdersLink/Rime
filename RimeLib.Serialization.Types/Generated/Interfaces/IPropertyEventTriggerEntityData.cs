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

/// <summary>PropertyEventTriggerEntityData, in Havana, Warsaw.</summary>
public interface IPropertyEventTriggerEntityData : IEntityData, IDataBusPeer
{
	/// <summary>In Havana, Warsaw.</summary>
	bool BoolIn { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	/// <summary>Inherited from two bases; this one name reaches both.</summary>
	new uint Flags { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float FloatIn { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	int IntIn { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	Realm Realm { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	LinearTransform TransformIn { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	Vec3 Vec3In { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	Vec4 Vec4In { get; set; }
}

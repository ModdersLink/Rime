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

/// <summary>VignetteComponentData, in Havana, Venice, Warsaw.</summary>
public interface IVignetteComponentData : IComponentData
{
	Vec3 Color { get; set; }
	bool Enable { get; set; }
	float Exponent { get; set; }
	float Opacity { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	List<uint> PropertyOverrideMasks { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	List<string> PropertyOverrides { get; set; }
	Realm Realm { get; set; }
	Vec2 Scale { get; set; }
}

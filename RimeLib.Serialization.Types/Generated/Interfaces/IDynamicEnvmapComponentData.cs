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

/// <summary>DynamicEnvmapComponentData, in Venice, Warsaw.</summary>
public interface IDynamicEnvmapComponentData : IComponentData
{
	/// <summary>In Venice, Warsaw.</summary>
	bool Enable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	Vec3 GroundColorEnvmap { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	Vec3 KeyColorEnvmap { get; set; }
	/// <summary>In Warsaw.</summary>
	List<uint> PropertyOverrideMasks { get; set; }
	/// <summary>In Warsaw.</summary>
	List<string> PropertyOverrides { get; set; }
	/// <summary>In Warsaw.</summary>
	Realm Realm { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	Vec3 SkyColorEnvmap { get; set; }
	/// <summary>In Warsaw.</summary>
	bool TerrainReflectionsEnable { get; set; }
}

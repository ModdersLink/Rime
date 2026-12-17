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

/// <summary>ReferenceObjectData, in Havana, Venice, Warsaw.</summary>
public interface IReferenceObjectData : IGameObjectData
{
	CtrRef<IBlueprint> Blueprint { get; set; }
	LinearTransform BlueprintTransform { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool CastReflectionEnable { get; set; }
	bool CastSunShadowEnable { get; set; }
	/// <summary>In Havana.</summary>
	bool DisableSunShadowGen3 { get; set; }
	/// <summary>In Havana.</summary>
	bool DisableSunShadowRecursive { get; set; }
	/// <summary>In Havana.</summary>
	bool ExcludeFromBatching { get; set; }
	bool Excluded { get; set; }
	CtrRef<IObjectVariation> ObjectVariation { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	RadiosityTypeOverride RadiosityTypeOverride { get; set; }
	StreamRealm StreamRealm { get; set; }
}

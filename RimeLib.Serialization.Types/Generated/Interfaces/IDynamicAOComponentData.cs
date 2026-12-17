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

/// <summary>DynamicAOComponentData, in Havana, Venice, Warsaw.</summary>
public interface IDynamicAOComponentData : IComponentData
{
	/// <summary>In Havana.</summary>
	DynamicAOType AOType { get; set; }
	bool Enable { get; set; }
	float HbaoAngleBias { get; set; }
	float HbaoAttenuation { get; set; }
	float HbaoContrast { get; set; }
	float HbaoMaxFootprintRadius { get; set; }
	float HbaoPowerExponent { get; set; }
	float HbaoRadius { get; set; }
	/// <summary>In Havana.</summary>
	Vec3 OcclusionColor { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	List<uint> PropertyOverrideMasks { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	List<string> PropertyOverrides { get; set; }
	Realm Realm { get; set; }
	float SsaoFade { get; set; }
	float SsaoMaxDistanceInner { get; set; }
	float SsaoMaxDistanceOuter { get; set; }
	float SsaoRadius { get; set; }
}

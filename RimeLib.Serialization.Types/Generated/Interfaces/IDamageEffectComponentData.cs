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

/// <summary>DamageEffectComponentData, in Havana, Venice, Warsaw.</summary>
public interface IDamageEffectComponentData : IComponentData
{
	Vec4 BottomDamage { get; set; }
	bool DebugDamage { get; set; }
	float EndCriticalEffectHealthThreshold { get; set; }
	float FallofTime { get; set; }
	float FrameWidth { get; set; }
	float InnerFrameOpacity { get; set; }
	Vec4 LeftDamage { get; set; }
	float MaxOpacityDamagePercentage { get; set; }
	float MinDamagePercentageThreshold { get; set; }
	float OuterFrameOpacity { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	List<uint> PropertyOverrideMasks { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	List<string> PropertyOverrides { get; set; }
	Realm Realm { get; set; }
	Vec4 RightDamage { get; set; }
	CtrRef<ISurfaceShaderBaseAsset> Shader { get; set; }
	float StartCriticalEffectHealthThreshold { get; set; }
	Vec4 TopDamage { get; set; }
}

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

/// <summary>SoldierDecalComponentData, in Havana, Venice, Warsaw.</summary>
public interface ISoldierDecalComponentData : IComponentData
{
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IDecalTemplateData> BulletHitDecal { get; set; }
	CtrRef<IDecalTemplateData> PoolDecal { get; set; }
	float PoolRayLength { get; set; }
	float PoolRayYOffset { get; set; }
	CtrRef<IDecalTemplateData> SplashDecal { get; set; }
	float SplashRayLength { get; set; }
}

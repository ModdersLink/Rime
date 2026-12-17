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

/// <summary>LightEffectEntityData, in Havana, Warsaw.</summary>
public interface ILightEffectEntityData : IEffectEntityData, IDataBusPeer
{
	/// <summary>In Havana, Warsaw.</summary>
	/// <summary>Inherited from two bases; this one name reaches both.</summary>
	new uint Flags { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	Vec4 IntensityCurve { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float IntensityMax { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float IntensityMin { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float Lifetime { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<ILocalLightEntityData> Light { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool LocalPlayerOnly { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool Looping { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float RandomIntensityMax { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float RandomIntensityMin { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IQualityScalableFloat SpawnProbability { get; set; }
}

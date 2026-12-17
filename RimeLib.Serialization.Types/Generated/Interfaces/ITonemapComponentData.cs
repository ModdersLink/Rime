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

/// <summary>TonemapComponentData, in Havana, Venice, Warsaw.</summary>
public interface ITonemapComponentData : IComponentData
{
	/// <summary>In Havana.</summary>
	float BloomDetailFalloff { get; set; }
	/// <summary>In Havana.</summary>
	float BloomDetailScale { get; set; }
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> BloomDetailTexture { get; set; }
	Vec3 BloomScale { get; set; }
	bool ChromostereopsisEnable { get; set; }
	float ChromostereopsisOffset { get; set; }
	float ChromostereopsisScale { get; set; }
	float ExposureAdjustTime { get; set; }
	float MaxExposure { get; set; }
	float MiddleGray { get; set; }
	float MinExposure { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	List<uint> PropertyOverrideMasks { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	List<string> PropertyOverrides { get; set; }
	Realm Realm { get; set; }
	TonemapMethod TonemapMethod { get; set; }
}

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

/// <summary>ColorCorrectionComponentData, in Havana, Venice, Warsaw.</summary>
public interface IColorCorrectionComponentData : IComponentData
{
	Vec3 Brightness { get; set; }
	bool ColorGradingEnable { get; set; }
	CtrRef<ITextureAsset> ColorGradingTexture { get; set; }
	Vec3 Contrast { get; set; }
	bool Enable { get; set; }
	float Hue { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	List<uint> PropertyOverrideMasks { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	List<string> PropertyOverrides { get; set; }
	Realm Realm { get; set; }
	Vec3 Saturation { get; set; }
}

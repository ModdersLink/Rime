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

/// <summary>DofComponentData, in Havana, Venice, Warsaw.</summary>
public interface IDofComponentData : IComponentData
{
	float BlurAdd { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float BlurFactor { get; set; }
	/// <summary>In Venice.</summary>
	BlurFilter BlurFilter { get; set; }
	/// <summary>In Venice.</summary>
	float BlurFilterDeviation { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool DebugDrawFocusPlane { get; set; }
	/// <summary>In Venice.</summary>
	float DiffusionDofAperture { get; set; }
	/// <summary>In Venice.</summary>
	bool DiffusionDofEnable { get; set; }
	/// <summary>In Venice.</summary>
	float DiffusionDofFocalLength { get; set; }
	bool Enable { get; set; }
	/// <summary>In Venice.</summary>
	float FarDistanceScale { get; set; }
	float FocusDistance { get; set; }
	/// <summary>In Havana.</summary>
	bool Gen3Disable { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float HipToIronsightsFade { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool IronsightsDofActive { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool IronsightsDofCircleBlur { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float IronsightsDofCircleDistance { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float IronsightsDofStartFade { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float IronsightsFocalDistance { get; set; }
	/// <summary>In Venice.</summary>
	float NearDistanceScale { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	List<uint> PropertyOverrideMasks { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	List<string> PropertyOverrides { get; set; }
	Realm Realm { get; set; }
	/// <summary>In Venice.</summary>
	float Scale { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	BlurFilter SimpleDofBlurFilter { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float SimpleDofFarEnd { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float SimpleDofFarStart { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float SimpleDofMaxBlur { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float SimpleDofNearEnd { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float SimpleDofNearStart { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<ITextureAsset> SpriteDofBokehTexture { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float SpriteDofFarEnd { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float SpriteDofFarStart { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float SpriteDofMaxBlur { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float SpriteDofNearEnd { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float SpriteDofNearStart { get; set; }
}

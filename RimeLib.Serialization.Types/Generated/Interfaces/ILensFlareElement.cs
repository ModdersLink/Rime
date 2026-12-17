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

/// <summary>LensFlareElement, in Havana, Venice, Warsaw.</summary>
public interface ILensFlareElement : IEbxSerializable
{
	Vec4 AlphaAngleCurve { get; set; }
	Vec4 AlphaCamDistCurve { get; set; }
	float AlphaCamDistMax { get; set; }
	Vec4 AlphaOccluderCurve { get; set; }
	Vec4 AlphaScreenPosCurve { get; set; }
	/// <summary>In Havana.</summary>
	Vec4 AlphaTimeCurve { get; set; }
	/// <summary>In Havana.</summary>
	float AlphaTimeCurveLength { get; set; }
	/// <summary>In Havana.</summary>
	bool AlphaTimeCurveLoop { get; set; }
	float RayDistance { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool RotationAlignedToRay { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	Vec4 RotationDistCurve { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float RotationDistMultiplier { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float RotationLocal { get; set; }
	CtrRef<ISurfaceShaderBaseAsset> Shader { get; set; }
	Vec2 Size { get; set; }
	Vec4 SizeAngleCurve { get; set; }
	Vec4 SizeCamDistCurve { get; set; }
	float SizeCamDistMax { get; set; }
	Vec4 SizeOccluderCurve { get; set; }
	Vec4 SizeScreenPosCurve { get; set; }
}

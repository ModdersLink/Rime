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

/// <summary>SunFlareComponentData, in Havana, Venice, Warsaw.</summary>
public interface ISunFlareComponentData : IComponentData
{
	bool DebugDrawOccluder { get; set; }
	Vec4 Element1AlphaOccluderCurve { get; set; }
	Vec4 Element1AlphaScreenPosCurve { get; set; }
	bool Element1Enable { get; set; }
	float Element1RayDistance { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool Element1RotationAlignedToRay { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	Vec4 Element1RotationDistCurve { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float Element1RotationDistMultiplier { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float Element1RotationLocal { get; set; }
	CtrRef<ISurfaceShaderBaseAsset> Element1Shader { get; set; }
	Vec2 Element1Size { get; set; }
	Vec4 Element1SizeOccluderCurve { get; set; }
	Vec4 Element1SizeScreenPosCurve { get; set; }
	Vec4 Element2AlphaOccluderCurve { get; set; }
	Vec4 Element2AlphaScreenPosCurve { get; set; }
	bool Element2Enable { get; set; }
	float Element2RayDistance { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool Element2RotationAlignedToRay { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	Vec4 Element2RotationDistCurve { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float Element2RotationDistMultiplier { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float Element2RotationLocal { get; set; }
	CtrRef<ISurfaceShaderBaseAsset> Element2Shader { get; set; }
	Vec2 Element2Size { get; set; }
	Vec4 Element2SizeOccluderCurve { get; set; }
	Vec4 Element2SizeScreenPosCurve { get; set; }
	Vec4 Element3AlphaOccluderCurve { get; set; }
	Vec4 Element3AlphaScreenPosCurve { get; set; }
	bool Element3Enable { get; set; }
	float Element3RayDistance { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool Element3RotationAlignedToRay { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	Vec4 Element3RotationDistCurve { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float Element3RotationDistMultiplier { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float Element3RotationLocal { get; set; }
	CtrRef<ISurfaceShaderBaseAsset> Element3Shader { get; set; }
	Vec2 Element3Size { get; set; }
	Vec4 Element3SizeOccluderCurve { get; set; }
	Vec4 Element3SizeScreenPosCurve { get; set; }
	Vec4 Element4AlphaOccluderCurve { get; set; }
	Vec4 Element4AlphaScreenPosCurve { get; set; }
	bool Element4Enable { get; set; }
	float Element4RayDistance { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool Element4RotationAlignedToRay { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	Vec4 Element4RotationDistCurve { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float Element4RotationDistMultiplier { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float Element4RotationLocal { get; set; }
	CtrRef<ISurfaceShaderBaseAsset> Element4Shader { get; set; }
	Vec2 Element4Size { get; set; }
	Vec4 Element4SizeOccluderCurve { get; set; }
	Vec4 Element4SizeScreenPosCurve { get; set; }
	Vec4 Element5AlphaOccluderCurve { get; set; }
	Vec4 Element5AlphaScreenPosCurve { get; set; }
	bool Element5Enable { get; set; }
	float Element5RayDistance { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool Element5RotationAlignedToRay { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	Vec4 Element5RotationDistCurve { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float Element5RotationDistMultiplier { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float Element5RotationLocal { get; set; }
	CtrRef<ISurfaceShaderBaseAsset> Element5Shader { get; set; }
	Vec2 Element5Size { get; set; }
	Vec4 Element5SizeOccluderCurve { get; set; }
	Vec4 Element5SizeScreenPosCurve { get; set; }
	bool Enable { get; set; }
	float OccluderSize { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	List<uint> PropertyOverrideMasks { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	List<string> PropertyOverrides { get; set; }
	Realm Realm { get; set; }
	/// <summary>In Havana.</summary>
	Vec4 ShaderParam0 { get; set; }
	/// <summary>In Havana.</summary>
	Vec4 ShaderParam1 { get; set; }
	/// <summary>In Havana.</summary>
	Vec4 ShaderParam2 { get; set; }
	/// <summary>In Havana.</summary>
	Vec4 ShaderParam3 { get; set; }
}

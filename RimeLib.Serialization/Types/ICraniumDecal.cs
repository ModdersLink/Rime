///////////////////////////////////////////////////////////////
//                                                           //
// This is an automatically generated file.                  //
// Do *NOT* modify unless you really know what you're doing. //
//                                                           //
///////////////////////////////////////////////////////////////

using System;
using System.Collections.Generic;
using RimeLib.Frostbite.Core;

namespace Rime.Serialization.Types
{
	/// <summary>
	/// CraniumDecal, declared in FC25, FC26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in FC25, FC26.<br/>
	/// </remarks>
	public interface ICraniumDecal :
		ICraniumDecalBase
	{
		/// <summary>
		/// The type of CraniumDecal.DecalId, which differs between games.
		/// </summary>
		/// <remarks>
		/// string: 'CString' from FC25.<br/>
		/// ICraniumDecalId?: 'CraniumDecalId' from FC26.<br/>
		/// </remarks>
		public union DecalIdUnion(string, ICraniumDecalId?);

		/// <summary>
		/// The type of CraniumDecal.Height, which differs between games.
		/// </summary>
		/// <remarks>
		/// ICraniumTextureAsset?: 'CraniumTextureAsset' from FC25.<br/>
		/// IAtgTextureAsset?: 'AtgTextureAsset' from FC26.<br/>
		/// </remarks>
		public union HeightUnion(ICraniumTextureAsset?, IAtgTextureAsset?);

		/// <summary>
		/// The type of CraniumDecal.Coeff, which differs between games.
		/// </summary>
		/// <remarks>
		/// ICraniumTextureAsset?: 'CraniumTextureAsset' from FC25.<br/>
		/// IAtgTextureAssetSwizzled?: 'AtgTextureAssetSwizzled' from FC26.<br/>
		/// </remarks>
		public union CoeffUnion(ICraniumTextureAsset?, IAtgTextureAssetSwizzled?);

		/// <summary>
		/// The type of CraniumDecal.Albedo, which differs between games.
		/// </summary>
		/// <remarks>
		/// ICraniumTextureAsset?: 'CraniumTextureAsset' from FC25.<br/>
		/// IAtgTextureAssetSwizzled?: 'AtgTextureAssetSwizzled' from FC26.<br/>
		/// </remarks>
		public union AlbedoUnion(ICraniumTextureAsset?, IAtgTextureAssetSwizzled?);

		/// <summary>
		/// The type of CraniumDecal.Normal, which differs between games.
		/// </summary>
		/// <remarks>
		/// ICraniumTextureAsset?: 'CraniumTextureAsset' from FC25.<br/>
		/// IAtgTextureAsset?: 'AtgTextureAsset' from FC26.<br/>
		/// </remarks>
		public union NormalUnion(ICraniumTextureAsset?, IAtgTextureAsset?);

		/// <remarks>
		/// DecalId: 'CString' in FC25, 'CraniumDecalId' in FC26.<br/>
		/// Flags: LayoutImmutable in FC25, none in FC26.<br/>
		/// Default: "" in FC25.<br/>
		/// </remarks>
		DecalIdUnion DecalId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Height: 'CraniumTextureAsset' in FC25, 'AtgTextureAsset' in FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		HeightUnion Height
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Mask: 'CraniumTextureAsset' in FC25.<br/>
		/// Flags: none in FC25.<br/>
		/// </remarks>
		ICraniumTextureAsset? Mask
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Coeff: 'CraniumTextureAsset' in FC25, 'AtgTextureAssetSwizzled' in FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		CoeffUnion Coeff
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Albedo: 'CraniumTextureAsset' in FC25, 'AtgTextureAssetSwizzled' in FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		AlbedoUnion Albedo
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Normal: 'CraniumTextureAsset' in FC25, 'AtgTextureAsset' in FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		NormalUnion Normal
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NormalTile: 'CraniumTilingParameters' in FC25.<br/>
		/// Flags: Blittable in FC25.<br/>
		/// Default: { TilingOffset: { x: 0.0, y: 0.0 }, TilingScale: { x: 1.0, y: 1.0 }, TilingEnabled: false } in FC25.<br/>
		/// </remarks>
		ICraniumTilingParameters NormalTile
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AlbedoTile: 'CraniumTilingParameters' in FC25, FC26.<br/>
		/// Flags: Blittable in FC25, FC26.<br/>
		/// Default: { TilingOffset: { x: 0.0, y: 0.0 }, TilingScale: { x: 1.0, y: 1.0 }, TilingEnabled: false } in FC25, FC26.<br/>
		/// </remarks>
		ICraniumTilingParameters AlbedoTile
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CoeffTile: 'CraniumTilingParameters' in FC25, FC26.<br/>
		/// Flags: Blittable in FC25, FC26.<br/>
		/// Default: { TilingOffset: { x: 0.0, y: 0.0 }, TilingScale: { x: 1.0, y: 1.0 }, TilingEnabled: false } in FC25, FC26.<br/>
		/// </remarks>
		ICraniumTilingParameters CoeffTile
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HeightTile: 'CraniumTilingParameters' in FC25.<br/>
		/// Flags: Blittable in FC25.<br/>
		/// Default: { TilingOffset: { x: 0.0, y: 0.0 }, TilingScale: { x: 1.0, y: 1.0 }, TilingEnabled: false } in FC25.<br/>
		/// </remarks>
		ICraniumTilingParameters HeightTile
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DefaultScale: 'Vec2' in FC25.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in FC25.<br/>
		/// Default: { x: 1.0, y: 1.0 } in FC25.<br/>
		/// </remarks>
		IVec2 DefaultScale
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaskMode: 'CraniumTextureMaskMode' in FC25.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25.<br/>
		/// Default: 0 in FC25.<br/>
		/// </remarks>
		CraniumTextureMaskMode MaskMode
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ProjectionParams: 'AtgProjectionParams' in FC26.<br/>
		/// Flags: Blittable in FC26.<br/>
		/// Default: { Transform: { Upward: { x: 0.0, y: 0.0, z: 0.0 }, Translation: { x: 0.0, y: 0.0, z: 0.0 }, Forward: { x: 0.0, y: 0.0, z: 1.0 }, Scale: { x: 1.0, y: 1.0 }, Rotation: 0.0, DistanceScale: 1.0 }, FadingDegrees: 0.0 } in FC26.<br/>
		/// </remarks>
		IAtgProjectionParams ProjectionParams
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// QuadParams: 'AtgQuadParams' in FC26.<br/>
		/// Flags: none in FC26.<br/>
		/// Default: { UvRegionId: null, Transform: { Translation: { x: 0.0, y: 0.0 }, Scale: { x: 1.0, y: 1.0 }, Rotation: 0.0 }, DefaultScale: { x: 1.0, y: 1.0 } } in FC26.<br/>
		/// </remarks>
		IAtgQuadParams QuadParams
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SurfaceTypeId: 'AtgSurfaceTypeId' in FC26.<br/>
		/// Flags: none in FC26.<br/>
		/// </remarks>
		IAtgSurfaceTypeId? SurfaceTypeId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SecondaryMask: 'AtgTextureAsset' in FC26.<br/>
		/// Flags: none in FC26.<br/>
		/// </remarks>
		IAtgTextureAsset? SecondaryMask
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PrimaryMask: 'AtgTextureAsset' in FC26.<br/>
		/// Flags: none in FC26.<br/>
		/// </remarks>
		IAtgTextureAsset? PrimaryMask
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CraniumMaterialRecipe: 'CraniumMaterialRecipe' in FC26.<br/>
		/// Flags: none in FC26.<br/>
		/// </remarks>
		ICraniumMaterialRecipe? CraniumMaterialRecipe
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NormalHeightTile: 'CraniumTilingParameters' in FC26.<br/>
		/// Flags: Blittable in FC26.<br/>
		/// Default: { TilingOffset: { x: 0.0, y: 0.0 }, TilingScale: { x: 1.0, y: 1.0 }, TilingEnabled: false } in FC26.<br/>
		/// </remarks>
		ICraniumTilingParameters NormalHeightTile
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SecondaryMaskChannel: 'CraniumTextureRGBAChannel' in FC26.<br/>
		/// Flags: Blittable in FC26.<br/>
		/// Default: 0 in FC26.<br/>
		/// </remarks>
		CraniumTextureRGBAChannel SecondaryMaskChannel
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SecondaryMaskMode: 'CraniumTextureMaskMode' in FC26.<br/>
		/// Flags: Blittable in FC26.<br/>
		/// Default: 0 in FC26.<br/>
		/// </remarks>
		CraniumTextureMaskMode SecondaryMaskMode
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TransformType: 'AtgDecalTransformType' in FC26.<br/>
		/// Flags: Blittable in FC26.<br/>
		/// Default: 0 in FC26.<br/>
		/// </remarks>
		AtgDecalTransformType TransformType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AlphaCutout: 'Float32' in FC26.<br/>
		/// Flags: Blittable in FC26.<br/>
		/// Default: 0.0 in FC26.<br/>
		/// </remarks>
		float AlphaCutout
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PrimaryMaskChannel: 'CraniumTextureRGBAChannel' in FC26.<br/>
		/// Flags: Blittable in FC26.<br/>
		/// Default: 0 in FC26.<br/>
		/// </remarks>
		CraniumTextureRGBAChannel PrimaryMaskChannel
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PrimaryMaskMode: 'CraniumTextureMaskMode' in FC26.<br/>
		/// Flags: Blittable in FC26.<br/>
		/// Default: 0 in FC26.<br/>
		/// </remarks>
		CraniumTextureMaskMode PrimaryMaskMode
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SourceType: 'AtgDecalSourceType' in FC26.<br/>
		/// Flags: Blittable in FC26.<br/>
		/// Default: 0 in FC26.<br/>
		/// </remarks>
		AtgDecalSourceType SourceType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

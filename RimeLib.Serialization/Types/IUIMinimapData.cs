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
	/// UIMinimapData, declared in Casablanca, DAI, Glacier, Havana, Kingston, MOHW, PVZGW1, Tunguska, Venice, Warsaw.
	/// </summary>
	/// <remarks>
	/// Flags: Blittable | Homogeneous | ValueType in Casablanca, ValueType in DAI, MOHW, Venice, Blittable | ValueType in Glacier, Havana, Kingston, PVZGW1, Tunguska, Warsaw.<br/>
	/// </remarks>
	public interface IUIMinimapData
	{
		/// <summary>
		/// The type of UIMinimapData.FadeTexture, which differs between games.
		/// </summary>
		/// <remarks>
		/// ITextureAsset?: 'TextureAsset' from DAI, Venice.<br/>
		/// IDataContainer?: 'DataContainer' from MOHW.<br/>
		/// </remarks>
		public union FadeTextureUnion(ITextureAsset?, IDataContainer?);

		/// <summary>
		/// The type of UIMinimapData.AirRadarFadeTexture, which differs between games.
		/// </summary>
		/// <remarks>
		/// ITextureAsset?: 'TextureAsset' from DAI, Venice.<br/>
		/// IDataContainer?: 'DataContainer' from MOHW.<br/>
		/// </remarks>
		public union AirRadarFadeTextureUnion(ITextureAsset?, IDataContainer?);

		/// <summary>
		/// The type of UIMinimapData.CombatAreaMultiplyTexture, which differs between games.
		/// </summary>
		/// <remarks>
		/// ITextureAsset?: 'TextureAsset' from DAI, Venice.<br/>
		/// IDataContainer?: 'DataContainer' from MOHW.<br/>
		/// </remarks>
		public union CombatAreaMultiplyTextureUnion(ITextureAsset?, IDataContainer?);

		/// <remarks>
		/// WorldRotation: 'Float32' in Casablanca, DAI, Glacier, Havana, Kingston, MOHW, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, DAI, Havana, Kingston, MOHW, PVZGW1, Tunguska, Venice, Warsaw, Blittable in Glacier.<br/>
		/// Default: 0.0 in Casablanca, DAI, Glacier, Havana, Kingston, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// </remarks>
		float WorldRotation
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AirRadarRange: 'Float32' in Casablanca, DAI, Glacier, Havana, Kingston, MOHW, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, DAI, Havana, Kingston, MOHW, PVZGW1, Tunguska, Venice, Warsaw, Blittable in Glacier.<br/>
		/// Default: 700.0 in Casablanca, DAI, Glacier, Havana, Kingston, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// </remarks>
		float AirRadarRange
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Detail: 'UIMinimapDistanceFieldParams' in DAI, MOHW, Venice.<br/>
		/// Flags: none in DAI, MOHW, Venice.<br/>
		/// Default: { ColorTint: { x: 1.0, y: 1.0, z: 1.0, w: 1.0 }, OutlineColor: { x: 1.0, y: 1.0, z: 1.0, w: 1.0 }, DistanceField: null, AlphaThreshold: 0.496, DistanceScale: 5.0, OutlineInner: 0.0, OutlineOuter: 0.0 } in DAI, { ColorTint: { x: 1.0, y: 1.0, z: 1.0, w: 1.0 }, OutlineColor: { x: 1.0, y: 1.0, z: 1.0, w: 1.0 }, DistanceScale: 5.0, AlphaThreshold: 0.496, OutlineInner: 0.0, OutlineOuter: 0.0, DistanceField: null } in Venice.<br/>
		/// </remarks>
		IUIMinimapDistanceFieldParams Detail
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Vegetation: 'UIMinimapDistanceFieldParams' in DAI, MOHW, Venice.<br/>
		/// Flags: none in DAI, MOHW, Venice.<br/>
		/// Default: { ColorTint: { x: 1.0, y: 1.0, z: 1.0, w: 1.0 }, OutlineColor: { x: 1.0, y: 1.0, z: 1.0, w: 1.0 }, DistanceField: null, AlphaThreshold: 0.496, DistanceScale: 5.0, OutlineInner: 0.0, OutlineOuter: 0.0 } in DAI, { ColorTint: { x: 1.0, y: 1.0, z: 1.0, w: 1.0 }, OutlineColor: { x: 1.0, y: 1.0, z: 1.0, w: 1.0 }, DistanceScale: 5.0, AlphaThreshold: 0.496, OutlineInner: 0.0, OutlineOuter: 0.0, DistanceField: null } in Venice.<br/>
		/// </remarks>
		IUIMinimapDistanceFieldParams Vegetation
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CombatAreaColor: 'Vec4' in DAI, MOHW, Venice.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in DAI, MOHW, Venice.<br/>
		/// Default: { x: 1.0, y: 1.0, z: 1.0, w: 1.0 } in DAI, Venice.<br/>
		/// </remarks>
		IVec4 CombatAreaColor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FadeTexture: 'TextureAsset' in DAI, Venice, 'DataContainer' in MOHW.<br/>
		/// Flags: none in DAI, MOHW, Venice.<br/>
		/// </remarks>
		FadeTextureUnion FadeTexture
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AirRadarFadeTexture: 'TextureAsset' in DAI, Venice, 'DataContainer' in MOHW.<br/>
		/// Flags: none in DAI, MOHW, Venice.<br/>
		/// </remarks>
		AirRadarFadeTextureUnion AirRadarFadeTexture
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WorldCenter: 'Vec2' in DAI, MOHW, Venice.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in DAI, MOHW, Venice.<br/>
		/// Default: { x: 0.0, y: 0.0 } in DAI, Venice.<br/>
		/// </remarks>
		IVec2 WorldCenter
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WorldSize: 'Float32' in DAI, MOHW, Venice.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI, MOHW, Venice.<br/>
		/// Default: 4096.0 in DAI, Venice.<br/>
		/// </remarks>
		float WorldSize
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WorldRange: 'Float32' in DAI, MOHW, Venice.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI, MOHW, Venice.<br/>
		/// Default: 100.0 in DAI, Venice.<br/>
		/// </remarks>
		float WorldRange
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CombatAreaFadeSpeed: 'Float32' in DAI, MOHW, Venice.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI, MOHW, Venice.<br/>
		/// Default: 1.0 in DAI, Venice.<br/>
		/// </remarks>
		float CombatAreaFadeSpeed
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CombatAreaAlphaThreshold: 'Float32' in DAI, MOHW, Venice.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI, MOHW, Venice.<br/>
		/// Default: 0.496 in DAI, Venice.<br/>
		/// </remarks>
		float CombatAreaAlphaThreshold
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CombatAreaDistanceScale: 'Float32' in DAI, MOHW, Venice.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI, MOHW, Venice.<br/>
		/// Default: 5.0 in DAI, Venice.<br/>
		/// </remarks>
		float CombatAreaDistanceScale
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CombatAreaMultiplyTexture: 'TextureAsset' in DAI, Venice, 'DataContainer' in MOHW.<br/>
		/// Flags: none in DAI, MOHW, Venice.<br/>
		/// </remarks>
		CombatAreaMultiplyTextureUnion CombatAreaMultiplyTexture
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CombatAreaMultiplyWrapAmount: 'Vec2' in DAI, MOHW, Venice.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in DAI, MOHW, Venice.<br/>
		/// Default: { x: 30.0, y: 30.0 } in DAI, Venice.<br/>
		/// </remarks>
		IVec2 CombatAreaMultiplyWrapAmount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseCombatAreaTexture: 'Boolean' in DAI, MOHW, Venice.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI, MOHW, Venice.<br/>
		/// Default: true in DAI, Venice.<br/>
		/// </remarks>
		bool UseCombatAreaTexture
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CameraLowLimit: 'Float32' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 50.0 in Glacier.<br/>
		/// </remarks>
		float CameraLowLimit
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CameraZoomSafetySpan: 'Float32' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 50.0 in Glacier.<br/>
		/// </remarks>
		float CameraZoomSafetySpan
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CameraHighLimit: 'Float32' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 1000.0 in Glacier.<br/>
		/// </remarks>
		float CameraHighLimit
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseAutomaticCameraZoomLimits: 'Boolean' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: true in Glacier.<br/>
		/// </remarks>
		bool UseAutomaticCameraZoomLimits
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DetailTextureTint: 'Vec4' in Venice.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Venice.<br/>
		/// Default: { x: 1.0, y: 1.0, z: 1.0, w: 1.0 } in Venice.<br/>
		/// </remarks>
		IVec4 DetailTextureTint
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StreamingMinimapDelay: 'Float32' in Venice.<br/>
		/// Flags: Blittable | LayoutImmutable in Venice.<br/>
		/// Default: 1.0 in Venice.<br/>
		/// </remarks>
		float StreamingMinimapDelay
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DetailTexture: 'TextureAsset' in Venice.<br/>
		/// Flags: none in Venice.<br/>
		/// </remarks>
		ITextureAsset? DetailTexture
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StreamingMinimapTransitionSpeed: 'Float32' in Venice.<br/>
		/// Flags: Blittable | LayoutImmutable in Venice.<br/>
		/// Default: 1.0 in Venice.<br/>
		/// </remarks>
		float StreamingMinimapTransitionSpeed
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CombatAreaScale: 'Float32' in Venice.<br/>
		/// Flags: Blittable | LayoutImmutable in Venice.<br/>
		/// Default: 1.0 in Venice.<br/>
		/// </remarks>
		float CombatAreaScale
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseStreamingMinimap: 'Boolean' in Venice.<br/>
		/// Flags: Blittable | LayoutImmutable in Venice.<br/>
		/// Default: false in Venice.<br/>
		/// </remarks>
		bool UseStreamingMinimap
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

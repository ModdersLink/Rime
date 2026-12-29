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
	/// WorldRenderLevelDescriptionComponent, declared in Casablanca, Incom, Tunguska, Walrus, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Incom, Tunguska, Walrus, Whiteshark.<br/>
	/// </remarks>
	public interface IWorldRenderLevelDescriptionComponent :
		ILevelDescriptionComponent
	{
		/// <remarks>
		/// ShadowmapSliceCountOffset: 'PlatformScalableInt' in Casablanca, Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | Homogeneous in Casablanca, Incom, Walrus, Blittable in Tunguska, Whiteshark.<br/>
		/// Default: { Default: 0, Xenon: 0, Ps3: 0, Gen4a: 0, Gen4b: 0, Android: 0, iOS: 0, OSX: 0, Linux: 0 } in Casablanca, Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		IPlatformScalableInt ShadowmapSliceCountOffset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ShadowmapSliceCountMin: 'PlatformScalableInt' in Casablanca, Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | Homogeneous in Casablanca, Incom, Walrus, Blittable in Tunguska, Whiteshark.<br/>
		/// Default: { Default: 0, Xenon: 0, Ps3: 0, Gen4a: 0, Gen4b: 0, Android: 0, iOS: 0, OSX: 0, Linux: 0 } in Casablanca, Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		IPlatformScalableInt ShadowmapSliceCountMin
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ShadowmapSliceCountMax: 'PlatformScalableInt' in Casablanca, Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | Homogeneous in Casablanca, Incom, Walrus, Blittable in Tunguska, Whiteshark.<br/>
		/// Default: { Default: -1, Xenon: -1, Ps3: -1, Gen4a: -1, Gen4b: -1, Android: -1, iOS: -1, OSX: -1, Linux: -1 } in Casablanca, Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		IPlatformScalableInt ShadowmapSliceCountMax
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ShadowmapResolution: 'PlatformScalableInt' in Casablanca, Whiteshark.<br/>
		/// Flags: Blittable | Homogeneous in Casablanca, Blittable in Whiteshark.<br/>
		/// Default: { Default: 0, Xenon: 0, Ps3: 0, Gen4a: 0, Gen4b: 0, Android: 0, iOS: 0, OSX: 0, Linux: 0 } in Casablanca, Whiteshark.<br/>
		/// </remarks>
		IPlatformScalableInt ShadowmapResolution
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ForceSpriteDoF: 'Boolean' in Casablanca.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca.<br/>
		/// Default: false in Casablanca.<br/>
		/// </remarks>
		bool ForceSpriteDoF
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ShadowmapSliceResolutionScale: 'PlatformScalableFloat' in Incom, Walrus.<br/>
		/// Flags: Blittable | Homogeneous in Incom, Walrus.<br/>
		/// Default: { Default: -1.0, Xenon: -1.0, Ps3: -1.0, Gen4a: -1.0, Gen4b: -1.0, Android: -1.0, iOS: -1.0, OSX: -1.0, Linux: -1.0 } in Incom, Walrus.<br/>
		/// </remarks>
		IPlatformScalableFloat ShadowmapSliceResolutionScale
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SpotlightShadowCount: 'PlatformScalableInt' in Walrus.<br/>
		/// Flags: Blittable | Homogeneous in Walrus.<br/>
		/// Default: { Default: -1, Xenon: -1, Ps3: -1, Gen4a: -1, Gen4b: -1, Android: -1, iOS: -1, OSX: -1, Linux: -1 } in Walrus.<br/>
		/// </remarks>
		IPlatformScalableInt SpotlightShadowCount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TransparentDofEnable: 'PlatformScalableInt' in Walrus.<br/>
		/// Flags: Blittable | Homogeneous in Walrus.<br/>
		/// Default: { Default: -1, Xenon: -1, Ps3: -1, Gen4a: -1, Gen4b: -1, Android: -1, iOS: -1, OSX: -1, Linux: -1 } in Walrus.<br/>
		/// </remarks>
		IPlatformScalableInt TransparentDofEnable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SpriteDofEnable: 'PlatformScalableInt' in Walrus.<br/>
		/// Flags: Blittable | Homogeneous in Walrus.<br/>
		/// Default: { Default: -1, Xenon: -1, Ps3: -1, Gen4a: -1, Gen4b: -1, Android: -1, iOS: -1, OSX: -1, Linux: -1 } in Walrus.<br/>
		/// </remarks>
		IPlatformScalableInt SpriteDofEnable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SpriteDofMaxRadiusGatherPass: 'PlatformScalableFloat' in Walrus.<br/>
		/// Flags: Blittable | Homogeneous in Walrus.<br/>
		/// Default: { Default: -1.0, Xenon: -1.0, Ps3: -1.0, Gen4a: -1.0, Gen4b: -1.0, Android: -1.0, iOS: -1.0, OSX: -1.0, Linux: -1.0 } in Walrus.<br/>
		/// </remarks>
		IPlatformScalableFloat SpriteDofMaxRadiusGatherPass
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LocalPlanarReflectionsEnable: 'PlatformScalableInt' in Walrus.<br/>
		/// Flags: Blittable | Homogeneous in Walrus.<br/>
		/// Default: { Default: -1, Xenon: -1, Ps3: -1, Gen4a: -1, Gen4b: -1, Android: -1, iOS: -1, OSX: -1, Linux: -1 } in Walrus.<br/>
		/// </remarks>
		IPlatformScalableInt LocalPlanarReflectionsEnable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LocalPlanarReflectionConvolutionEnable: 'PlatformScalableInt' in Walrus.<br/>
		/// Flags: Blittable | Homogeneous in Walrus.<br/>
		/// Default: { Default: -1, Xenon: -1, Ps3: -1, Gen4a: -1, Gen4b: -1, Android: -1, iOS: -1, OSX: -1, Linux: -1 } in Walrus.<br/>
		/// </remarks>
		IPlatformScalableInt LocalPlanarReflectionConvolutionEnable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LocalPlanarReflectionForceLowestLodEnable: 'PlatformScalableInt' in Walrus.<br/>
		/// Flags: Blittable | Homogeneous in Walrus.<br/>
		/// Default: { Default: -1, Xenon: -1, Ps3: -1, Gen4a: -1, Gen4b: -1, Android: -1, iOS: -1, OSX: -1, Linux: -1 } in Walrus.<br/>
		/// </remarks>
		IPlatformScalableInt LocalPlanarReflectionForceLowestLodEnable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LocalLightShadowAtlasSlotCount: 'PlatformScalableInt' in Walrus.<br/>
		/// Flags: Blittable | Homogeneous in Walrus.<br/>
		/// Default: { Default: -1, Xenon: -1, Ps3: -1, Gen4a: -1, Gen4b: -1, Android: -1, iOS: -1, OSX: -1, Linux: -1 } in Walrus.<br/>
		/// </remarks>
		IPlatformScalableInt LocalLightShadowAtlasSlotCount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LocalLightShadowAtlasSlotResolution: 'PlatformScalableInt' in Walrus.<br/>
		/// Flags: Blittable | Homogeneous in Walrus.<br/>
		/// Default: { Default: -1, Xenon: -1, Ps3: -1, Gen4a: -1, Gen4b: -1, Android: -1, iOS: -1, OSX: -1, Linux: -1 } in Walrus.<br/>
		/// </remarks>
		IPlatformScalableInt LocalLightShadowAtlasSlotResolution
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LocalLightShadowResolutionHigh: 'PlatformScalableInt' in Walrus.<br/>
		/// Flags: Blittable | Homogeneous in Walrus.<br/>
		/// Default: { Default: -1, Xenon: -1, Ps3: -1, Gen4a: -1, Gen4b: -1, Android: -1, iOS: -1, OSX: -1, Linux: -1 } in Walrus.<br/>
		/// </remarks>
		IPlatformScalableInt LocalLightShadowResolutionHigh
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LocalLightShadowResolutionUltra: 'PlatformScalableInt' in Walrus.<br/>
		/// Flags: Blittable | Homogeneous in Walrus.<br/>
		/// Default: { Default: -1, Xenon: -1, Ps3: -1, Gen4a: -1, Gen4b: -1, Android: -1, iOS: -1, OSX: -1, Linux: -1 } in Walrus.<br/>
		/// </remarks>
		IPlatformScalableInt LocalLightShadowResolutionUltra
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ProceduralSkyReceiveHeightFog: 'PlatformScalableInt' in Walrus.<br/>
		/// Flags: Blittable | Homogeneous in Walrus.<br/>
		/// Default: { Default: -1, Xenon: -1, Ps3: -1, Gen4a: -1, Gen4b: -1, Android: -1, iOS: -1, OSX: -1, Linux: -1 } in Walrus.<br/>
		/// </remarks>
		IPlatformScalableInt ProceduralSkyReceiveHeightFog
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ScreenSpaceRaytraceQuality: 'PlatformScalableInt' in Whiteshark.<br/>
		/// Flags: Blittable in Whiteshark.<br/>
		/// Default: { Default: -1, Xenon: -1, Ps3: -1, Gen4a: -1, Gen4b: -1, Android: -1, iOS: -1, OSX: -1, Linux: -1 } in Whiteshark.<br/>
		/// </remarks>
		IPlatformScalableInt ScreenSpaceRaytraceQuality
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TAAQuality: 'PlatformScalableInt' in Whiteshark.<br/>
		/// Flags: Blittable in Whiteshark.<br/>
		/// Default: { Default: -1, Xenon: -1, Ps3: -1, Gen4a: -1, Gen4b: -1, Android: -1, iOS: -1, OSX: -1, Linux: -1 } in Whiteshark.<br/>
		/// </remarks>
		IPlatformScalableInt TAAQuality
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ScreenSpaceReflectionsEnable: 'PlatformScalableBool' in Whiteshark.<br/>
		/// Flags: Blittable in Whiteshark.<br/>
		/// Default: { Default: false, Xenon: false, Ps3: false, Gen4a: false, Gen4b: false, Android: false, iOS: false, OSX: false, Linux: false } in Whiteshark.<br/>
		/// </remarks>
		IPlatformScalableBool ScreenSpaceReflectionsEnable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ScreenSpaceRaytraceFullresEnable: 'PlatformScalableBool' in Whiteshark.<br/>
		/// Flags: Blittable in Whiteshark.<br/>
		/// Default: { Default: false, Xenon: false, Ps3: false, Gen4a: false, Gen4b: false, Android: false, iOS: false, OSX: false, Linux: false } in Whiteshark.<br/>
		/// </remarks>
		IPlatformScalableBool ScreenSpaceRaytraceFullresEnable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ThirdPersonFriendlySSREnable: 'PlatformScalableBool' in Whiteshark.<br/>
		/// Flags: Blittable in Whiteshark.<br/>
		/// Default: { Default: false, Xenon: false, Ps3: false, Gen4a: false, Gen4b: false, Android: false, iOS: false, OSX: false, Linux: false } in Whiteshark.<br/>
		/// </remarks>
		IPlatformScalableBool ThirdPersonFriendlySSREnable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SSAOEnable: 'PlatformScalableBool' in Whiteshark.<br/>
		/// Flags: Blittable in Whiteshark.<br/>
		/// Default: { Default: false, Xenon: false, Ps3: false, Gen4a: false, Gen4b: false, Android: false, iOS: false, OSX: false, Linux: false } in Whiteshark.<br/>
		/// </remarks>
		IPlatformScalableBool SSAOEnable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TAAEnable: 'PlatformScalableBool' in Whiteshark.<br/>
		/// Flags: Blittable in Whiteshark.<br/>
		/// Default: { Default: false, Xenon: false, Ps3: false, Gen4a: false, Gen4b: false, Android: false, iOS: false, OSX: false, Linux: false } in Whiteshark.<br/>
		/// </remarks>
		IPlatformScalableBool TAAEnable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

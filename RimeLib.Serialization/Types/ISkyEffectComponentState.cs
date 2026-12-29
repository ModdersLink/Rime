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
	/// SkyEffectComponentState, declared in Beyond, Contact, Excalibur, Incom, Kingston, Morrison, PVZGW3, Roboto, Talladega, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Contact, Excalibur, Incom, Kingston, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
	/// </remarks>
	public interface ISkyEffectComponentState :
		IDataContainer
	{
		/// <remarks>
		/// StaticEnvmapTexture: 'TextureBaseAsset' in Beyond, Contact, Excalibur, Incom, Kingston, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// Flags: none in Beyond, Contact, Excalibur, Incom, Kingston, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// </remarks>
		ITextureBaseAsset? StaticEnvmapTexture
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CloudLayer2: 'SkyCloudLayer' in Beyond, Contact, Excalibur, Incom, Kingston, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// Flags: none in Beyond, Contact, Excalibur, Incom, Kingston, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// Default: { Color: { x: 1.0, y: 1.0, z: 1.0 }, Texture: null, Altitude: 10000.0, SunLightIntensity: 4.0, AlphaMul: 1.0, Rotation: 0.0, AmbientLightIntensity: 0.2, TileFactor: 0.25, Speed: 0.01, SunLightPower: 50.0 } in Beyond, Excalibur, Talladega, { Color: { x: 1.0, y: 1.0, z: 1.0 }, Altitude: 10000.0, TileFactor: 0.25, Rotation: 0.0, Speed: 0.01, SunLightIntensity: 4.0, SunLightPower: 50.0, AmbientLightIntensity: 0.2, AlphaMul: 1.0, Texture: null } in Contact, { Color: { x: 1.0, y: 1.0, z: 1.0 }, Texture: null, Altitude: 10000.0, TileFactor: 0.25, Rotation: 0.0, Speed: 0.01, SunLightIntensity: 4.0, SunLightPower: 50.0, AmbientLightIntensity: 0.2, AlphaMul: 1.0 } in Incom, Walrus, { Color: { X: 1.0, Y: 1.0, Z: 1.0 }, Texture: null, Altitude: 10000.0, SunLightIntensity: 4.0, AlphaMul: 1.0, Rotation: 0.0, AmbientLightIntensity: 0.2, TileFactor: 0.25, Speed: 0.01, SunLightPower: 50.0 } in Kingston, { Color: { x: 1.0, y: 1.0, z: 1.0 }, Texture: null, Speed: 0.01, Altitude: 10000.0, SunLightPower: 50.0, AlphaMul: 1.0, SunLightIntensity: 4.0, Rotation: 0.0, AmbientLightIntensity: 0.2, TileFactor: 0.25 } in Morrison, { Color: { x: 1.0, y: 1.0, z: 1.0 }, Texture: null, TileFactor: 0.25, Rotation: 0.0, Speed: 0.01, AmbientLightIntensity: 0.2, Altitude: 10000.0, SunLightIntensity: 4.0, SunLightPower: 50.0, AlphaMul: 1.0 } in PVZGW3, { Color: { x: 1.0, y: 1.0, z: 1.0 }, Texture: null, Speed: 0.01, AlphaMul: 1.0, Rotation: 0.0, AmbientLightIntensity: 0.2, SunLightPower: 50.0, TileFactor: 0.25, SunLightIntensity: 4.0, Altitude: 10000.0 } in Roboto.<br/>
		/// </remarks>
		ISkyCloudLayer CloudLayer2
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CloudLayer1: 'SkyCloudLayer' in Beyond, Contact, Excalibur, Incom, Kingston, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// Flags: none in Beyond, Contact, Excalibur, Incom, Kingston, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// Default: { Color: { x: 1.0, y: 1.0, z: 1.0 }, Texture: null, Altitude: 10000.0, SunLightIntensity: 4.0, AlphaMul: 1.0, Rotation: 0.0, AmbientLightIntensity: 0.2, TileFactor: 0.25, Speed: 0.01, SunLightPower: 50.0 } in Beyond, Excalibur, Talladega, { Color: { x: 1.0, y: 1.0, z: 1.0 }, Altitude: 10000.0, TileFactor: 0.25, Rotation: 0.0, Speed: 0.01, SunLightIntensity: 4.0, SunLightPower: 50.0, AmbientLightIntensity: 0.2, AlphaMul: 1.0, Texture: null } in Contact, { Color: { x: 1.0, y: 1.0, z: 1.0 }, Texture: null, Altitude: 10000.0, TileFactor: 0.25, Rotation: 0.0, Speed: 0.01, SunLightIntensity: 4.0, SunLightPower: 50.0, AmbientLightIntensity: 0.2, AlphaMul: 1.0 } in Incom, Walrus, { Color: { X: 1.0, Y: 1.0, Z: 1.0 }, Texture: null, Altitude: 10000.0, SunLightIntensity: 4.0, AlphaMul: 1.0, Rotation: 0.0, AmbientLightIntensity: 0.2, TileFactor: 0.25, Speed: 0.01, SunLightPower: 50.0 } in Kingston, { Color: { x: 1.0, y: 1.0, z: 1.0 }, Texture: null, Speed: 0.01, Altitude: 10000.0, SunLightPower: 50.0, AlphaMul: 1.0, SunLightIntensity: 4.0, Rotation: 0.0, AmbientLightIntensity: 0.2, TileFactor: 0.25 } in Morrison, { Color: { x: 1.0, y: 1.0, z: 1.0 }, Texture: null, TileFactor: 0.25, Rotation: 0.0, Speed: 0.01, AmbientLightIntensity: 0.2, Altitude: 10000.0, SunLightIntensity: 4.0, SunLightPower: 50.0, AlphaMul: 1.0 } in PVZGW3, { Color: { x: 1.0, y: 1.0, z: 1.0 }, Texture: null, Speed: 0.01, AlphaMul: 1.0, Rotation: 0.0, AmbientLightIntensity: 0.2, SunLightPower: 50.0, TileFactor: 0.25, SunLightIntensity: 4.0, Altitude: 10000.0 } in Roboto.<br/>
		/// </remarks>
		ISkyCloudLayer CloudLayer1
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CloudLayerSunColor: 'Vec3' in Beyond, Contact, Excalibur, Incom, Kingston, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Beyond, Contact, Excalibur, Incom, Kingston, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// Default: { x: 1.0, y: 1.0, z: 1.0 } in Beyond, Contact, Excalibur, Incom, Morrison, PVZGW3, Roboto, Talladega, Walrus, { X: 1.0, Y: 1.0, Z: 1.0 } in Kingston.<br/>
		/// </remarks>
		IVec3 CloudLayerSunColor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PanoramicAlphaTexture: 'TextureBaseAsset' in Beyond, Contact, Excalibur, Incom, Kingston, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// Flags: none in Beyond, Contact, Excalibur, Incom, Kingston, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// </remarks>
		ITextureBaseAsset? PanoramicAlphaTexture
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CloudLayerMaskTexture: 'TextureBaseAsset' in Beyond, Contact, Excalibur, Incom, Kingston, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// Flags: none in Beyond, Contact, Excalibur, Incom, Kingston, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// </remarks>
		ITextureBaseAsset? CloudLayerMaskTexture
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SkyGradientTexture: 'TextureBaseAsset' in Beyond, Contact, Excalibur, Incom, Kingston, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// Flags: none in Beyond, Contact, Excalibur, Incom, Kingston, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// </remarks>
		ITextureBaseAsset? SkyGradientTexture
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PanoramicTexture: 'TextureBaseAsset' in Beyond, Contact, Excalibur, Incom, Kingston, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// Flags: none in Beyond, Contact, Excalibur, Incom, Kingston, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// </remarks>
		ITextureBaseAsset? PanoramicTexture
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SunSize: 'Float32' in Beyond, Contact, Excalibur, Incom, Kingston, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Contact, Excalibur, Incom, Kingston, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// Default: 0.004 in Beyond, Contact, Excalibur, Incom, Kingston, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// </remarks>
		float SunSize
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PanoramicRotation: 'Float32' in Beyond, Contact, Excalibur, Incom, Kingston, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Contact, Excalibur, Incom, Kingston, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// Default: 0.0 in Beyond, Contact, Excalibur, Incom, Kingston, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// </remarks>
		float PanoramicRotation
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WindDirection: 'Float32' in Beyond, Contact, Excalibur, Incom, Kingston, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Contact, Excalibur, Incom, Kingston, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// Default: 0.0 in Beyond, Contact, Excalibur, Incom, Kingston, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// </remarks>
		float WindDirection
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SunScale: 'Float32' in Beyond, Contact, Excalibur, Incom, Kingston, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Contact, Excalibur, Incom, Kingston, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// Default: 1.0 in Beyond, Contact, Excalibur, Incom, Kingston, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// </remarks>
		float SunScale
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PanoramicTileFactor: 'Float32' in Beyond, Contact, Excalibur, Incom, Kingston, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Contact, Excalibur, Incom, Kingston, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// Default: 1.0 in Beyond, Contact, Excalibur, Incom, Kingston, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// </remarks>
		float PanoramicTileFactor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PanoramicUVMaxY: 'Float32' in Beyond, Contact, Excalibur, Incom, Kingston, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Contact, Excalibur, Incom, Kingston, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// Default: 1.0 in Beyond, Contact, Excalibur, Incom, Kingston, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// </remarks>
		float PanoramicUVMaxY
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PanoramicUVMinY: 'Float32' in Beyond, Contact, Excalibur, Incom, Kingston, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Contact, Excalibur, Incom, Kingston, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// Default: 0.0 in Beyond, Contact, Excalibur, Incom, Kingston, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// </remarks>
		float PanoramicUVMinY
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SkyGradientScale: 'Float32' in Beyond, Contact, Excalibur, Incom, Kingston, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Contact, Excalibur, Incom, Kingston, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// Default: 2.0 in Beyond, Contact, Excalibur, Incom, Kingston, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// </remarks>
		float SkyGradientScale
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PanoramicUVMinX: 'Float32' in Beyond, Contact, Excalibur, Incom, Kingston, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Contact, Excalibur, Incom, Kingston, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// Default: 0.0 in Beyond, Contact, Excalibur, Incom, Kingston, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// </remarks>
		float PanoramicUVMinX
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PanoramicUVMaxX: 'Float32' in Beyond, Contact, Excalibur, Incom, Kingston, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Contact, Excalibur, Incom, Kingston, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// Default: 1.0 in Beyond, Contact, Excalibur, Incom, Kingston, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// </remarks>
		float PanoramicUVMaxX
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Enable: 'Boolean' in Beyond, Contact, Excalibur, Incom, Kingston, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Contact, Excalibur, Incom, Kingston, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// Default: true in Beyond, Contact, Excalibur, Incom, Kingston, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// </remarks>
		bool Enable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

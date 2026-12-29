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
	/// StaticEnlightenData, declared in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Havana, Incom, Jupiter, Kingston, MOHW, Madden25, Madden26, Morrison, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Venice, Walrus, Warsaw, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Havana, Incom, Jupiter, Kingston, MOHW, Madden25, Madden26, Morrison, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
	/// </remarks>
	public interface IStaticEnlightenData :
		IStaticEnlightenBaseAsset,
		IAsset
	{
		/// <summary>
		/// The type of StaticEnlightenData.StaticDirectionTexture, which differs between games.
		/// </summary>
		/// <remarks>
		/// ITextureAsset?: 'TextureAsset' from Beyond, Casablanca, Contact, DAI, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Havana, Incom, Jupiter, Kingston, Madden25, Madden26, Morrison, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// IDataContainer?: 'DataContainer' from MOHW.<br/>
		/// </remarks>
		public union StaticDirectionTextureUnion(ITextureAsset?, IDataContainer?);

		/// <summary>
		/// The type of StaticEnlightenData.StaticIrradianceChromaTexture, which differs between games.
		/// </summary>
		/// <remarks>
		/// ITextureAsset?: 'TextureAsset' from DAI, Havana, Jupiter, NFS12, PVZGW1, Venice, Warsaw.<br/>
		/// IDataContainer?: 'DataContainer' from MOHW.<br/>
		/// </remarks>
		public union StaticIrradianceChromaTextureUnion(ITextureAsset?, IDataContainer?);

		/// <summary>
		/// The type of StaticEnlightenData.StaticIrradianceLumaTexture, which differs between games.
		/// </summary>
		/// <remarks>
		/// ITextureAsset?: 'TextureAsset' from DAI, Havana, Jupiter, NFS12, PVZGW1, Venice, Warsaw.<br/>
		/// IDataContainer?: 'DataContainer' from MOHW.<br/>
		/// </remarks>
		public union StaticIrradianceLumaTextureUnion(ITextureAsset?, IDataContainer?);

		/// <remarks>
		/// StaticIrradianceTexture: 'TextureAsset' in Beyond, Casablanca, Contact, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: none in Beyond, Casablanca, Contact, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		ITextureAsset? StaticIrradianceTexture
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StaticSkyVisibilityTexture: 'TextureAsset' in Beyond, Contact, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// Flags: none in Beyond, Contact, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// </remarks>
		ITextureAsset? StaticSkyVisibilityTexture
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StaticDirectionTextureG: 'TextureAsset' in Beyond, Casablanca, Contact, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: none in Beyond, Casablanca, Contact, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		ITextureAsset? StaticDirectionTextureG
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DatabaseResource: 'ResourceRef' in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Havana, Incom, Jupiter, Kingston, Madden25, Madden26, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: LayoutImmutable in Beyond, Casablanca, Contact, DAI, Excalibur, FC25, Genesis, Havana, Incom, Jupiter, Kingston, Madden25, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark, none in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// </remarks>
		ResourceRef DatabaseResource
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StaticDirectionTexture: 'TextureAsset' in Beyond, Casablanca, Contact, DAI, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Havana, Incom, Jupiter, Kingston, Madden25, Madden26, Morrison, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Venice, Walrus, Warsaw, Whiteshark, 'DataContainer' in MOHW.<br/>
		/// Flags: none in Beyond, Casablanca, Contact, DAI, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Havana, Incom, Jupiter, Kingston, MOHW, Madden25, Madden26, Morrison, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		StaticDirectionTextureUnion StaticDirectionTexture
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StaticDirectionTextureB: 'TextureAsset' in Beyond, Casablanca, Contact, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: none in Beyond, Casablanca, Contact, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		ITextureAsset? StaticDirectionTextureB
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IrradianceTextureCompressionEnable: 'Boolean' in Beyond, Casablanca, Contact, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Contact, Excalibur, FC25, Incom, Kingston, Madden25, Morrison, PVZGW3, Roboto, Talladega, Walrus, Blittable in Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: false in Beyond, Contact, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Morrison, PVZGW3, Roboto, Talladega, true in Casablanca, Incom, Walrus.<br/>
		/// </remarks>
		bool IrradianceTextureCompressionEnable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AmbientOcclusionTextureCompressionEnable: 'Boolean' in Beyond, Casablanca, Contact, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Contact, Excalibur, FC25, Incom, Kingston, Madden25, Morrison, PVZGW3, Roboto, Talladega, Walrus, Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: true in Beyond, Casablanca, Contact, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Incom, Kingston, Madden25, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// </remarks>
		bool AmbientOcclusionTextureCompressionEnable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DirectionTextureCompressionEnable: 'Boolean' in Beyond, Contact, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Contact, Excalibur, FC25, Genesis, Kingston, Madden25, Morrison, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Whiteshark, Blittable in Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: false in Beyond, Contact, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Kingston, Madden25, Morrison, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Whiteshark.<br/>
		/// </remarks>
		bool DirectionTextureCompressionEnable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StaticGen4Enable: 'Boolean' in Beyond, Contact, DAI, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Havana, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW1, PVZGW2, PVZGW3, Roboto, Talladega, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Contact, DAI, Excalibur, FC25, Genesis, Havana, Incom, Kingston, Madden25, Morrison, PVZGW1, PVZGW2, PVZGW3, Roboto, Talladega, Walrus, Warsaw, Whiteshark, Blittable in Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: true in Beyond, Contact, DAI, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Havana, Incom, Kingston, Madden25, Morrison, PVZGW1, PVZGW2, PVZGW3, Roboto, Talladega, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		bool StaticGen4Enable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StaticEnable: 'PlatformScalableBool' in Casablanca, Pamplona, Tunguska.<br/>
		/// Flags: Blittable | Homogeneous in Casablanca, Blittable in Pamplona, Tunguska.<br/>
		/// Default: { Default: true, Xenon: true, Ps3: true, Gen4a: true, Gen4b: true, Android: true, iOS: true, OSX: true, Linux: true } in Casablanca, Pamplona, Tunguska.<br/>
		/// </remarks>
		IPlatformScalableBool StaticEnable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StaticIrradianceChromaTexture: 'TextureAsset' in DAI, Havana, Jupiter, NFS12, PVZGW1, Venice, Warsaw, 'DataContainer' in MOHW.<br/>
		/// Flags: none in DAI, Havana, Jupiter, MOHW, NFS12, PVZGW1, Venice, Warsaw.<br/>
		/// </remarks>
		StaticIrradianceChromaTextureUnion StaticIrradianceChromaTexture
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StaticIrradianceLumaTexture: 'TextureAsset' in DAI, Havana, Jupiter, NFS12, PVZGW1, Venice, Warsaw, 'DataContainer' in MOHW.<br/>
		/// Flags: none in DAI, Havana, Jupiter, MOHW, NFS12, PVZGW1, Venice, Warsaw.<br/>
		/// </remarks>
		StaticIrradianceLumaTextureUnion StaticIrradianceLumaTexture
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StaticCubeMapTextures: 'TextureAsset[]' in DAI, Havana, Jupiter, PVZGW1, Warsaw.<br/>
		/// Flags: none in DAI, Havana, Jupiter, PVZGW1, Warsaw.<br/>
		/// </remarks>
		IList<ITextureAsset?> StaticCubeMapTextures
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CubeMapsGen3Enable: 'Boolean' in DAI, Havana, PVZGW1, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI, Havana, PVZGW1, Warsaw.<br/>
		/// Default: false in DAI, Havana, PVZGW1, Warsaw.<br/>
		/// </remarks>
		bool CubeMapsGen3Enable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TextureCompressionEnable: 'Boolean' in DAI, Havana, Jupiter, PVZGW1, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI, Havana, Jupiter, PVZGW1, Warsaw.<br/>
		/// Default: false in DAI, Havana, Jupiter, PVZGW1, Warsaw.<br/>
		/// </remarks>
		bool TextureCompressionEnable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ChromaCompressionEnable: 'Boolean' in DAI, Havana, PVZGW1, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI, Havana, PVZGW1, Warsaw.<br/>
		/// Default: true in DAI, Havana, PVZGW1, Warsaw.<br/>
		/// </remarks>
		bool ChromaCompressionEnable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x13a2f91b: 'TextureAsset' in Dingo.<br/>
		/// Flags: none in Dingo.<br/>
		/// </remarks>
		ITextureAsset? _field_0x13a2f91b
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x148b20c7: 'TextureAsset' in Dingo.<br/>
		/// Flags: none in Dingo.<br/>
		/// </remarks>
		ITextureAsset? _field_0x148b20c7
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x5891410c: 'TextureAsset' in Dingo.<br/>
		/// Flags: none in Dingo.<br/>
		/// </remarks>
		ITextureAsset? _field_0x5891410c
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x57a96aae: 'TextureAsset' in Dingo.<br/>
		/// Flags: none in Dingo.<br/>
		/// </remarks>
		ITextureAsset? _field_0x57a96aae
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x5e4b8198: 'TextureAsset' in Dingo.<br/>
		/// Flags: none in Dingo.<br/>
		/// </remarks>
		ITextureAsset? _field_0x5e4b8198
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x09816a66: 'Boolean' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: true in Dingo.<br/>
		/// </remarks>
		bool _field_0x09816a66
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x3e6bde3e: 'Boolean' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: false in Dingo.<br/>
		/// </remarks>
		bool _field_0x3e6bde3e
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x647290f5: 'Boolean' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: false in Dingo.<br/>
		/// </remarks>
		bool _field_0x647290f5
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DirectionalIrradianceEnable: 'Boolean' in FC25.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25.<br/>
		/// Default: false in FC25.<br/>
		/// </remarks>
		bool DirectionalIrradianceEnable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StaticWin32Enable: 'Boolean' in Jupiter.<br/>
		/// Flags: Blittable | LayoutImmutable in Jupiter.<br/>
		/// Default: false in Jupiter.<br/>
		/// </remarks>
		bool StaticWin32Enable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StaticXenonEnable: 'Boolean' in Jupiter.<br/>
		/// Flags: Blittable | LayoutImmutable in Jupiter.<br/>
		/// Default: true in Jupiter.<br/>
		/// </remarks>
		bool StaticXenonEnable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StaticPs3Enable: 'Boolean' in Jupiter.<br/>
		/// Flags: Blittable | LayoutImmutable in Jupiter.<br/>
		/// Default: true in Jupiter.<br/>
		/// </remarks>
		bool StaticPs3Enable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StaticGen4aEnable: 'Boolean' in Jupiter.<br/>
		/// Flags: Blittable | LayoutImmutable in Jupiter.<br/>
		/// Default: false in Jupiter.<br/>
		/// </remarks>
		bool StaticGen4aEnable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StaticGen4bEnable: 'Boolean' in Jupiter.<br/>
		/// Flags: Blittable | LayoutImmutable in Jupiter.<br/>
		/// Default: false in Jupiter.<br/>
		/// </remarks>
		bool StaticGen4bEnable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ShadowMasksEnabledRuntime: 'Boolean' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: false in Madden25.<br/>
		/// </remarks>
		bool ShadowMasksEnabledRuntime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

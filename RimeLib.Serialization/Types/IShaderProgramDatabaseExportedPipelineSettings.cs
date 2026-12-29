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
	/// ShaderProgramDatabaseExportedPipelineSettings, declared in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
	/// </remarks>
	public interface IShaderProgramDatabaseExportedPipelineSettings :
		IRenderExportedSettings
	{
		/// <summary>
		/// The type of ShaderProgramDatabaseExportedPipelineSettings.MSAAPermutationsEnable, which differs between games.
		/// </summary>
		/// <remarks>
		/// IPlatformScalableBool: 'PlatformScalableBool' from FC25, FC26.<br/>
		/// bool: 'Boolean' from Glacier, Madden25, Madden26.<br/>
		/// </remarks>
		public union MSAAPermutationsEnableUnion(IPlatformScalableBool, bool);

		/// <remarks>
		/// SkyShader: 'SkyShader' in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Default: { _field_0xfe97cace: { Ios: null, Linux: null, Default: null, Xbsx: null, Android: null, Nx: null, Osx: null, Ps4: null, Xb1: null, Ps5: null, Sprout: null }, _field_0xeacfb484: { Ios: null, Linux: null, Default: null, Xbsx: null, Android: null, Nx: null, Osx: null, Ps4: null, Xb1: null, Ps5: null, Sprout: null }, _field_0x0415b77f: { Ios: null, Linux: null, Default: null, Xbsx: null, Android: null, Nx: null, Osx: null, Ps4: null, Xb1: null, Ps5: null, Sprout: null }, _field_0x7ae785ed: { Ios: null, Linux: null, Default: null, Xbsx: null, Android: null, Nx: null, Osx: null, Ps4: null, Xb1: null, Ps5: null, Sprout: null }, ProceduralSkyPanoramicGradientBlendMethod: 1, _field_0xe7f4ac7c: { Ios: true, Linux: true, Default: true, Xbsx: true, Android: true, Nx: true, Osx: true, Ps4: true, Xb1: true, Ps5: true, Sprout: true }, _field_0x34d3cccb: { Ios: true, Linux: true, Default: true, Xbsx: true, Android: true, Nx: true, Osx: true, Ps4: true, Xb1: true, Ps5: true, Sprout: true }, _field_0x131c8b41: { Ios: true, Linux: true, Default: true, Xbsx: true, Android: true, Nx: true, Osx: true, Ps4: true, Xb1: true, Ps5: true, Sprout: true }, _field_0xc03c4fe1: { Ios: false, Linux: false, Default: false, Xbsx: false, Android: false, Nx: false, Osx: false, Ps4: false, Xb1: false, Ps5: false, Sprout: false }, _field_0x7ef29898: { Ios: false, Linux: false, Default: false, Xbsx: false, Android: false, Nx: false, Osx: false, Ps4: false, Xb1: false, Ps5: false, Sprout: false }, _field_0xd65b65ca: false, _field_0xdaa38245: false } in Dingo, { BlendingAvailability: { Ios: null, Linux: null, Osx: null, Ps5: null, Nx: null, Default: null, Android: null, Xb1: null, Sprout: null, Ps4: null, Xbsx: null }, _field_0x0fa5aacb: { Ios: null, Linux: null, Osx: null, Ps5: null, Nx: null, Default: null, Android: null, Xb1: null, Sprout: null, Ps4: null, Xbsx: null }, HeightFogAvailability: { Ios: null, Linux: null, Osx: null, Ps5: null, Nx: null, Default: null, Android: null, Xb1: null, Sprout: null, Ps4: null, Xbsx: null }, VolumetricAvailability: { Ios: null, Linux: null, Osx: null, Ps5: null, Nx: null, Default: null, Android: null, Xb1: null, Sprout: null, Ps4: null, Xbsx: null }, ProceduralSkyPanoramicGradientBlendMethod: 1, UseFogMethodsAsPermutations: { Ios: false, Linux: false, Osx: false, Ps5: false, Nx: false, Default: false, Android: false, Xb1: false, Sprout: false, Ps4: false, Xbsx: false }, PhysicalSkyForwardScatterEnable: { Ios: true, Linux: true, Osx: true, Ps5: true, Nx: true, Default: true, Android: true, Xb1: true, Sprout: true, Ps4: true, Xbsx: true }, PhysicalSkyCloudLayersEnable: { Ios: true, Linux: true, Osx: true, Ps5: true, Nx: true, Default: true, Android: true, Xb1: true, Sprout: true, Ps4: true, Xbsx: true }, ProceduralSkyCloudLayersEnable: { Ios: true, Linux: true, Osx: true, Ps5: true, Nx: true, Default: true, Android: true, Xb1: true, Sprout: true, Ps4: true, Xbsx: true }, ATanApproxEnable: { Ios: false, Linux: false, Osx: false, Ps5: false, Nx: false, Default: false, Android: false, Xb1: false, Sprout: false, Ps4: false, Xbsx: false }, ProceduralSkyReceiveHeightFog: false, VolumetricBicubicFilteringEnabled: false } in Dingo_1.0.32.5, { VolumetricAvailability: { Default: null, Ios: null, Ps5: null, Nx: null, Ps4: null, Xbsx: null, Linux: null, Xb1: null, Android: null, Osx: null }, BlendingAvailability: { Default: null, Ios: null, Ps5: null, Nx: null, Ps4: null, Xbsx: null, Linux: null, Xb1: null, Android: null, Osx: null }, HeightFogAvailability: { Default: null, Ios: null, Ps5: null, Nx: null, Ps4: null, Xbsx: null, Linux: null, Xb1: null, Android: null, Osx: null }, ProceduralSkyPanoramicGradientBlendMethod: 1, PhysicalSkyCloudLayersEnable: { Default: true, Ios: true, Ps5: true, Nx: true, Ps4: true, Xbsx: true, Linux: true, Xb1: true, Android: true, Osx: true }, ATanApproxEnable: { Default: false, Ios: false, Ps5: false, Nx: false, Ps4: false, Xbsx: false, Linux: false, Xb1: false, Android: false, Osx: false }, PhysicalSkyForwardScatterEnable: { Default: true, Ios: true, Ps5: true, Nx: true, Ps4: true, Xbsx: true, Linux: true, Xb1: true, Android: true, Osx: true }, UseFogMethodsAsPermutations: { Default: false, Ios: false, Ps5: false, Nx: false, Ps4: false, Xbsx: false, Linux: false, Xb1: false, Android: false, Osx: false }, ProceduralSkyCloudLayersEnable: { Default: true, Ios: true, Ps5: true, Nx: true, Ps4: true, Xbsx: true, Linux: true, Xb1: true, Android: true, Osx: true }, ProceduralSkyReceiveHeightFog: false, VolumetricBicubicFilteringEnabled: false } in FC25, Madden25, { VolumetricAvailability: { Ios: null, Default: null, Xbsx: null, Osx: null, Xb1: null, Ps5: null, Sprout: null, Nx: null, Ps4: null, Android: null, Linux: null }, BlendingAvailability: { Ios: null, Default: null, Xbsx: null, Osx: null, Xb1: null, Ps5: null, Sprout: null, Nx: null, Ps4: null, Android: null, Linux: null }, HeightFogAvailability: { Ios: null, Default: null, Xbsx: null, Osx: null, Xb1: null, Ps5: null, Sprout: null, Nx: null, Ps4: null, Android: null, Linux: null }, ProceduralSkyPanoramicGradientBlendMethod: 1, PhysicalSkyCloudLayersEnable: { Ios: true, Default: true, Xbsx: true, Osx: true, Xb1: true, Ps5: true, Sprout: true, Nx: true, Ps4: true, Android: true, Linux: true }, ATanApproxEnable: { Ios: false, Default: false, Xbsx: false, Osx: false, Xb1: false, Ps5: false, Sprout: false, Nx: false, Ps4: false, Android: false, Linux: false }, PhysicalSkyForwardScatterEnable: { Ios: true, Default: true, Xbsx: true, Osx: true, Xb1: true, Ps5: true, Sprout: true, Nx: true, Ps4: true, Android: true, Linux: true }, UseFogMethodsAsPermutations: { Ios: false, Default: false, Xbsx: false, Osx: false, Xb1: false, Ps5: false, Sprout: false, Nx: false, Ps4: false, Android: false, Linux: false }, ProceduralSkyCloudLayersEnable: { Ios: true, Default: true, Xbsx: true, Osx: true, Xb1: true, Ps5: true, Sprout: true, Nx: true, Ps4: true, Android: true, Linux: true }, ProceduralSkyReceiveHeightFog: false, VolumetricBicubicFilteringEnabled: false } in FC26, { VolumetricAvailability: { Xb1: null, Ios: null, Ps5: null, Default: null, Xbsx: null, Linux: null, Sprout: null, Android: null, Nx: null, Ps4: null, Osx: null }, HeightFogAvailability: { Xb1: null, Ios: null, Ps5: null, Default: null, Xbsx: null, Linux: null, Sprout: null, Android: null, Nx: null, Ps4: null, Osx: null }, BlendingAvailability: { Xb1: null, Ios: null, Ps5: null, Default: null, Xbsx: null, Linux: null, Sprout: null, Android: null, Nx: null, Ps4: null, Osx: null }, ProceduralSkyPanoramicGradientBlendMethod: 1, PhysicalSkyCloudLayersEnable: { Xb1: true, Ios: true, Ps5: true, Default: true, Xbsx: true, Linux: true, Sprout: true, Android: true, Nx: true, Ps4: true, Osx: true }, ATanApproxEnable: { Xb1: false, Ios: false, Ps5: false, Default: false, Xbsx: false, Linux: false, Sprout: false, Android: false, Nx: false, Ps4: false, Osx: false }, UseFogMethodsAsPermutations: { Xb1: false, Ios: false, Ps5: false, Default: false, Xbsx: false, Linux: false, Sprout: false, Android: false, Nx: false, Ps4: false, Osx: false }, ProceduralSkyCloudLayersEnable: { Xb1: true, Ios: true, Ps5: true, Default: true, Xbsx: true, Linux: true, Sprout: true, Android: true, Nx: true, Ps4: true, Osx: true }, PhysicalSkyForwardScatterEnable: { Xb1: true, Ios: true, Ps5: true, Default: true, Xbsx: true, Linux: true, Sprout: true, Android: true, Nx: true, Ps4: true, Osx: true }, ProceduralSkyReceiveHeightFog: false, VolumetricBicubicFilteringEnabled: false } in Glacier.<br/>
		/// </remarks>
		ISkyShader SkyShader
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xd9095848: 'CString' in Dingo.<br/>
		/// Flags: none in Dingo.<br/>
		/// Default: "" in Dingo.<br/>
		/// </remarks>
		string _field_0xd9095848
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x9dbb68c6: 'CString' in Dingo.<br/>
		/// Flags: none in Dingo.<br/>
		/// Default: "" in Dingo.<br/>
		/// </remarks>
		string _field_0x9dbb68c6
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MergeRenderPlanesShader: 'MergeRenderPlanesShader' in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Default: { _field_0xbe6d1375: { Ios: true, Linux: true, Default: true, Xbsx: true, Android: true, Nx: true, Osx: true, Ps4: true, Xb1: true, Ps5: true, Sprout: true }, _field_0x336505db: { Ios: true, Linux: true, Default: true, Xbsx: true, Android: true, Nx: true, Osx: true, Ps4: true, Xb1: true, Ps5: true, Sprout: true } } in Dingo, { HDROutputEnable: { Ios: true, Linux: true, Osx: true, Ps5: true, Nx: true, Default: true, Android: true, Xb1: true, Sprout: true, Ps4: true, Xbsx: true }, DynamicBranchingEnable: { Ios: true, Linux: true, Osx: true, Ps5: true, Nx: true, Default: true, Android: true, Xb1: true, Sprout: true, Ps4: true, Xbsx: true } } in Dingo_1.0.32.5, { HDROutputEnable: { Default: true, Ios: true, Ps5: true, Nx: true, Ps4: true, Xbsx: true, Linux: true, Xb1: true, Android: true, Osx: true }, DynamicBranchingEnable: { Default: true, Ios: true, Ps5: true, Nx: true, Ps4: true, Xbsx: true, Linux: true, Xb1: true, Android: true, Osx: true } } in FC25, Madden25, { HDROutputEnable: { Ios: true, Default: true, Xbsx: true, Osx: true, Xb1: true, Ps5: true, Sprout: true, Nx: true, Ps4: true, Android: true, Linux: true }, DynamicBranchingEnable: { Ios: true, Default: true, Xbsx: true, Osx: true, Xb1: true, Ps5: true, Sprout: true, Nx: true, Ps4: true, Android: true, Linux: true } } in FC26, { DynamicBranchingEnable: { Xb1: true, Ios: true, Ps5: true, Default: true, Xbsx: true, Linux: true, Sprout: true, Android: true, Nx: true, Ps4: true, Osx: true }, HDROutputEnable: { Xb1: true, Ios: true, Ps5: true, Default: true, Xbsx: true, Linux: true, Sprout: true, Android: true, Nx: true, Ps4: true, Osx: true } } in Glacier.<br/>
		/// </remarks>
		IMergeRenderPlanesShader MergeRenderPlanesShader
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xd4545ff3: 'PlatformScalableBool' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: { Ios: false, Linux: false, Default: true, Xbsx: true, Android: false, Nx: false, Osx: false, Ps4: true, Xb1: true, Ps5: true, Sprout: false } in Dingo.<br/>
		/// </remarks>
		IPlatformScalableBool _field_0xd4545ff3
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x63214540: 'PlatformScalableBool' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: { Ios: true, Linux: true, Default: true, Xbsx: true, Android: true, Nx: true, Osx: true, Ps4: true, Xb1: true, Ps5: true, Sprout: true } in Dingo.<br/>
		/// </remarks>
		IPlatformScalableBool _field_0x63214540
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xad0ba6ba: 'PlatformScalableBool' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: { Ios: false, Linux: false, Default: false, Xbsx: false, Android: false, Nx: false, Osx: false, Ps4: false, Xb1: false, Ps5: false, Sprout: false } in Dingo.<br/>
		/// </remarks>
		IPlatformScalableBool _field_0xad0ba6ba
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x659b26fe: 'PlatformScalableBool' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: { Ios: true, Linux: true, Default: true, Xbsx: true, Android: true, Nx: true, Osx: true, Ps4: true, Xb1: true, Ps5: true, Sprout: true } in Dingo.<br/>
		/// </remarks>
		IPlatformScalableBool _field_0x659b26fe
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x5ed731b8: '_type_0x5ed731b8' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: { _field_0xbec30e1c: { Ios: false, Linux: false, Default: false, Xbsx: false, Android: false, Nx: false, Osx: false, Ps4: false, Xb1: false, Ps5: false, Sprout: false } } in Dingo.<br/>
		/// </remarks>
		I_type_0x5ed731b8 _field_0x5ed731b8
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x984c437a: 'Boolean' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: false in Dingo.<br/>
		/// </remarks>
		bool _field_0x984c437a
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xdc7eb3db: 'Boolean' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: false in Dingo.<br/>
		/// </remarks>
		bool _field_0xdc7eb3db
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x4097b2df: 'Boolean' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: true in Dingo.<br/>
		/// </remarks>
		bool _field_0x4097b2df
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xff646cd8: 'Boolean' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: false in Dingo.<br/>
		/// </remarks>
		bool _field_0xff646cd8
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x15b3a8ef: 'Boolean' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: false in Dingo.<br/>
		/// </remarks>
		bool _field_0x15b3a8ef
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xe6e9c3df: 'Boolean' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: false in Dingo.<br/>
		/// </remarks>
		bool _field_0xe6e9c3df
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xab395db9: 'Boolean' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: false in Dingo.<br/>
		/// </remarks>
		bool _field_0xab395db9
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xdcb971e8: 'Boolean' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: false in Dingo.<br/>
		/// </remarks>
		bool _field_0xdcb971e8
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x3ce58953: 'Boolean' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: false in Dingo.<br/>
		/// </remarks>
		bool _field_0x3ce58953
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x3f123b1e: 'CString' in Dingo_1.0.32.5.<br/>
		/// Flags: none in Dingo_1.0.32.5.<br/>
		/// Default: "" in Dingo_1.0.32.5.<br/>
		/// </remarks>
		string _field_0x3f123b1e
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DxShaderDebugInfoShaderFilter: 'CString' in Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: none in Dingo_1.0.32.5, FC26, Glacier, Madden26, LayoutImmutable in FC25, Madden25.<br/>
		/// Default: "" in Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25.<br/>
		/// </remarks>
		string DxShaderDebugInfoShaderFilter
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WarpClothEnable: 'PlatformScalableBool' in Dingo_1.0.32.5, FC25, FC26, Glacier, Madden26.<br/>
		/// Flags: Blittable in Dingo_1.0.32.5, FC25, FC26, Glacier, Madden26.<br/>
		/// Default: { Ios: false, Linux: false, Osx: false, Ps5: true, Nx: false, Default: true, Android: false, Xb1: true, Sprout: false, Ps4: true, Xbsx: true } in Dingo_1.0.32.5, { Default: true, Ios: false, Ps5: true, Nx: false, Ps4: false, Xbsx: true, Linux: false, Xb1: false, Android: false, Osx: false } in FC25, { Ios: false, Default: true, Xbsx: true, Osx: false, Xb1: false, Ps5: true, Sprout: false, Nx: false, Ps4: false, Android: false, Linux: false } in FC26, { Xb1: false, Ios: false, Ps5: true, Default: true, Xbsx: true, Linux: false, Sprout: false, Android: false, Nx: false, Ps4: false, Osx: false } in Glacier.<br/>
		/// </remarks>
		IPlatformScalableBool WarpClothEnable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x18991b14: 'PlatformScalableBool' in Dingo_1.0.32.5.<br/>
		/// Flags: Blittable in Dingo_1.0.32.5.<br/>
		/// Default: { Ios: false, Linux: false, Osx: false, Ps5: false, Nx: false, Default: false, Android: false, Xb1: false, Sprout: false, Ps4: false, Xbsx: false } in Dingo_1.0.32.5.<br/>
		/// </remarks>
		IPlatformScalableBool _field_0x18991b14
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SurfelGiLightingEnable: 'PlatformScalableBool' in Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: Blittable in Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Default: { Ios: false, Linux: false, Osx: false, Ps5: false, Nx: false, Default: false, Android: false, Xb1: false, Sprout: false, Ps4: false, Xbsx: false } in Dingo_1.0.32.5, { Default: false, Ios: false, Ps5: false, Nx: false, Ps4: false, Xbsx: false, Linux: false, Xb1: false, Android: false, Osx: false } in FC25, Madden25, { Ios: false, Default: false, Xbsx: false, Osx: false, Xb1: false, Ps5: false, Sprout: false, Nx: false, Ps4: false, Android: false, Linux: false } in FC26, { Xb1: false, Ios: false, Ps5: false, Default: false, Xbsx: false, Linux: false, Sprout: false, Android: false, Nx: false, Ps4: false, Osx: false } in Glacier.<br/>
		/// </remarks>
		IPlatformScalableBool SurfelGiLightingEnable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VolumetricEnable: 'PlatformScalableBool' in Dingo_1.0.32.5, FC25, FC26.<br/>
		/// Flags: Blittable in Dingo_1.0.32.5, FC25, FC26.<br/>
		/// Default: { Ios: true, Linux: true, Osx: true, Ps5: true, Nx: true, Default: true, Android: true, Xb1: true, Sprout: true, Ps4: true, Xbsx: true } in Dingo_1.0.32.5, { Default: true, Ios: true, Ps5: true, Nx: true, Ps4: true, Xbsx: true, Linux: true, Xb1: true, Android: true, Osx: true } in FC25, { Ios: true, Default: true, Xbsx: true, Osx: true, Xb1: true, Ps5: true, Sprout: true, Nx: true, Ps4: true, Android: true, Linux: true } in FC26.<br/>
		/// </remarks>
		IPlatformScalableBool VolumetricEnable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x194a9fb7: '_type_0x194a9fb7' in Dingo_1.0.32.5.<br/>
		/// Flags: Blittable in Dingo_1.0.32.5.<br/>
		/// Default: { _field_0xdd9e8561: { Ios: false, Linux: false, Osx: false, Ps5: false, Nx: false, Default: false, Android: false, Xb1: false, Sprout: false, Ps4: false, Xbsx: false } } in Dingo_1.0.32.5.<br/>
		/// </remarks>
		I_type_0x194a9fb7 _field_0x194a9fb7
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ClothEnable: 'PlatformScalableBool' in Dingo_1.0.32.5, FC25, FC26.<br/>
		/// Flags: Blittable in Dingo_1.0.32.5, FC25, FC26.<br/>
		/// Default: { Ios: true, Linux: true, Osx: true, Ps5: true, Nx: true, Default: true, Android: true, Xb1: true, Sprout: true, Ps4: true, Xbsx: true } in Dingo_1.0.32.5, { Default: true, Ios: true, Ps5: true, Nx: true, Ps4: true, Xbsx: true, Linux: true, Xb1: true, Android: true, Osx: true } in FC25, { Ios: true, Default: true, Xbsx: true, Osx: true, Xb1: true, Ps5: true, Sprout: true, Nx: true, Ps4: true, Android: true, Linux: true } in FC26.<br/>
		/// </remarks>
		IPlatformScalableBool ClothEnable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x168948df: 'Boolean' in Dingo_1.0.32.5.<br/>
		/// Flags: Blittable in Dingo_1.0.32.5.<br/>
		/// Default: false in Dingo_1.0.32.5.<br/>
		/// </remarks>
		bool _field_0x168948df
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ShaderDebugInfoEnable: 'Boolean' in Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: Blittable in Dingo_1.0.32.5, FC26, Glacier, Madden26, Blittable | LayoutImmutable in FC25, Madden25.<br/>
		/// Default: false in Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25.<br/>
		/// </remarks>
		bool ShaderDebugInfoEnable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StrandHairComposeShadowMapsAndPrecomputedShadowsEnable: 'Boolean' in Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: Blittable in Dingo_1.0.32.5, FC26, Glacier, Madden26, Blittable | LayoutImmutable in FC25, Madden25.<br/>
		/// Default: false in Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25.<br/>
		/// </remarks>
		bool StrandHairComposeShadowMapsAndPrecomputedShadowsEnable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WarpClothNanDebugEnable: 'Boolean' in Dingo_1.0.32.5, FC25, FC26, Glacier, Madden26.<br/>
		/// Flags: Blittable in Dingo_1.0.32.5, FC26, Glacier, Madden26, Blittable | LayoutImmutable in FC25.<br/>
		/// Default: false in Dingo_1.0.32.5, FC25, FC26, Glacier.<br/>
		/// </remarks>
		bool WarpClothNanDebugEnable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PathTracerEnable: 'Boolean' in Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: Blittable in Dingo_1.0.32.5, FC26, Glacier, Madden26, Blittable | LayoutImmutable in FC25, Madden25.<br/>
		/// Default: false in Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25.<br/>
		/// </remarks>
		bool PathTracerEnable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ParallelShaderCompilation: 'Boolean' in Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: Blittable in Dingo_1.0.32.5, FC26, Glacier, Madden26, Blittable | LayoutImmutable in FC25, Madden25.<br/>
		/// Default: true in Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25.<br/>
		/// </remarks>
		bool ParallelShaderCompilation
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RaytraceEnableTestShaders: 'Boolean' in Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: Blittable in Dingo_1.0.32.5, FC26, Glacier, Madden26, Blittable | LayoutImmutable in FC25, Madden25.<br/>
		/// Default: false in Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25.<br/>
		/// </remarks>
		bool RaytraceEnableTestShaders
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HairNanDebugEnable: 'Boolean' in Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: Blittable in Dingo_1.0.32.5, FC26, Glacier, Madden26, Blittable | LayoutImmutable in FC25, Madden25.<br/>
		/// Default: false in Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25.<br/>
		/// </remarks>
		bool HairNanDebugEnable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x8607e756: 'Boolean' in Dingo_1.0.32.5.<br/>
		/// Flags: Blittable in Dingo_1.0.32.5.<br/>
		/// Default: false in Dingo_1.0.32.5.<br/>
		/// </remarks>
		bool _field_0x8607e756
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RtReflectionsEnable: 'Boolean' in Dingo_1.0.32.5.<br/>
		/// Flags: Blittable in Dingo_1.0.32.5.<br/>
		/// Default: false in Dingo_1.0.32.5.<br/>
		/// </remarks>
		bool RtReflectionsEnable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PhysicalSkyMGPUInterpolateScatteringEnable: 'Boolean' in Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: Blittable in Dingo_1.0.32.5, FC26, Glacier, Madden26, Blittable | LayoutImmutable in FC25, Madden25.<br/>
		/// Default: false in Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25.<br/>
		/// </remarks>
		bool PhysicalSkyMGPUInterpolateScatteringEnable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DxShaderDebugInfoEnable: 'Boolean' in Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: Blittable in Dingo_1.0.32.5, FC26, Glacier, Madden26, Blittable | LayoutImmutable in FC25, Madden25.<br/>
		/// Default: false in Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25.<br/>
		/// </remarks>
		bool DxShaderDebugInfoEnable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SkyFlowMapEnable: 'Boolean' in Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: Blittable in Dingo_1.0.32.5, FC26, Glacier, Madden26, Blittable | LayoutImmutable in FC25, Madden25.<br/>
		/// Default: false in Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25.<br/>
		/// </remarks>
		bool SkyFlowMapEnable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WarningsAsErrors: 'Boolean' in Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: Blittable in Dingo_1.0.32.5, FC26, Glacier, Madden26, Blittable | LayoutImmutable in FC25, Madden25.<br/>
		/// Default: true in Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25.<br/>
		/// </remarks>
		bool WarningsAsErrors
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DynamicAOEnable: 'PlatformScalableBool' in FC25, FC26.<br/>
		/// Flags: Blittable in FC25, FC26.<br/>
		/// Default: { Default: true, Ios: true, Ps5: true, Nx: true, Ps4: true, Xbsx: true, Linux: true, Xb1: true, Android: true, Osx: true } in FC25, { Ios: true, Default: true, Xbsx: true, Osx: true, Xb1: true, Ps5: true, Sprout: true, Nx: true, Ps4: true, Android: true, Linux: true } in FC26.<br/>
		/// </remarks>
		IPlatformScalableBool DynamicAOEnable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MotionBlurEnable: 'PlatformScalableBool' in FC25, FC26.<br/>
		/// Flags: Blittable in FC25, FC26.<br/>
		/// Default: { Default: true, Ios: true, Ps5: true, Nx: true, Ps4: true, Xbsx: true, Linux: true, Xb1: true, Android: true, Osx: true } in FC25, { Ios: true, Default: true, Xbsx: true, Osx: true, Xb1: true, Ps5: true, Sprout: true, Nx: true, Ps4: true, Android: true, Linux: true } in FC26.<br/>
		/// </remarks>
		IPlatformScalableBool MotionBlurEnable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MSAAPermutationsEnable: 'PlatformScalableBool' in FC25, FC26, 'Boolean' in Glacier, Madden25, Madden26.<br/>
		/// Flags: Blittable in FC25, FC26, Glacier, Madden26, Blittable | LayoutImmutable in Madden25.<br/>
		/// Default: { Default: true, Ios: true, Ps5: true, Nx: true, Ps4: true, Xbsx: true, Linux: true, Xb1: true, Android: true, Osx: true } in FC25, { Ios: true, Default: true, Xbsx: true, Osx: true, Xb1: true, Ps5: true, Sprout: true, Nx: true, Ps4: true, Android: true, Linux: true } in FC26, true in Glacier, Madden25.<br/>
		/// </remarks>
		MSAAPermutationsEnableUnion MSAAPermutationsEnable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SubSurfaceScatteringEnable: 'PlatformScalableBool' in FC25, FC26.<br/>
		/// Flags: Blittable in FC25, FC26.<br/>
		/// Default: { Default: true, Ios: true, Ps5: true, Nx: true, Ps4: true, Xbsx: true, Linux: true, Xb1: true, Android: true, Osx: true } in FC25, { Ios: true, Default: true, Xbsx: true, Osx: true, Xb1: true, Ps5: true, Sprout: true, Nx: true, Ps4: true, Android: true, Linux: true } in FC26.<br/>
		/// </remarks>
		IPlatformScalableBool SubSurfaceScatteringEnable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ReflectionsEnable: 'PlatformScalableBool' in FC25, FC26.<br/>
		/// Flags: Blittable in FC25, FC26.<br/>
		/// Default: { Default: true, Ios: true, Ps5: true, Nx: true, Ps4: true, Xbsx: true, Linux: true, Xb1: true, Android: true, Osx: true } in FC25, { Ios: true, Default: true, Xbsx: true, Osx: true, Xb1: true, Ps5: true, Sprout: true, Nx: true, Ps4: true, Android: true, Linux: true } in FC26.<br/>
		/// </remarks>
		IPlatformScalableBool ReflectionsEnable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CircularDofEnable: 'PlatformScalableBool' in FC25, FC26.<br/>
		/// Flags: Blittable in FC25, FC26.<br/>
		/// Default: { Default: true, Ios: true, Ps5: true, Nx: true, Ps4: true, Xbsx: true, Linux: true, Xb1: true, Android: true, Osx: true } in FC25, { Ios: true, Default: true, Xbsx: true, Osx: true, Xb1: true, Ps5: true, Sprout: true, Nx: true, Ps4: true, Android: true, Linux: true } in FC26.<br/>
		/// </remarks>
		IPlatformScalableBool CircularDofEnable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OceanEnable: 'PlatformScalableBool' in FC25.<br/>
		/// Flags: Blittable in FC25.<br/>
		/// Default: { Default: true, Ios: true, Ps5: true, Nx: true, Ps4: true, Xbsx: true, Linux: true, Xb1: true, Android: true, Osx: true } in FC25.<br/>
		/// </remarks>
		IPlatformScalableBool OceanEnable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DisocclusionRejectionDepthEnable: 'PlatformScalableBool' in FC25, FC26.<br/>
		/// Flags: Blittable in FC25, FC26.<br/>
		/// Default: { Default: true, Ios: true, Ps5: true, Nx: true, Ps4: true, Xbsx: true, Linux: true, Xb1: true, Android: true, Osx: true } in FC25, { Ios: true, Default: true, Xbsx: true, Osx: true, Xb1: true, Ps5: true, Sprout: true, Nx: true, Ps4: true, Android: true, Linux: true } in FC26.<br/>
		/// </remarks>
		IPlatformScalableBool DisocclusionRejectionDepthEnable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AmdDenoiserEnable: 'PlatformScalableBool' in FC25, FC26.<br/>
		/// Flags: Blittable in FC25, FC26.<br/>
		/// Default: { Default: true, Ios: true, Ps5: true, Nx: true, Ps4: true, Xbsx: true, Linux: true, Xb1: true, Android: true, Osx: true } in FC25, { Ios: true, Default: true, Xbsx: true, Osx: true, Xb1: true, Ps5: true, Sprout: true, Nx: true, Ps4: true, Android: true, Linux: true } in FC26.<br/>
		/// </remarks>
		IPlatformScalableBool AmdDenoiserEnable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ScreenSpaceRaytraceEnable: 'PlatformScalableBool' in FC25, FC26.<br/>
		/// Flags: Blittable in FC25, FC26.<br/>
		/// Default: { Default: true, Ios: true, Ps5: true, Nx: true, Ps4: true, Xbsx: true, Linux: true, Xb1: true, Android: true, Osx: true } in FC25, { Ios: true, Default: true, Xbsx: true, Osx: true, Xb1: true, Ps5: true, Sprout: true, Nx: true, Ps4: true, Android: true, Linux: true } in FC26.<br/>
		/// </remarks>
		IPlatformScalableBool ScreenSpaceRaytraceEnable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MeshComputeEnable: 'PlatformScalableBool' in FC25, FC26.<br/>
		/// Flags: Blittable in FC25, FC26.<br/>
		/// Default: { Default: true, Ios: true, Ps5: true, Nx: true, Ps4: true, Xbsx: true, Linux: true, Xb1: true, Android: true, Osx: true } in FC25, { Ios: true, Default: true, Xbsx: true, Osx: true, Xb1: true, Ps5: true, Sprout: true, Nx: true, Ps4: true, Android: true, Linux: true } in FC26.<br/>
		/// </remarks>
		IPlatformScalableBool MeshComputeEnable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DisocclusionRejectionStencilIdEnable: 'PlatformScalableBool' in FC25, FC26.<br/>
		/// Flags: Blittable in FC25, FC26.<br/>
		/// Default: { Default: true, Ios: true, Ps5: true, Nx: true, Ps4: true, Xbsx: true, Linux: true, Xb1: true, Android: true, Osx: true } in FC25, { Ios: true, Default: true, Xbsx: true, Osx: true, Xb1: true, Ps5: true, Sprout: true, Nx: true, Ps4: true, Android: true, Linux: true } in FC26.<br/>
		/// </remarks>
		IPlatformScalableBool DisocclusionRejectionStencilIdEnable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FFTBloomEnable: 'PlatformScalableBool' in FC25, FC26.<br/>
		/// Flags: Blittable in FC25, FC26.<br/>
		/// Default: { Default: true, Ios: true, Ps5: true, Nx: true, Ps4: true, Xbsx: true, Linux: true, Xb1: true, Android: true, Osx: true } in FC25, { Ios: true, Default: true, Xbsx: true, Osx: true, Xb1: true, Ps5: true, Sprout: true, Nx: true, Ps4: true, Android: true, Linux: true } in FC26.<br/>
		/// </remarks>
		IPlatformScalableBool FFTBloomEnable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GaussianPyramidTwoPassEnable: 'PlatformScalableBool' in FC25, FC26.<br/>
		/// Flags: Blittable in FC25, FC26.<br/>
		/// Default: { Default: true, Ios: true, Ps5: true, Nx: true, Ps4: true, Xbsx: true, Linux: true, Xb1: true, Android: true, Osx: true } in FC25, { Ios: true, Default: true, Xbsx: true, Osx: true, Xb1: true, Ps5: true, Sprout: true, Nx: true, Ps4: true, Android: true, Linux: true } in FC26.<br/>
		/// </remarks>
		IPlatformScalableBool GaussianPyramidTwoPassEnable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SpriteDOFEnable: 'Boolean' in FC25, FC26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26.<br/>
		/// Default: false in FC25, FC26.<br/>
		/// </remarks>
		bool SpriteDOFEnable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EmitVelocityInBasePass: 'Boolean' in FC25, Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Madden25, Blittable in Madden26.<br/>
		/// Default: false in FC25, Madden25.<br/>
		/// </remarks>
		bool EmitVelocityInBasePass
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HairLocalHeroShadowEnable: 'Boolean' in FC25, Madden25.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Madden25.<br/>
		/// Default: false in FC25, Madden25.<br/>
		/// </remarks>
		bool HairLocalHeroShadowEnable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VolumetricCloudEnable: 'Boolean' in FC25, FC26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26.<br/>
		/// Default: false in FC25, FC26.<br/>
		/// </remarks>
		bool VolumetricCloudEnable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Win32Dx12PathEnable: 'Boolean' in FC25, Madden25.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Madden25.<br/>
		/// Default: true in FC25, Madden25.<br/>
		/// </remarks>
		bool Win32Dx12PathEnable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Win32Dx11RtEnable: 'Boolean' in FC25, Madden25.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Madden25.<br/>
		/// Default: false in FC25, Madden25.<br/>
		/// </remarks>
		bool Win32Dx11RtEnable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SupercellVolumetricCloudFeature: 'Boolean' in FC25, Madden25.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Madden25.<br/>
		/// Default: false in FC25, Madden25.<br/>
		/// </remarks>
		bool SupercellVolumetricCloudFeature
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

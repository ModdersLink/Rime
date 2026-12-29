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
	/// GpuProbesPipelineSettings, declared in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Roboto, Talladega.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Roboto, Talladega.<br/>
	/// </remarks>
	public interface IGpuProbesPipelineSettings :
		IRenderExportedSettings
	{
		/// <summary>
		/// The type of GpuProbesPipelineSettings.UseVertexShaderDynamicReflections, which differs between games.
		/// </summary>
		/// <remarks>
		/// bool: 'Boolean' from Beyond, Excalibur, FC25, Kingston, Madden25, Morrison, Talladega.<br/>
		/// IPlatformScalableBool: 'PlatformScalableBool' from Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// </remarks>
		public union UseVertexShaderDynamicReflectionsUnion(bool, IPlatformScalableBool);

		/// <summary>
		/// The type of GpuProbesPipelineSettings.AllowCpuProbes, which differs between games.
		/// </summary>
		/// <remarks>
		/// bool: 'Boolean' from Beyond, Excalibur, FC25, Kingston, Madden25, Morrison, Roboto, Talladega.<br/>
		/// IPlatformScalableBool: 'PlatformScalableBool' from Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// </remarks>
		public union AllowCpuProbesUnion(bool, IPlatformScalableBool);

		/// <summary>
		/// The type of GpuProbesPipelineSettings.Enable, which differs between games.
		/// </summary>
		/// <remarks>
		/// bool: 'Boolean' from Beyond, Excalibur, FC25, Kingston, Madden25, Morrison, Roboto, Talladega.<br/>
		/// IPlatformScalableBool: 'PlatformScalableBool' from Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// </remarks>
		public union EnableUnion(bool, IPlatformScalableBool);

		/// <summary>
		/// The type of GpuProbesPipelineSettings.EnableDenseProbes, which differs between games.
		/// </summary>
		/// <remarks>
		/// IPlatformScalableBool: 'PlatformScalableBool' from Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// bool: 'Boolean' from FC25, Madden25.<br/>
		/// </remarks>
		public union EnableDenseProbesUnion(IPlatformScalableBool, bool);

		/// <summary>
		/// The type of GpuProbesPipelineSettings.EnablePerVertexGpuProbesInForwardOpaque, which differs between games.
		/// </summary>
		/// <remarks>
		/// IPlatformScalableBool: 'PlatformScalableBool' from Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// bool: 'Boolean' from FC25, Madden25.<br/>
		/// </remarks>
		public union EnablePerVertexGpuProbesInForwardOpaqueUnion(IPlatformScalableBool, bool);

		/// <summary>
		/// The type of GpuProbesPipelineSettings.EnablePerVertexGpuProbesInTransparent, which differs between games.
		/// </summary>
		/// <remarks>
		/// IPlatformScalableBool: 'PlatformScalableBool' from Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// bool: 'Boolean' from FC25, Madden25.<br/>
		/// </remarks>
		public union EnablePerVertexGpuProbesInTransparentUnion(IPlatformScalableBool, bool);

		/// <summary>
		/// The type of GpuProbesPipelineSettings.EnablePerVertexGpuProbesInGBufferLaydown, which differs between games.
		/// </summary>
		/// <remarks>
		/// IPlatformScalableBool: 'PlatformScalableBool' from Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// bool: 'Boolean' from FC25, Madden25.<br/>
		/// </remarks>
		public union EnablePerVertexGpuProbesInGBufferLaydownUnion(IPlatformScalableBool, bool);

		/// <summary>
		/// The type of GpuProbesPipelineSettings.EnablePresampledProbes, which differs between games.
		/// </summary>
		/// <remarks>
		/// IPlatformScalableBool: 'PlatformScalableBool' from Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// bool: 'Boolean' from FC25, Madden25.<br/>
		/// </remarks>
		public union EnablePresampledProbesUnion(IPlatformScalableBool, bool);

		/// <summary>
		/// The type of GpuProbesPipelineSettings.EnableGiGridProbes, which differs between games.
		/// </summary>
		/// <remarks>
		/// IPlatformScalableBool: 'PlatformScalableBool' from Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// bool: 'Boolean' from FC25, Madden25.<br/>
		/// </remarks>
		public union EnableGiGridProbesUnion(IPlatformScalableBool, bool);

		/// <summary>
		/// The type of GpuProbesPipelineSettings.EnablePerVertexGpuProbesInHairCustomForward, which differs between games.
		/// </summary>
		/// <remarks>
		/// bool: 'Boolean' from FC25, Madden25.<br/>
		/// IPlatformScalableBool: 'PlatformScalableBool' from FC26, Glacier, Madden26.<br/>
		/// </remarks>
		public union EnablePerVertexGpuProbesInHairCustomForwardUnion(bool, IPlatformScalableBool);

		/// <remarks>
		/// GpuProbesFormat: 'GpuProbesFormat' in Beyond, Excalibur, Kingston, Morrison, Roboto, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, Kingston, Morrison, Roboto, Talladega.<br/>
		/// Default: 0 in Beyond, Excalibur, Kingston, Morrison, Roboto, Talladega.<br/>
		/// </remarks>
		GpuProbesFormat GpuProbesFormat
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseVertexShaderDynamicReflections: 'Boolean' in Beyond, Excalibur, FC25, Kingston, Madden25, Morrison, Talladega, 'PlatformScalableBool' in Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, FC25, Kingston, Madden25, Morrison, Talladega, Blittable in Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: false in Beyond, Excalibur, FC25, Kingston, Madden25, Morrison, Talladega, { Ios: false, Linux: false, Osx: false, Ps5: false, Nx: false, Default: false, Android: false, Xb1: false, Sprout: false, Ps4: false, Xbsx: false } in Dingo_1.0.32.5, { Ios: false, Default: false, Xbsx: false, Osx: false, Xb1: false, Ps5: false, Sprout: false, Nx: false, Ps4: false, Android: false, Linux: false } in FC26, { Xb1: false, Ios: false, Ps5: false, Default: false, Xbsx: false, Linux: false, Sprout: false, Android: false, Nx: false, Ps4: false, Osx: false } in Glacier.<br/>
		/// </remarks>
		UseVertexShaderDynamicReflectionsUnion UseVertexShaderDynamicReflections
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnableParticles: 'Boolean' in Beyond, Excalibur, Kingston, Morrison, Roboto, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, Kingston, Morrison, Roboto, Talladega.<br/>
		/// Default: true in Beyond, Excalibur, Kingston, Morrison, Roboto, Talladega.<br/>
		/// </remarks>
		bool EnableParticles
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AllowCpuProbes: 'Boolean' in Beyond, Excalibur, FC25, Kingston, Madden25, Morrison, Roboto, Talladega, 'PlatformScalableBool' in Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, FC25, Kingston, Madden25, Morrison, Roboto, Talladega, Blittable in Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: true in Beyond, Excalibur, FC25, Kingston, Madden25, Morrison, Roboto, Talladega, { Ios: true, Linux: true, Osx: true, Ps5: true, Nx: true, Default: true, Android: true, Xb1: true, Sprout: true, Ps4: true, Xbsx: true } in Dingo_1.0.32.5, { Ios: true, Default: true, Xbsx: true, Osx: true, Xb1: true, Ps5: true, Sprout: true, Nx: true, Ps4: true, Android: true, Linux: true } in FC26, { Xb1: true, Ios: true, Ps5: true, Default: true, Xbsx: true, Linux: true, Sprout: true, Android: true, Nx: true, Ps4: true, Osx: true } in Glacier.<br/>
		/// </remarks>
		AllowCpuProbesUnion AllowCpuProbes
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Enable: 'Boolean' in Beyond, Excalibur, FC25, Kingston, Madden25, Morrison, Roboto, Talladega, 'PlatformScalableBool' in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, FC25, Kingston, Madden25, Morrison, Roboto, Talladega, Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: false in Beyond, Excalibur, FC25, Kingston, Madden25, Morrison, Roboto, Talladega, { Ios: false, Linux: false, Default: false, Xbsx: false, Android: false, Nx: false, Osx: false, Ps4: false, Xb1: false, Ps5: false, Sprout: false } in Dingo, { Ios: false, Linux: false, Osx: false, Ps5: false, Nx: false, Default: false, Android: false, Xb1: false, Sprout: false, Ps4: false, Xbsx: false } in Dingo_1.0.32.5, { Ios: false, Default: false, Xbsx: false, Osx: false, Xb1: false, Ps5: false, Sprout: false, Nx: false, Ps4: false, Android: false, Linux: false } in FC26, { Xb1: false, Ios: false, Ps5: false, Default: false, Xbsx: false, Linux: false, Sprout: false, Android: false, Nx: false, Ps4: false, Osx: false } in Glacier.<br/>
		/// </remarks>
		EnableUnion Enable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnableForward: 'Boolean' in Beyond, Excalibur, Kingston, Morrison, Roboto, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, Kingston, Morrison, Roboto, Talladega.<br/>
		/// Default: true in Beyond, Excalibur, Kingston, Morrison, Roboto, Talladega.<br/>
		/// </remarks>
		bool EnableForward
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PresampledProbesSource: 'PresampledProbesSource' in Dingo, Dingo_1.0.32.5, FC26, Glacier.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier.<br/>
		/// Default: 2 in Dingo, Dingo_1.0.32.5, FC26, Glacier.<br/>
		/// </remarks>
		PresampledProbesSource PresampledProbesSource
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PresampledProbesApplication: 'PresampledProbesApplication' in Dingo, Dingo_1.0.32.5, FC26, Glacier.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier.<br/>
		/// Default: 1 in Dingo, Dingo_1.0.32.5, FC26, Glacier.<br/>
		/// </remarks>
		PresampledProbesApplication PresampledProbesApplication
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DefaultLightProbeVolumeType: 'LightProbeVolumeType' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5.<br/>
		/// Default: 1 in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		LightProbeVolumeType DefaultLightProbeVolumeType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xc32f882f: 'PlatformScalableBool' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: { Ios: true, Linux: true, Default: true, Xbsx: true, Android: true, Nx: true, Osx: true, Ps4: true, Xb1: true, Ps5: true, Sprout: true } in Dingo.<br/>
		/// </remarks>
		IPlatformScalableBool _field_0xc32f882f
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xf83add50: 'PlatformScalableBool' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: { Ios: true, Linux: true, Default: true, Xbsx: true, Android: true, Nx: true, Osx: true, Ps4: true, Xb1: true, Ps5: true, Sprout: true } in Dingo.<br/>
		/// </remarks>
		IPlatformScalableBool _field_0xf83add50
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x5fba325c: 'PlatformScalableBool' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: { Ios: false, Linux: false, Default: false, Xbsx: false, Android: false, Nx: false, Osx: false, Ps4: false, Xb1: false, Ps5: false, Sprout: false } in Dingo.<br/>
		/// </remarks>
		IPlatformScalableBool _field_0x5fba325c
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xae80d3f9: 'PlatformScalableBool' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: { Ios: true, Linux: true, Default: true, Xbsx: true, Android: true, Nx: true, Osx: true, Ps4: true, Xb1: true, Ps5: true, Sprout: true } in Dingo.<br/>
		/// </remarks>
		IPlatformScalableBool _field_0xae80d3f9
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xd99b66e0: 'PlatformScalableBool' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: { Ios: false, Linux: false, Default: false, Xbsx: false, Android: false, Nx: false, Osx: false, Ps4: false, Xb1: false, Ps5: false, Sprout: false } in Dingo.<br/>
		/// </remarks>
		IPlatformScalableBool _field_0xd99b66e0
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x77bd4de6: 'PlatformScalableBool' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: { Ios: true, Linux: true, Default: true, Xbsx: true, Android: true, Nx: true, Osx: true, Ps4: true, Xb1: true, Ps5: true, Sprout: true } in Dingo.<br/>
		/// </remarks>
		IPlatformScalableBool _field_0x77bd4de6
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x5b177259: 'PlatformScalableBool' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: { Ios: true, Linux: true, Default: true, Xbsx: true, Android: true, Nx: true, Osx: true, Ps4: true, Xb1: true, Ps5: true, Sprout: true } in Dingo.<br/>
		/// </remarks>
		IPlatformScalableBool _field_0x5b177259
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x44059cf3: 'PlatformScalableBool' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: { Ios: false, Linux: false, Default: false, Xbsx: false, Android: false, Nx: false, Osx: false, Ps4: false, Xb1: false, Ps5: false, Sprout: false } in Dingo.<br/>
		/// </remarks>
		IPlatformScalableBool _field_0x44059cf3
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x93618572: 'PlatformScalableBool' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: { Ios: false, Linux: false, Default: false, Xbsx: false, Android: false, Nx: false, Osx: false, Ps4: false, Xb1: false, Ps5: false, Sprout: false } in Dingo.<br/>
		/// </remarks>
		IPlatformScalableBool _field_0x93618572
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x39572853: 'PlatformScalableBool' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: { Ios: false, Linux: false, Default: false, Xbsx: false, Android: false, Nx: false, Osx: false, Ps4: false, Xb1: false, Ps5: false, Sprout: false } in Dingo.<br/>
		/// </remarks>
		IPlatformScalableBool _field_0x39572853
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xd950aa11: 'PlatformScalableBool' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: { Ios: true, Linux: true, Default: true, Xbsx: true, Android: true, Nx: true, Osx: true, Ps4: true, Xb1: true, Ps5: true, Sprout: true } in Dingo.<br/>
		/// </remarks>
		IPlatformScalableBool _field_0xd950aa11
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x49c2d88f: 'PlatformScalableBool' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: { Ios: true, Linux: true, Default: true, Xbsx: true, Android: true, Nx: true, Osx: true, Ps4: true, Xb1: true, Ps5: true, Sprout: true } in Dingo.<br/>
		/// </remarks>
		IPlatformScalableBool _field_0x49c2d88f
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x1514f0eb: 'PlatformScalableBool' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: { Ios: false, Linux: false, Default: false, Xbsx: false, Android: false, Nx: false, Osx: false, Ps4: false, Xb1: false, Ps5: false, Sprout: false } in Dingo.<br/>
		/// </remarks>
		IPlatformScalableBool _field_0x1514f0eb
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xf5f41e60: 'PlatformScalableBool' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: { Ios: false, Linux: false, Default: false, Xbsx: false, Android: false, Nx: false, Osx: false, Ps4: false, Xb1: false, Ps5: false, Sprout: false } in Dingo.<br/>
		/// </remarks>
		IPlatformScalableBool _field_0xf5f41e60
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x01c8f3e1: 'PlatformScalableBool' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: { Ios: true, Linux: true, Default: true, Xbsx: true, Android: true, Nx: true, Osx: true, Ps4: true, Xb1: true, Ps5: true, Sprout: true } in Dingo.<br/>
		/// </remarks>
		IPlatformScalableBool _field_0x01c8f3e1
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xcbaa3d65: 'PlatformScalableBool' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: { Ios: false, Linux: false, Default: false, Xbsx: false, Android: false, Nx: false, Osx: false, Ps4: false, Xb1: false, Ps5: false, Sprout: false } in Dingo.<br/>
		/// </remarks>
		IPlatformScalableBool _field_0xcbaa3d65
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xea2e4b23: 'PlatformScalableBool' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: { Ios: false, Linux: false, Default: false, Xbsx: false, Android: false, Nx: false, Osx: false, Ps4: false, Xb1: false, Ps5: false, Sprout: false } in Dingo.<br/>
		/// </remarks>
		IPlatformScalableBool _field_0xea2e4b23
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnableDenseProbes: 'PlatformScalableBool' in Dingo_1.0.32.5, FC26, Glacier, Madden26, 'Boolean' in FC25, Madden25.<br/>
		/// Flags: Blittable in Dingo_1.0.32.5, FC26, Glacier, Madden26, Blittable | LayoutImmutable in FC25, Madden25.<br/>
		/// Default: { Ios: true, Linux: true, Osx: true, Ps5: true, Nx: true, Default: true, Android: true, Xb1: true, Sprout: true, Ps4: true, Xbsx: true } in Dingo_1.0.32.5, true in FC25, Madden25, { Ios: true, Default: true, Xbsx: true, Osx: true, Xb1: true, Ps5: true, Sprout: true, Nx: true, Ps4: true, Android: true, Linux: true } in FC26, { Xb1: true, Ios: true, Ps5: true, Default: true, Xbsx: true, Linux: true, Sprout: true, Android: true, Nx: true, Ps4: true, Osx: true } in Glacier.<br/>
		/// </remarks>
		EnableDenseProbesUnion EnableDenseProbes
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnablePerVertexGpuProbesInForwardOpaque: 'PlatformScalableBool' in Dingo_1.0.32.5, FC26, Glacier, Madden26, 'Boolean' in FC25, Madden25.<br/>
		/// Flags: Blittable in Dingo_1.0.32.5, FC26, Glacier, Madden26, Blittable | LayoutImmutable in FC25, Madden25.<br/>
		/// Default: { Ios: false, Linux: false, Osx: false, Ps5: false, Nx: false, Default: false, Android: false, Xb1: false, Sprout: false, Ps4: false, Xbsx: false } in Dingo_1.0.32.5, false in FC25, Madden25, { Ios: false, Default: false, Xbsx: false, Osx: false, Xb1: false, Ps5: false, Sprout: false, Nx: false, Ps4: false, Android: false, Linux: false } in FC26, { Xb1: false, Ios: false, Ps5: false, Default: false, Xbsx: false, Linux: false, Sprout: false, Android: false, Nx: false, Ps4: false, Osx: false } in Glacier.<br/>
		/// </remarks>
		EnablePerVertexGpuProbesInForwardOpaqueUnion EnablePerVertexGpuProbesInForwardOpaque
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnablePerVertexGpuProbesInTransparentSimple: 'PlatformScalableBool' in Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Flags: Blittable in Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: { Ios: false, Linux: false, Osx: false, Ps5: false, Nx: false, Default: false, Android: false, Xb1: false, Sprout: false, Ps4: false, Xbsx: false } in Dingo_1.0.32.5, { Ios: false, Default: false, Xbsx: false, Osx: false, Xb1: false, Ps5: false, Sprout: false, Nx: false, Ps4: false, Android: false, Linux: false } in FC26, { Xb1: false, Ios: false, Ps5: false, Default: false, Xbsx: false, Linux: false, Sprout: false, Android: false, Nx: false, Ps4: false, Osx: false } in Glacier.<br/>
		/// </remarks>
		IPlatformScalableBool EnablePerVertexGpuProbesInTransparentSimple
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnablePerVertexGpuProbesInForwardOpaqueSimple: 'PlatformScalableBool' in Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Flags: Blittable in Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: { Ios: false, Linux: false, Osx: false, Ps5: false, Nx: false, Default: false, Android: false, Xb1: false, Sprout: false, Ps4: false, Xbsx: false } in Dingo_1.0.32.5, { Ios: false, Default: false, Xbsx: false, Osx: false, Xb1: false, Ps5: false, Sprout: false, Nx: false, Ps4: false, Android: false, Linux: false } in FC26, { Xb1: false, Ios: false, Ps5: false, Default: false, Xbsx: false, Linux: false, Sprout: false, Android: false, Nx: false, Ps4: false, Osx: false } in Glacier.<br/>
		/// </remarks>
		IPlatformScalableBool EnablePerVertexGpuProbesInForwardOpaqueSimple
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x57d8c088: 'PlatformScalableBool' in Dingo_1.0.32.5.<br/>
		/// Flags: Blittable in Dingo_1.0.32.5.<br/>
		/// Default: { Ios: true, Linux: true, Osx: true, Ps5: true, Nx: true, Default: true, Android: true, Xb1: true, Sprout: true, Ps4: true, Xbsx: true } in Dingo_1.0.32.5.<br/>
		/// </remarks>
		IPlatformScalableBool _field_0x57d8c088
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnablePerVertexGpuProbesInTransparent: 'PlatformScalableBool' in Dingo_1.0.32.5, FC26, Glacier, Madden26, 'Boolean' in FC25, Madden25.<br/>
		/// Flags: Blittable in Dingo_1.0.32.5, FC26, Glacier, Madden26, Blittable | LayoutImmutable in FC25, Madden25.<br/>
		/// Default: { Ios: false, Linux: false, Osx: false, Ps5: false, Nx: false, Default: false, Android: false, Xb1: false, Sprout: false, Ps4: false, Xbsx: false } in Dingo_1.0.32.5, false in FC25, Madden25, { Ios: false, Default: false, Xbsx: false, Osx: false, Xb1: false, Ps5: false, Sprout: false, Nx: false, Ps4: false, Android: false, Linux: false } in FC26, { Xb1: false, Ios: false, Ps5: false, Default: false, Xbsx: false, Linux: false, Sprout: false, Android: false, Nx: false, Ps4: false, Osx: false } in Glacier.<br/>
		/// </remarks>
		EnablePerVertexGpuProbesInTransparentUnion EnablePerVertexGpuProbesInTransparent
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnablePerVertexGpuProbesInGBufferLaydown: 'PlatformScalableBool' in Dingo_1.0.32.5, FC26, Glacier, Madden26, 'Boolean' in FC25, Madden25.<br/>
		/// Flags: Blittable in Dingo_1.0.32.5, FC26, Glacier, Madden26, Blittable | LayoutImmutable in FC25, Madden25.<br/>
		/// Default: { Ios: false, Linux: false, Osx: false, Ps5: false, Nx: false, Default: false, Android: false, Xb1: false, Sprout: false, Ps4: false, Xbsx: false } in Dingo_1.0.32.5, false in FC25, Madden25, { Ios: false, Default: false, Xbsx: false, Osx: false, Xb1: false, Ps5: false, Sprout: false, Nx: false, Ps4: false, Android: false, Linux: false } in FC26, { Xb1: false, Ios: false, Ps5: false, Default: false, Xbsx: false, Linux: false, Sprout: false, Android: false, Nx: false, Ps4: false, Osx: false } in Glacier.<br/>
		/// </remarks>
		EnablePerVertexGpuProbesInGBufferLaydownUnion EnablePerVertexGpuProbesInGBufferLaydown
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnablePresampledProbes: 'PlatformScalableBool' in Dingo_1.0.32.5, FC26, Glacier, Madden26, 'Boolean' in FC25, Madden25.<br/>
		/// Flags: Blittable in Dingo_1.0.32.5, FC26, Glacier, Madden26, Blittable | LayoutImmutable in FC25, Madden25.<br/>
		/// Default: { Ios: true, Linux: true, Osx: true, Ps5: true, Nx: true, Default: true, Android: true, Xb1: true, Sprout: true, Ps4: true, Xbsx: true } in Dingo_1.0.32.5, true in FC25, Madden25, { Ios: true, Default: true, Xbsx: true, Osx: true, Xb1: true, Ps5: true, Sprout: true, Nx: true, Ps4: true, Android: true, Linux: true } in FC26, { Xb1: true, Ios: true, Ps5: true, Default: true, Xbsx: true, Linux: true, Sprout: true, Android: true, Nx: true, Ps4: true, Osx: true } in Glacier.<br/>
		/// </remarks>
		EnablePresampledProbesUnion EnablePresampledProbes
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnableWeightedDeferredGpuProbes: 'PlatformScalableBool' in Dingo_1.0.32.5, Glacier.<br/>
		/// Flags: Blittable in Dingo_1.0.32.5, Glacier.<br/>
		/// Default: { Ios: false, Linux: false, Osx: false, Ps5: false, Nx: false, Default: false, Android: false, Xb1: false, Sprout: false, Ps4: false, Xbsx: false } in Dingo_1.0.32.5, { Xb1: false, Ios: false, Ps5: false, Default: false, Xbsx: false, Linux: false, Sprout: false, Android: false, Nx: false, Ps4: false, Osx: false } in Glacier.<br/>
		/// </remarks>
		IPlatformScalableBool EnableWeightedDeferredGpuProbes
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnablePrefetchedProbes: 'PlatformScalableBool' in Dingo_1.0.32.5, FC26, Glacier.<br/>
		/// Flags: Blittable in Dingo_1.0.32.5, FC26, Glacier.<br/>
		/// Default: { Ios: true, Linux: true, Osx: true, Ps5: true, Nx: true, Default: true, Android: true, Xb1: true, Sprout: true, Ps4: true, Xbsx: true } in Dingo_1.0.32.5, { Ios: true, Default: true, Xbsx: true, Osx: true, Xb1: true, Ps5: true, Sprout: true, Nx: true, Ps4: true, Android: true, Linux: true } in FC26, { Xb1: true, Ios: true, Ps5: true, Default: true, Xbsx: true, Linux: true, Sprout: true, Android: true, Nx: true, Ps4: true, Osx: true } in Glacier.<br/>
		/// </remarks>
		IPlatformScalableBool EnablePrefetchedProbes
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnableGiGridProbes: 'PlatformScalableBool' in Dingo_1.0.32.5, FC26, Glacier, Madden26, 'Boolean' in FC25, Madden25.<br/>
		/// Flags: Blittable in Dingo_1.0.32.5, FC26, Glacier, Madden26, Blittable | LayoutImmutable in FC25, Madden25.<br/>
		/// Default: { Ios: true, Linux: true, Osx: true, Ps5: true, Nx: true, Default: true, Android: true, Xb1: true, Sprout: true, Ps4: true, Xbsx: true } in Dingo_1.0.32.5, true in FC25, Madden25, { Ios: true, Default: true, Xbsx: true, Osx: true, Xb1: true, Ps5: true, Sprout: true, Nx: true, Ps4: true, Android: true, Linux: true } in FC26, { Xb1: true, Ios: true, Ps5: true, Default: true, Xbsx: true, Linux: true, Sprout: true, Android: true, Nx: true, Ps4: true, Osx: true } in Glacier.<br/>
		/// </remarks>
		EnableGiGridProbesUnion EnableGiGridProbes
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x5629c604: 'PlatformScalableBool' in Dingo_1.0.32.5.<br/>
		/// Flags: Blittable in Dingo_1.0.32.5.<br/>
		/// Default: { Ios: false, Linux: false, Osx: false, Ps5: false, Nx: false, Default: false, Android: false, Xb1: false, Sprout: false, Ps4: false, Xbsx: false } in Dingo_1.0.32.5.<br/>
		/// </remarks>
		IPlatformScalableBool _field_0x5629c604
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseSpgi: 'Boolean' in Excalibur.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur.<br/>
		/// Default: true in Excalibur.<br/>
		/// </remarks>
		bool UseSpgi
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GpuProbesPipelineFormat: 'GpuProbesPipelineFormat' in FC25, Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Madden25, Blittable in Madden26.<br/>
		/// Default: 2 in FC25, Madden25.<br/>
		/// </remarks>
		GpuProbesPipelineFormat GpuProbesPipelineFormat
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnablePerVertexGpuProbesInHairCustomForward: 'Boolean' in FC25, Madden25, 'PlatformScalableBool' in FC26, Glacier, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Madden25, Blittable in FC26, Glacier, Madden26.<br/>
		/// Default: false in FC25, Madden25, { Ios: false, Default: false, Xbsx: false, Osx: false, Xb1: false, Ps5: false, Sprout: false, Nx: false, Ps4: false, Android: false, Linux: false } in FC26, { Xb1: false, Ios: false, Ps5: false, Default: false, Xbsx: false, Linux: false, Sprout: false, Android: false, Nx: false, Ps4: false, Osx: false } in Glacier.<br/>
		/// </remarks>
		EnablePerVertexGpuProbesInHairCustomForwardUnion EnablePerVertexGpuProbesInHairCustomForward
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LegacyCpuProbeDBSupport: 'Boolean' in FC25, FC26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26.<br/>
		/// Default: true in FC25, FC26.<br/>
		/// </remarks>
		bool LegacyCpuProbeDBSupport
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnablePerVertexGpuProbesInForwardSimple: 'Boolean' in FC25, Madden25.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Madden25.<br/>
		/// Default: false in FC25, Madden25.<br/>
		/// </remarks>
		bool EnablePerVertexGpuProbesInForwardSimple
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseVertexShaderGBufferLaydown: 'Boolean' in Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: false in Kingston.<br/>
		/// </remarks>
		bool UseVertexShaderGBufferLaydown
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseVertexShaderForward: 'Boolean' in Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: false in Kingston.<br/>
		/// </remarks>
		bool UseVertexShaderForward
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

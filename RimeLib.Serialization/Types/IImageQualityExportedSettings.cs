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
	/// ImageQualityExportedSettings, declared in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
	/// </remarks>
	public interface IImageQualityExportedSettings :
		IRenderExportedSettings
	{
		/// <summary>
		/// The type of ImageQualityExportedSettings.OceanEnable, which differs between games.
		/// </summary>
		/// <remarks>
		/// IPlatformScalableBool: 'PlatformScalableBool' from Dingo_1.0.32.5.<br/>
		/// bool: 'Boolean' from FC26, Glacier, Madden26.<br/>
		/// </remarks>
		public union OceanEnableUnion(IPlatformScalableBool, bool);

		/// <remarks>
		/// ForwardMsaaSampleDescs: 'PlatformScalableMsaaSampleDescArray' in Dingo, Dingo_1.0.32.5, FC26.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5, FC26.<br/>
		/// Default: { Ios: null, Linux: null, Default: null, Ps5: null, Android: null, Nx: null, Osx: null, Ps4: null, Xb1: null, Sprout: null, Xbsx: null } in Dingo, { Ios: null, Linux: null, Osx: null, Sprout: null, Nx: null, Default: null, Android: null, Xb1: null, Xbsx: null, Ps4: null, Ps5: null } in Dingo_1.0.32.5, { Ios: null, Default: null, Xbsx: null, Osx: null, Xb1: null, Ps5: null, Sprout: null, Nx: null, Ps4: null, Android: null, Linux: null } in FC26.<br/>
		/// </remarks>
		IPlatformScalableMsaaSampleDescArray ForwardMsaaSampleDescs
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x5173257b: 'PlatformScalableUint' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: { Ios: 1024, Linux: 1024, Default: 1024, Xbsx: 1024, Android: 1024, Nx: 1024, Osx: 1024, Ps4: 1024, Xb1: 1024, Ps5: 1024, Sprout: 1024 } in Dingo.<br/>
		/// </remarks>
		IPlatformScalableUint _field_0x5173257b
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x29654cd9: 'PlatformScalableUint' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: { Ios: 7, Linux: 7, Default: 7, Xbsx: 7, Android: 7, Nx: 7, Osx: 7, Ps4: 7, Xb1: 7, Ps5: 7, Sprout: 7 } in Dingo.<br/>
		/// </remarks>
		IPlatformScalableUint _field_0x29654cd9
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x0061ed77: 'PlatformScalableUint' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: { Ios: 256, Linux: 256, Default: 256, Xbsx: 256, Android: 256, Nx: 256, Osx: 256, Ps4: 256, Xb1: 256, Ps5: 256, Sprout: 256 } in Dingo.<br/>
		/// </remarks>
		IPlatformScalableUint _field_0x0061ed77
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LocalIBLCoverageSupport: 'LocalIBLCoverageSupport' in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: 0 in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// </remarks>
		LocalIBLCoverageSupport LocalIBLCoverageSupport
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MicroshadowingVersion: 'MicroshadowingVersion' in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: 2 in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// </remarks>
		MicroshadowingVersion MicroshadowingVersion
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x0d55f956: 'PlatformScalableBool' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: { Ios: true, Linux: true, Default: true, Xbsx: true, Android: true, Nx: true, Osx: true, Ps4: true, Xb1: true, Ps5: true, Sprout: true } in Dingo.<br/>
		/// </remarks>
		IPlatformScalableBool _field_0x0d55f956
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xea68dcbf: 'PlatformScalableBool' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: { Ios: false, Linux: false, Default: false, Xbsx: false, Android: false, Nx: false, Osx: false, Ps4: false, Xb1: false, Ps5: false, Sprout: false } in Dingo.<br/>
		/// </remarks>
		IPlatformScalableBool _field_0xea68dcbf
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x39b20423: 'PlatformScalableBool' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: { Ios: false, Linux: false, Default: false, Xbsx: true, Android: false, Nx: false, Osx: false, Ps4: false, Xb1: false, Ps5: true, Sprout: false } in Dingo.<br/>
		/// </remarks>
		IPlatformScalableBool _field_0x39b20423
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x74325451: 'PlatformScalableBool' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: { Ios: false, Linux: false, Default: false, Xbsx: false, Android: false, Nx: false, Osx: false, Ps4: false, Xb1: false, Ps5: false, Sprout: false } in Dingo.<br/>
		/// </remarks>
		IPlatformScalableBool _field_0x74325451
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xbf33d14f: 'PlatformScalableBool' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: { Ios: false, Linux: false, Default: true, Xbsx: true, Android: false, Nx: false, Osx: false, Ps4: false, Xb1: false, Ps5: true, Sprout: false } in Dingo.<br/>
		/// </remarks>
		IPlatformScalableBool _field_0xbf33d14f
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DynamicAOEnable: 'PlatformScalableBool' in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: { Ios: true, Linux: true, Default: true, Xbsx: true, Android: true, Nx: true, Osx: true, Ps4: true, Xb1: true, Ps5: true, Sprout: true } in Dingo, { Ios: true, Linux: true, Osx: true, Ps5: true, Nx: true, Default: true, Android: true, Xb1: true, Sprout: true, Ps4: true, Xbsx: true } in Dingo_1.0.32.5, { Ios: true, Default: true, Xbsx: true, Osx: true, Xb1: true, Ps5: true, Sprout: true, Nx: true, Ps4: true, Android: true, Linux: true } in FC26, Madden26, { Xb1: true, Ios: true, Ps5: true, Default: true, Xbsx: true, Linux: true, Sprout: true, Android: true, Nx: true, Ps4: true, Osx: true } in Glacier.<br/>
		/// </remarks>
		IPlatformScalableBool DynamicAOEnable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ScreenSpaceRaytraceEnable: 'PlatformScalableBool' in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: { Ios: true, Linux: true, Default: true, Xbsx: true, Android: true, Nx: true, Osx: true, Ps4: true, Xb1: true, Ps5: true, Sprout: true } in Dingo, { Ios: true, Linux: true, Osx: true, Ps5: true, Nx: true, Default: true, Android: true, Xb1: true, Sprout: true, Ps4: true, Xbsx: true } in Dingo_1.0.32.5, { Ios: true, Default: true, Xbsx: true, Osx: true, Xb1: true, Ps5: true, Sprout: true, Nx: true, Ps4: true, Android: true, Linux: true } in FC26, Madden26, { Xb1: true, Ios: true, Ps5: true, Default: true, Xbsx: true, Linux: true, Sprout: true, Android: true, Nx: true, Ps4: true, Osx: true } in Glacier.<br/>
		/// </remarks>
		IPlatformScalableBool ScreenSpaceRaytraceEnable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xdc40e823: 'PlatformScalableBool' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: { Ios: false, Linux: false, Default: false, Xbsx: false, Android: false, Nx: false, Osx: false, Ps4: false, Xb1: false, Ps5: false, Sprout: false } in Dingo.<br/>
		/// </remarks>
		IPlatformScalableBool _field_0xdc40e823
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xf6fba8f0: 'PlatformScalableBool' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: { Ios: false, Linux: false, Default: false, Xbsx: false, Android: false, Nx: false, Osx: false, Ps4: false, Xb1: false, Ps5: false, Sprout: false } in Dingo.<br/>
		/// </remarks>
		IPlatformScalableBool _field_0xf6fba8f0
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x79a1f19a: 'PlatformScalableBool' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: { Ios: true, Linux: true, Default: true, Xbsx: true, Android: true, Nx: true, Osx: true, Ps4: true, Xb1: true, Ps5: true, Sprout: true } in Dingo.<br/>
		/// </remarks>
		IPlatformScalableBool _field_0x79a1f19a
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x94f71cae: 'PlatformScalableBool' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: { Ios: true, Linux: true, Default: true, Xbsx: true, Android: true, Nx: true, Osx: true, Ps4: true, Xb1: true, Ps5: true, Sprout: true } in Dingo.<br/>
		/// </remarks>
		IPlatformScalableBool _field_0x94f71cae
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xdabda344: 'PlatformScalableBool' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: { Ios: false, Linux: false, Default: false, Xbsx: false, Android: false, Nx: false, Osx: false, Ps4: false, Xb1: false, Ps5: false, Sprout: false } in Dingo.<br/>
		/// </remarks>
		IPlatformScalableBool _field_0xdabda344
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x78ab1da4: 'PlatformScalableBool' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: { Ios: false, Linux: false, Default: true, Xbsx: true, Android: false, Nx: false, Osx: false, Ps4: false, Xb1: false, Ps5: true, Sprout: false } in Dingo.<br/>
		/// </remarks>
		IPlatformScalableBool _field_0x78ab1da4
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x5dc2bc16: 'PlatformScalableBool' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: { Ios: true, Linux: true, Default: true, Xbsx: true, Android: true, Nx: true, Osx: true, Ps4: true, Xb1: true, Ps5: true, Sprout: true } in Dingo.<br/>
		/// </remarks>
		IPlatformScalableBool _field_0x5dc2bc16
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x5b237106: 'PlatformScalableBool' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: { Ios: true, Linux: true, Default: true, Xbsx: true, Android: true, Nx: true, Osx: true, Ps4: true, Xb1: true, Ps5: true, Sprout: true } in Dingo.<br/>
		/// </remarks>
		IPlatformScalableBool _field_0x5b237106
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x5ba7ef3b: 'PlatformScalableBool' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: { Ios: true, Linux: true, Default: true, Xbsx: true, Android: true, Nx: true, Osx: true, Ps4: true, Xb1: true, Ps5: true, Sprout: true } in Dingo.<br/>
		/// </remarks>
		IPlatformScalableBool _field_0x5ba7ef3b
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x5a436ff5: 'PlatformScalableBool' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: { Ios: false, Linux: false, Default: true, Xbsx: true, Android: false, Nx: false, Osx: false, Ps4: false, Xb1: false, Ps5: true, Sprout: false } in Dingo.<br/>
		/// </remarks>
		IPlatformScalableBool _field_0x5a436ff5
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xda2d7544: 'PlatformScalableBool' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: { Ios: true, Linux: true, Default: true, Xbsx: true, Android: true, Nx: true, Osx: true, Ps4: true, Xb1: true, Ps5: true, Sprout: true } in Dingo.<br/>
		/// </remarks>
		IPlatformScalableBool _field_0xda2d7544
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xf96d743c: 'PlatformScalableBool' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: { Ios: false, Linux: false, Default: true, Xbsx: true, Android: false, Nx: false, Osx: false, Ps4: false, Xb1: false, Ps5: true, Sprout: false } in Dingo.<br/>
		/// </remarks>
		IPlatformScalableBool _field_0xf96d743c
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x28a7b411: 'PlatformScalableBool' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: { Ios: false, Linux: false, Default: false, Xbsx: false, Android: false, Nx: false, Osx: false, Ps4: false, Xb1: false, Ps5: false, Sprout: false } in Dingo.<br/>
		/// </remarks>
		IPlatformScalableBool _field_0x28a7b411
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xacf58102: 'PlatformScalableBool' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: { Ios: true, Linux: true, Default: true, Xbsx: true, Android: true, Nx: true, Osx: true, Ps4: true, Xb1: true, Ps5: true, Sprout: true } in Dingo.<br/>
		/// </remarks>
		IPlatformScalableBool _field_0xacf58102
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xdae63d81: 'PlatformScalableBool' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: { Ios: false, Linux: false, Default: true, Xbsx: false, Android: false, Nx: false, Osx: false, Ps4: false, Xb1: false, Ps5: false, Sprout: false } in Dingo.<br/>
		/// </remarks>
		IPlatformScalableBool _field_0xdae63d81
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xa4791ee2: 'PlatformScalableBool' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: { Ios: true, Linux: true, Default: true, Xbsx: true, Android: true, Nx: true, Osx: true, Ps4: true, Xb1: true, Ps5: true, Sprout: true } in Dingo.<br/>
		/// </remarks>
		IPlatformScalableBool _field_0xa4791ee2
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xc241ae62: 'PlatformScalableBool' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: { Ios: true, Linux: true, Default: true, Xbsx: true, Android: true, Nx: true, Osx: true, Ps4: true, Xb1: true, Ps5: true, Sprout: true } in Dingo.<br/>
		/// </remarks>
		IPlatformScalableBool _field_0xc241ae62
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x7df9b1a0: 'PlatformScalableBool' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: { Ios: false, Linux: false, Default: false, Xbsx: false, Android: false, Nx: false, Osx: false, Ps4: false, Xb1: false, Ps5: false, Sprout: false } in Dingo.<br/>
		/// </remarks>
		IPlatformScalableBool _field_0x7df9b1a0
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x1d100346: 'PlatformScalableBool' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: { Ios: false, Linux: false, Default: false, Xbsx: false, Android: false, Nx: false, Osx: false, Ps4: false, Xb1: false, Ps5: false, Sprout: false } in Dingo.<br/>
		/// </remarks>
		IPlatformScalableBool _field_0x1d100346
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x3ec14df0: 'PlatformScalableBool' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: { Ios: false, Linux: false, Default: true, Xbsx: true, Android: false, Nx: false, Osx: false, Ps4: false, Xb1: false, Ps5: true, Sprout: false } in Dingo.<br/>
		/// </remarks>
		IPlatformScalableBool _field_0x3ec14df0
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x48e48748: 'PlatformScalableBool' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: { Ios: false, Linux: false, Default: true, Xbsx: false, Android: false, Nx: false, Osx: false, Ps4: false, Xb1: false, Ps5: false, Sprout: false } in Dingo.<br/>
		/// </remarks>
		IPlatformScalableBool _field_0x48e48748
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MotionBlurEnable: 'PlatformScalableBool' in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: { Ios: true, Linux: true, Default: true, Xbsx: true, Android: true, Nx: true, Osx: true, Ps4: true, Xb1: true, Ps5: true, Sprout: true } in Dingo, { Ios: true, Linux: true, Osx: true, Ps5: true, Nx: true, Default: true, Android: true, Xb1: true, Sprout: true, Ps4: true, Xbsx: true } in Dingo_1.0.32.5, { Ios: true, Default: true, Xbsx: true, Osx: true, Xb1: true, Ps5: true, Sprout: true, Nx: true, Ps4: true, Android: true, Linux: true } in FC26, Madden26, { Xb1: true, Ios: true, Ps5: true, Default: true, Xbsx: true, Linux: true, Sprout: true, Android: true, Nx: true, Ps4: true, Osx: true } in Glacier.<br/>
		/// </remarks>
		IPlatformScalableBool MotionBlurEnable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DitheringBandingMitigationEnable: 'PlatformScalableBool' in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Default: { Ios: false, Linux: false, Default: true, Xbsx: true, Android: false, Nx: false, Osx: false, Ps4: false, Xb1: false, Ps5: true, Sprout: false } in Dingo, { Ios: false, Linux: false, Osx: false, Ps5: true, Nx: false, Default: true, Android: false, Xb1: false, Sprout: false, Ps4: false, Xbsx: true } in Dingo_1.0.32.5, { Xb1: false, Ios: false, Ps5: true, Default: true, Xbsx: true, Linux: false, Sprout: false, Android: false, Nx: false, Ps4: false, Osx: false } in Glacier.<br/>
		/// </remarks>
		IPlatformScalableBool DitheringBandingMitigationEnable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x64d34dd7: 'PlatformScalableBool' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: { Ios: false, Linux: false, Default: false, Xbsx: false, Android: false, Nx: false, Osx: false, Ps4: false, Xb1: false, Ps5: false, Sprout: false } in Dingo.<br/>
		/// </remarks>
		IPlatformScalableBool _field_0x64d34dd7
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x082ac57b: 'PlatformScalableBool' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: { Ios: false, Linux: false, Default: false, Xbsx: false, Android: false, Nx: false, Osx: false, Ps4: false, Xb1: false, Ps5: false, Sprout: false } in Dingo.<br/>
		/// </remarks>
		IPlatformScalableBool _field_0x082ac57b
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xa3846232: 'Boolean' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: false in Dingo.<br/>
		/// </remarks>
		bool _field_0xa3846232
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xd96b5fee: 'Boolean' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: false in Dingo.<br/>
		/// </remarks>
		bool _field_0xd96b5fee
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LightCulling_MaximumVisibleAnalyticLights: 'PlatformScalableUint' in Dingo_1.0.32.5, Glacier.<br/>
		/// Flags: Blittable in Dingo_1.0.32.5, Glacier.<br/>
		/// Default: { Ios: 1024, Linux: 1024, Osx: 1024, Ps5: 1024, Nx: 1024, Default: 1024, Android: 1024, Xb1: 1024, Sprout: 1024, Ps4: 1024, Xbsx: 1024 } in Dingo_1.0.32.5, { Xb1: 1024, Ios: 1024, Ps5: 1024, Default: 1024, Xbsx: 1024, Linux: 1024, Sprout: 1024, Android: 1024, Nx: 1024, Ps4: 1024, Osx: 1024 } in Glacier.<br/>
		/// </remarks>
		IPlatformScalableUint LightCulling_MaximumVisibleAnalyticLights
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LightCulling_DepthBitsetLog2: 'PlatformScalableUint' in Dingo_1.0.32.5, Glacier.<br/>
		/// Flags: Blittable in Dingo_1.0.32.5, Glacier.<br/>
		/// Default: { Ios: 7, Linux: 7, Osx: 7, Ps5: 7, Nx: 7, Default: 7, Android: 7, Xb1: 7, Sprout: 7, Ps4: 7, Xbsx: 7 } in Dingo_1.0.32.5, { Xb1: 7, Ios: 7, Ps5: 7, Default: 7, Xbsx: 7, Linux: 7, Sprout: 7, Android: 7, Nx: 7, Ps4: 7, Osx: 7 } in Glacier.<br/>
		/// </remarks>
		IPlatformScalableUint LightCulling_DepthBitsetLog2
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LightCulling_MaximumVisibleReflections: 'PlatformScalableUint' in Dingo_1.0.32.5, Glacier.<br/>
		/// Flags: Blittable in Dingo_1.0.32.5, Glacier.<br/>
		/// Default: { Ios: 256, Linux: 256, Osx: 256, Ps5: 256, Nx: 256, Default: 256, Android: 256, Xb1: 256, Sprout: 256, Ps4: 256, Xbsx: 256 } in Dingo_1.0.32.5, { Xb1: 1024, Ios: 1024, Ps5: 1024, Default: 1024, Xbsx: 1024, Linux: 1024, Sprout: 1024, Android: 1024, Nx: 1024, Ps4: 1024, Osx: 1024 } in Glacier.<br/>
		/// </remarks>
		IPlatformScalableUint LightCulling_MaximumVisibleReflections
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x0d4f68b3: 'PlatformScalableBool' in Dingo_1.0.32.5.<br/>
		/// Flags: Blittable in Dingo_1.0.32.5.<br/>
		/// Default: { Ios: false, Linux: false, Osx: false, Ps5: false, Nx: false, Default: true, Android: false, Xb1: false, Sprout: false, Ps4: false, Xbsx: false } in Dingo_1.0.32.5.<br/>
		/// </remarks>
		IPlatformScalableBool _field_0x0d4f68b3
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EmitVelocityInBasePass: 'PlatformScalableBool' in Dingo_1.0.32.5, FC26, Glacier.<br/>
		/// Flags: Blittable in Dingo_1.0.32.5, FC26, Glacier.<br/>
		/// Default: { Ios: false, Linux: false, Osx: false, Ps5: false, Nx: false, Default: false, Android: false, Xb1: false, Sprout: false, Ps4: false, Xbsx: false } in Dingo_1.0.32.5, { Ios: false, Default: false, Xbsx: false, Osx: false, Xb1: false, Ps5: false, Sprout: false, Nx: false, Ps4: false, Android: false, Linux: false } in FC26, { Xb1: false, Ios: false, Ps5: false, Default: false, Xbsx: false, Linux: false, Sprout: false, Android: false, Nx: false, Ps4: false, Osx: false } in Glacier.<br/>
		/// </remarks>
		IPlatformScalableBool EmitVelocityInBasePass
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GBufferLayoutHighEndModeEnable: 'PlatformScalableBool' in Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: Blittable in Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Default: { Ios: false, Linux: false, Osx: false, Ps5: true, Nx: false, Default: true, Android: false, Xb1: false, Sprout: false, Ps4: false, Xbsx: true } in Dingo_1.0.32.5, { Default: true, Ios: false, Ps5: true, Nx: false, Ps4: false, Xbsx: true, Linux: false, Xb1: false, Android: false, Osx: false } in FC25, Madden25, { Ios: false, Default: true, Xbsx: false, Osx: false, Xb1: false, Ps5: false, Sprout: false, Nx: false, Ps4: false, Android: false, Linux: false } in FC26, { Xb1: false, Ios: false, Ps5: true, Default: true, Xbsx: true, Linux: false, Sprout: false, Android: false, Nx: false, Ps4: false, Osx: false } in Glacier, { Ios: false, Default: true, Xbsx: true, Osx: false, Xb1: false, Ps5: true, Sprout: false, Nx: false, Ps4: false, Android: false, Linux: false } in Madden26.<br/>
		/// </remarks>
		IPlatformScalableBool GBufferLayoutHighEndModeEnable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ForwardSimplePassesEnable: 'PlatformScalableBool' in Dingo_1.0.32.5, FC26, Glacier.<br/>
		/// Flags: Blittable in Dingo_1.0.32.5, FC26, Glacier.<br/>
		/// Default: { Ios: true, Linux: true, Osx: true, Ps5: true, Nx: true, Default: true, Android: true, Xb1: true, Sprout: true, Ps4: true, Xbsx: true } in Dingo_1.0.32.5, { Ios: true, Default: true, Xbsx: true, Osx: true, Xb1: true, Ps5: true, Sprout: true, Nx: true, Ps4: true, Android: true, Linux: true } in FC26, { Xb1: true, Ios: true, Ps5: true, Default: true, Xbsx: true, Linux: true, Sprout: true, Android: true, Nx: true, Ps4: true, Osx: true } in Glacier.<br/>
		/// </remarks>
		IPlatformScalableBool ForwardSimplePassesEnable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ShadowDenoiserEnable: 'PlatformScalableBool' in Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Flags: Blittable in Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: { Ios: true, Linux: true, Osx: true, Ps5: true, Nx: true, Default: true, Android: true, Xb1: true, Sprout: true, Ps4: true, Xbsx: true } in Dingo_1.0.32.5, { Ios: true, Default: true, Xbsx: true, Osx: true, Xb1: true, Ps5: true, Sprout: true, Nx: true, Ps4: true, Android: true, Linux: true } in FC26, Madden26, { Xb1: true, Ios: true, Ps5: true, Default: true, Xbsx: true, Linux: true, Sprout: true, Android: true, Nx: true, Ps4: true, Osx: true } in Glacier.<br/>
		/// </remarks>
		IPlatformScalableBool ShadowDenoiserEnable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x39f92072: 'PlatformScalableBool' in Dingo_1.0.32.5.<br/>
		/// Flags: Blittable in Dingo_1.0.32.5.<br/>
		/// Default: { Ios: false, Linux: false, Osx: false, Ps5: true, Nx: false, Default: true, Android: false, Xb1: false, Sprout: false, Ps4: false, Xbsx: true } in Dingo_1.0.32.5.<br/>
		/// </remarks>
		IPlatformScalableBool _field_0x39f92072
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CircularDofEnable: 'PlatformScalableBool' in Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Flags: Blittable in Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: { Ios: true, Linux: true, Osx: true, Ps5: true, Nx: true, Default: true, Android: true, Xb1: true, Sprout: true, Ps4: true, Xbsx: true } in Dingo_1.0.32.5, { Ios: true, Default: true, Xbsx: true, Osx: true, Xb1: true, Ps5: true, Sprout: true, Nx: true, Ps4: true, Android: true, Linux: true } in FC26, Madden26, { Xb1: true, Ios: true, Ps5: true, Default: true, Xbsx: true, Linux: true, Sprout: true, Android: true, Nx: true, Ps4: true, Osx: true } in Glacier.<br/>
		/// </remarks>
		IPlatformScalableBool CircularDofEnable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OceanEnable: 'PlatformScalableBool' in Dingo_1.0.32.5, 'Boolean' in FC26, Glacier, Madden26.<br/>
		/// Flags: Blittable in Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: { Ios: true, Linux: true, Osx: true, Ps5: true, Nx: true, Default: true, Android: true, Xb1: true, Sprout: true, Ps4: true, Xbsx: true } in Dingo_1.0.32.5, true in FC26, Glacier, Madden26.<br/>
		/// </remarks>
		OceanEnableUnion OceanEnable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FFTBloomEnable: 'PlatformScalableBool' in Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Flags: Blittable in Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: { Ios: true, Linux: true, Osx: true, Ps5: true, Nx: true, Default: true, Android: true, Xb1: true, Sprout: true, Ps4: true, Xbsx: true } in Dingo_1.0.32.5, { Ios: true, Default: true, Xbsx: true, Osx: true, Xb1: true, Ps5: true, Sprout: true, Nx: true, Ps4: true, Android: true, Linux: true } in FC26, Madden26, { Xb1: true, Ios: true, Ps5: true, Default: true, Xbsx: true, Linux: true, Sprout: true, Android: true, Nx: true, Ps4: true, Osx: true } in Glacier.<br/>
		/// </remarks>
		IPlatformScalableBool FFTBloomEnable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ForwardWithoutStencilEnable: 'PlatformScalableBool' in Dingo_1.0.32.5, FC26.<br/>
		/// Flags: Blittable in Dingo_1.0.32.5, FC26.<br/>
		/// Default: { Ios: false, Linux: false, Osx: false, Ps5: false, Nx: false, Default: false, Android: false, Xb1: false, Sprout: false, Ps4: false, Xbsx: false } in Dingo_1.0.32.5, { Ios: false, Default: false, Xbsx: false, Osx: false, Xb1: false, Ps5: false, Sprout: false, Nx: false, Ps4: false, Android: false, Linux: false } in FC26.<br/>
		/// </remarks>
		IPlatformScalableBool ForwardWithoutStencilEnable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HairTransparentShadowReceiveAllow: 'PlatformScalableBool' in Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Flags: Blittable in Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: { Ios: false, Linux: false, Osx: false, Ps5: false, Nx: false, Default: false, Android: false, Xb1: false, Sprout: false, Ps4: false, Xbsx: false } in Dingo_1.0.32.5, { Ios: false, Default: false, Xbsx: false, Osx: false, Xb1: false, Ps5: false, Sprout: false, Nx: false, Ps4: false, Android: false, Linux: false } in FC26, Madden26, { Xb1: false, Ios: false, Ps5: false, Default: false, Xbsx: false, Linux: false, Sprout: false, Android: false, Nx: false, Ps4: false, Osx: false } in Glacier.<br/>
		/// </remarks>
		IPlatformScalableBool HairTransparentShadowReceiveAllow
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TemporalAADisocclusionRejectionStencilIdEnable: 'PlatformScalableBool' in Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Flags: Blittable in Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: { Ios: true, Linux: true, Osx: true, Ps5: true, Nx: true, Default: true, Android: true, Xb1: true, Sprout: true, Ps4: true, Xbsx: true } in Dingo_1.0.32.5, { Ios: true, Default: true, Xbsx: true, Osx: true, Xb1: true, Ps5: true, Sprout: true, Nx: true, Ps4: true, Android: true, Linux: true } in FC26, Madden26, { Xb1: true, Ios: true, Ps5: true, Default: true, Xbsx: true, Linux: true, Sprout: true, Android: true, Nx: true, Ps4: true, Osx: true } in Glacier.<br/>
		/// </remarks>
		IPlatformScalableBool TemporalAADisocclusionRejectionStencilIdEnable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MeshTransparentShadowAllow: 'PlatformScalableBool' in Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Flags: Blittable in Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: { Ios: false, Linux: false, Osx: false, Ps5: false, Nx: false, Default: false, Android: false, Xb1: false, Sprout: false, Ps4: false, Xbsx: false } in Dingo_1.0.32.5, { Ios: false, Default: false, Xbsx: false, Osx: false, Xb1: false, Ps5: false, Sprout: false, Nx: false, Ps4: false, Android: false, Linux: false } in FC26, Madden26, { Xb1: false, Ios: false, Ps5: false, Default: false, Xbsx: false, Linux: false, Sprout: false, Android: false, Nx: false, Ps4: false, Osx: false } in Glacier.<br/>
		/// </remarks>
		IPlatformScalableBool MeshTransparentShadowAllow
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ScreenSpaceGlobalIlluminationEnable: 'PlatformScalableBool' in Dingo_1.0.32.5, Glacier.<br/>
		/// Flags: Blittable in Dingo_1.0.32.5, Glacier.<br/>
		/// Default: { Ios: false, Linux: false, Osx: false, Ps5: true, Nx: false, Default: true, Android: false, Xb1: false, Sprout: false, Ps4: false, Xbsx: true } in Dingo_1.0.32.5, { Xb1: false, Ios: false, Ps5: true, Default: true, Xbsx: true, Linux: false, Sprout: false, Android: false, Nx: false, Ps4: false, Osx: false } in Glacier.<br/>
		/// </remarks>
		IPlatformScalableBool ScreenSpaceGlobalIlluminationEnable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DynamicSkyVisAllowed: 'PlatformScalableBool' in Dingo_1.0.32.5.<br/>
		/// Flags: Blittable in Dingo_1.0.32.5.<br/>
		/// Default: { Ios: false, Linux: false, Osx: false, Ps5: false, Nx: false, Default: false, Android: false, Xb1: false, Sprout: false, Ps4: false, Xbsx: false } in Dingo_1.0.32.5.<br/>
		/// </remarks>
		IPlatformScalableBool DynamicSkyVisAllowed
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HairHeroShadowEnable: 'PlatformScalableBool' in Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Flags: Blittable in Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: { Ios: false, Linux: false, Osx: false, Ps5: false, Nx: false, Default: false, Android: false, Xb1: false, Sprout: false, Ps4: false, Xbsx: false } in Dingo_1.0.32.5, { Ios: false, Default: false, Xbsx: false, Osx: false, Xb1: false, Ps5: false, Sprout: false, Nx: false, Ps4: false, Android: false, Linux: false } in FC26, Madden26, { Xb1: false, Ios: false, Ps5: false, Default: false, Xbsx: false, Linux: false, Sprout: false, Android: false, Nx: false, Ps4: false, Osx: false } in Glacier.<br/>
		/// </remarks>
		IPlatformScalableBool HairHeroShadowEnable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LocalPlanarReflectionEnable: 'PlatformScalableBool' in Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: Blittable in Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Default: { Ios: true, Linux: true, Osx: true, Ps5: true, Nx: true, Default: true, Android: true, Xb1: true, Sprout: true, Ps4: true, Xbsx: true } in Dingo_1.0.32.5, { Default: true, Ios: true, Ps5: true, Nx: true, Ps4: true, Xbsx: true, Linux: true, Xb1: true, Android: true, Osx: true } in FC25, Madden25, { Ios: true, Default: true, Xbsx: true, Osx: true, Xb1: true, Ps5: true, Sprout: true, Nx: true, Ps4: true, Android: true, Linux: true } in FC26, Madden26, { Xb1: true, Ios: true, Ps5: true, Default: true, Xbsx: true, Linux: true, Sprout: true, Android: true, Nx: true, Ps4: true, Osx: true } in Glacier.<br/>
		/// </remarks>
		IPlatformScalableBool LocalPlanarReflectionEnable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NebulaEnable: 'PlatformScalableBool' in Dingo_1.0.32.5.<br/>
		/// Flags: Blittable in Dingo_1.0.32.5.<br/>
		/// Default: { Ios: false, Linux: false, Osx: false, Ps5: false, Nx: false, Default: false, Android: false, Xb1: false, Sprout: false, Ps4: false, Xbsx: false } in Dingo_1.0.32.5.<br/>
		/// </remarks>
		IPlatformScalableBool NebulaEnable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TemporalAADisocclusionRejectionDepthEnable: 'PlatformScalableBool' in Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Flags: Blittable in Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: { Ios: true, Linux: true, Osx: true, Ps5: true, Nx: true, Default: true, Android: true, Xb1: true, Sprout: true, Ps4: true, Xbsx: true } in Dingo_1.0.32.5, { Ios: true, Default: true, Xbsx: true, Osx: true, Xb1: true, Ps5: true, Sprout: true, Nx: true, Ps4: true, Android: true, Linux: true } in FC26, Madden26, { Xb1: true, Ios: true, Ps5: true, Default: true, Xbsx: true, Linux: true, Sprout: true, Android: true, Nx: true, Ps4: true, Osx: true } in Glacier.<br/>
		/// </remarks>
		IPlatformScalableBool TemporalAADisocclusionRejectionDepthEnable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LRVProxyReprojectionEnable: 'PlatformScalableBool' in Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: Blittable in Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Default: { Ios: true, Linux: true, Osx: true, Ps5: true, Nx: true, Default: true, Android: true, Xb1: true, Sprout: true, Ps4: true, Xbsx: true } in Dingo_1.0.32.5, { Default: true, Ios: true, Ps5: true, Nx: true, Ps4: true, Xbsx: true, Linux: true, Xb1: true, Android: true, Osx: true } in FC25, Madden25, { Ios: true, Default: true, Xbsx: true, Osx: true, Xb1: true, Ps5: true, Sprout: true, Nx: true, Ps4: true, Android: true, Linux: true } in FC26, Madden26, { Xb1: true, Ios: true, Ps5: true, Default: true, Xbsx: true, Linux: true, Sprout: true, Android: true, Nx: true, Ps4: true, Osx: true } in Glacier.<br/>
		/// </remarks>
		IPlatformScalableBool LRVProxyReprojectionEnable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xdc154a93: 'PlatformScalableBool' in Dingo_1.0.32.5.<br/>
		/// Flags: Blittable in Dingo_1.0.32.5.<br/>
		/// Default: { Ios: false, Linux: false, Osx: false, Ps5: false, Nx: false, Default: true, Android: false, Xb1: false, Sprout: false, Ps4: false, Xbsx: false } in Dingo_1.0.32.5.<br/>
		/// </remarks>
		IPlatformScalableBool _field_0xdc154a93
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GaussianPyramidTwoPassEnable: 'PlatformScalableBool' in Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Flags: Blittable in Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: { Ios: true, Linux: true, Osx: true, Ps5: true, Nx: true, Default: true, Android: true, Xb1: true, Sprout: true, Ps4: true, Xbsx: true } in Dingo_1.0.32.5, { Ios: true, Default: true, Xbsx: true, Osx: true, Xb1: true, Ps5: true, Sprout: true, Nx: true, Ps4: true, Android: true, Linux: true } in FC26, Madden26, { Xb1: true, Ios: true, Ps5: true, Default: true, Xbsx: true, Linux: true, Sprout: true, Android: true, Nx: true, Ps4: true, Osx: true } in Glacier.<br/>
		/// </remarks>
		IPlatformScalableBool GaussianPyramidTwoPassEnable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OceanFoamEnable: 'PlatformScalableBool' in Dingo_1.0.32.5, Glacier.<br/>
		/// Flags: Blittable in Dingo_1.0.32.5, Glacier.<br/>
		/// Default: { Ios: false, Linux: false, Osx: false, Ps5: false, Nx: false, Default: false, Android: false, Xb1: false, Sprout: false, Ps4: false, Xbsx: false } in Dingo_1.0.32.5, { Xb1: false, Ios: false, Ps5: false, Default: false, Xbsx: false, Linux: false, Sprout: false, Android: false, Nx: false, Ps4: false, Osx: false } in Glacier.<br/>
		/// </remarks>
		IPlatformScalableBool OceanFoamEnable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ColorGradingLutFiltering_TetrahedralAllow: 'PlatformScalableBool' in Dingo_1.0.32.5, Glacier.<br/>
		/// Flags: Blittable in Dingo_1.0.32.5, Glacier.<br/>
		/// Default: { Ios: false, Linux: false, Osx: false, Ps5: true, Nx: false, Default: true, Android: false, Xb1: false, Sprout: false, Ps4: false, Xbsx: true } in Dingo_1.0.32.5, { Xb1: false, Ios: false, Ps5: true, Default: true, Xbsx: true, Linux: false, Sprout: false, Android: false, Nx: false, Ps4: false, Osx: false } in Glacier.<br/>
		/// </remarks>
		IPlatformScalableBool ColorGradingLutFiltering_TetrahedralAllow
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x3fabad02: 'Boolean' in Dingo_1.0.32.5.<br/>
		/// Flags: Blittable in Dingo_1.0.32.5.<br/>
		/// Default: false in Dingo_1.0.32.5.<br/>
		/// </remarks>
		bool _field_0x3fabad02
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x9847904b: 'Boolean' in Dingo_1.0.32.5.<br/>
		/// Flags: Blittable in Dingo_1.0.32.5.<br/>
		/// Default: false in Dingo_1.0.32.5.<br/>
		/// </remarks>
		bool _field_0x9847904b
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xdfe7613c: 'Boolean' in Dingo_1.0.32.5.<br/>
		/// Flags: Blittable in Dingo_1.0.32.5.<br/>
		/// Default: false in Dingo_1.0.32.5.<br/>
		/// </remarks>
		bool _field_0xdfe7613c
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x84dfdbc6: 'Boolean' in Dingo_1.0.32.5.<br/>
		/// Flags: Blittable in Dingo_1.0.32.5.<br/>
		/// Default: true in Dingo_1.0.32.5.<br/>
		/// </remarks>
		bool _field_0x84dfdbc6
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LRVAdvancedIBLFadingEnable: 'PlatformScalableBool' in FC25, Madden25.<br/>
		/// Flags: Blittable in FC25, Madden25.<br/>
		/// Default: { Default: true, Ios: true, Ps5: true, Nx: true, Ps4: true, Xbsx: true, Linux: true, Xb1: true, Android: true, Osx: true } in FC25, Madden25.<br/>
		/// </remarks>
		IPlatformScalableBool LRVAdvancedIBLFadingEnable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TiledLightingReferenceModeEnable: 'PlatformScalableBool' in FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: Blittable in FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Default: { Default: true, Ios: false, Ps5: false, Nx: false, Ps4: false, Xbsx: false, Linux: false, Xb1: false, Android: false, Osx: false } in FC25, Madden25, { Ios: false, Default: true, Xbsx: false, Osx: false, Xb1: false, Ps5: false, Sprout: true, Nx: false, Ps4: false, Android: false, Linux: false } in FC26, { Xb1: false, Ios: false, Ps5: false, Default: true, Xbsx: false, Linux: false, Sprout: false, Android: false, Nx: false, Ps4: false, Osx: false } in Glacier, { Ios: false, Default: true, Xbsx: false, Osx: false, Xb1: false, Ps5: false, Sprout: false, Nx: false, Ps4: false, Android: false, Linux: false } in Madden26.<br/>
		/// </remarks>
		IPlatformScalableBool TiledLightingReferenceModeEnable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GBufferLayoutLegacyModeEnable: 'Boolean' in FC25, Madden25.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Madden25.<br/>
		/// Default: false in FC25, Madden25.<br/>
		/// </remarks>
		bool GBufferLayoutLegacyModeEnable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ForwardLocalTilingEnable: 'PlatformScalableBool' in FC26.<br/>
		/// Flags: Blittable in FC26.<br/>
		/// Default: { Ios: true, Default: true, Xbsx: true, Osx: true, Xb1: true, Ps5: true, Sprout: true, Nx: false, Ps4: true, Android: true, Linux: true } in FC26.<br/>
		/// </remarks>
		IPlatformScalableBool ForwardLocalTilingEnable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OceanSingleColorModelEnable: 'PlatformScalableBool' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: { Xb1: true, Ios: true, Ps5: true, Default: true, Xbsx: true, Linux: true, Sprout: true, Android: true, Nx: true, Ps4: true, Osx: true } in Glacier.<br/>
		/// </remarks>
		IPlatformScalableBool OceanSingleColorModelEnable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x86fcf708: 'Boolean' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: false in Glacier.<br/>
		/// </remarks>
		bool _field_0x86fcf708
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

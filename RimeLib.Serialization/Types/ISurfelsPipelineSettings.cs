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
	/// SurfelsPipelineSettings, declared in Beyond, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega.<br/>
	/// </remarks>
	public interface ISurfelsPipelineSettings :
		IRenderExportedSettings
	{
		/// <summary>
		/// The type of SurfelsPipelineSettings.Enable, which differs between games.
		/// </summary>
		/// <remarks>
		/// IPlatformScalableBool: 'PlatformScalableBool' from Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// bool: 'Boolean' from Kingston, Talladega.<br/>
		/// </remarks>
		public union EnableUnion(IPlatformScalableBool, bool);

		/// <remarks>
		/// EnableProbeLitShaders: 'Boolean' in Beyond, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, FC25, Madden25, Morrison, Blittable in Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: false in Beyond, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// </remarks>
		bool EnableProbeLitShaders
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnableSurfaceShaders: 'Boolean' in Beyond, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, FC25, Madden25, Morrison, Blittable in Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: false in Beyond, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// </remarks>
		bool EnableSurfaceShaders
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnableRadiosityMaterials: 'Boolean' in Beyond, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, FC25, Madden25, Morrison, Blittable in Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: false in Beyond, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// </remarks>
		bool EnableRadiosityMaterials
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x6404d53d: 'FallbackGi' in Dingo_1.0.32.5.<br/>
		/// Flags: Blittable in Dingo_1.0.32.5.<br/>
		/// Default: 2 in Dingo_1.0.32.5.<br/>
		/// </remarks>
		FallbackGi _field_0x6404d53d
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnablePerVertexClipMapProbesInForwardOpaque: 'PlatformScalableBool' in Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Flags: Blittable in Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: { Ios: false, Linux: false, Osx: false, Ps5: false, Nx: false, Default: false, Android: false, Xb1: false, Sprout: false, Ps4: false, Xbsx: false } in Dingo_1.0.32.5, { Ios: false, Default: false, Xbsx: false, Osx: false, Xb1: false, Ps5: false, Sprout: false, Nx: false, Ps4: false, Android: false, Linux: false } in FC26, Madden26, { Xb1: false, Ios: false, Ps5: false, Default: false, Xbsx: false, Linux: false, Sprout: false, Android: false, Nx: false, Ps4: false, Osx: false } in Glacier.<br/>
		/// </remarks>
		IPlatformScalableBool EnablePerVertexClipMapProbesInForwardOpaque
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnablePerVertexClipMapProbesInGBufferLaydown: 'PlatformScalableBool' in Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Flags: Blittable in Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: { Ios: false, Linux: false, Osx: false, Ps5: false, Nx: false, Default: false, Android: false, Xb1: false, Sprout: false, Ps4: false, Xbsx: false } in Dingo_1.0.32.5, { Ios: false, Default: false, Xbsx: false, Osx: false, Xb1: false, Ps5: false, Sprout: false, Nx: false, Ps4: false, Android: false, Linux: false } in FC26, Madden26, { Xb1: false, Ios: false, Ps5: false, Default: false, Xbsx: false, Linux: false, Sprout: false, Android: false, Nx: false, Ps4: false, Osx: false } in Glacier.<br/>
		/// </remarks>
		IPlatformScalableBool EnablePerVertexClipMapProbesInGBufferLaydown
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnablePerVertexClipMapProbesInForwardOpaqueSimple: 'PlatformScalableBool' in Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Flags: Blittable in Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: { Ios: false, Linux: false, Osx: false, Ps5: false, Nx: false, Default: false, Android: false, Xb1: false, Sprout: false, Ps4: false, Xbsx: false } in Dingo_1.0.32.5, { Ios: false, Default: false, Xbsx: false, Osx: false, Xb1: false, Ps5: false, Sprout: false, Nx: false, Ps4: false, Android: false, Linux: false } in FC26, Madden26, { Xb1: false, Ios: false, Ps5: false, Default: false, Xbsx: false, Linux: false, Sprout: false, Android: false, Nx: false, Ps4: false, Osx: false } in Glacier.<br/>
		/// </remarks>
		IPlatformScalableBool EnablePerVertexClipMapProbesInForwardOpaqueSimple
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Enable: 'PlatformScalableBool' in Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26, 'Boolean' in Kingston, Talladega.<br/>
		/// Flags: Blittable in Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26, Blittable | LayoutImmutable in Kingston, Talladega.<br/>
		/// Default: { Ios: false, Linux: false, Osx: false, Ps5: false, Nx: false, Default: false, Android: false, Xb1: false, Sprout: false, Ps4: false, Xbsx: false } in Dingo_1.0.32.5, { Default: false, Ios: false, Ps5: false, Nx: false, Ps4: false, Xbsx: false, Linux: false, Xb1: false, Android: false, Osx: false } in FC25, Madden25, { Ios: false, Default: false, Xbsx: false, Osx: false, Xb1: false, Ps5: false, Sprout: false, Nx: false, Ps4: false, Android: false, Linux: false } in FC26, Madden26, { Xb1: false, Ios: false, Ps5: false, Default: false, Xbsx: false, Linux: false, Sprout: false, Android: false, Nx: false, Ps4: false, Osx: false } in Glacier, false in Kingston, Talladega.<br/>
		/// </remarks>
		EnableUnion Enable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnablePerVertexClipMapProbesInTransparentSimple: 'PlatformScalableBool' in Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Flags: Blittable in Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: { Ios: false, Linux: false, Osx: false, Ps5: false, Nx: false, Default: false, Android: false, Xb1: false, Sprout: false, Ps4: false, Xbsx: false } in Dingo_1.0.32.5, { Ios: false, Default: false, Xbsx: false, Osx: false, Xb1: false, Ps5: false, Sprout: false, Nx: false, Ps4: false, Android: false, Linux: false } in FC26, Madden26, { Xb1: false, Ios: false, Ps5: false, Default: false, Xbsx: false, Linux: false, Sprout: false, Android: false, Nx: false, Ps4: false, Osx: false } in Glacier.<br/>
		/// </remarks>
		IPlatformScalableBool EnablePerVertexClipMapProbesInTransparentSimple
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnablePerVertexClipMapProbesInTransparent: 'PlatformScalableBool' in Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Flags: Blittable in Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: { Ios: false, Linux: false, Osx: false, Ps5: false, Nx: false, Default: false, Android: false, Xb1: false, Sprout: false, Ps4: false, Xbsx: false } in Dingo_1.0.32.5, { Ios: false, Default: false, Xbsx: false, Osx: false, Xb1: false, Ps5: false, Sprout: false, Nx: false, Ps4: false, Android: false, Linux: false } in FC26, Madden26, { Xb1: false, Ios: false, Ps5: false, Default: false, Xbsx: false, Linux: false, Sprout: false, Android: false, Nx: false, Ps4: false, Osx: false } in Glacier.<br/>
		/// </remarks>
		IPlatformScalableBool EnablePerVertexClipMapProbesInTransparent
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnableWarningsAsErrors: 'Boolean' in Dingo_1.0.32.5, FC26, Glacier.<br/>
		/// Flags: Blittable in Dingo_1.0.32.5, FC26, Glacier.<br/>
		/// Default: false in Dingo_1.0.32.5, FC26, Glacier.<br/>
		/// </remarks>
		bool EnableWarningsAsErrors
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnablePerVertexClipMapProbesInHairCustomForward: 'PlatformScalableBool' in FC26, Glacier, Madden26.<br/>
		/// Flags: Blittable in FC26, Glacier, Madden26.<br/>
		/// Default: { Ios: false, Default: false, Xbsx: false, Osx: false, Xb1: false, Ps5: false, Sprout: false, Nx: false, Ps4: false, Android: false, Linux: false } in FC26, Madden26, { Xb1: false, Ios: false, Ps5: false, Default: false, Xbsx: false, Linux: false, Sprout: false, Android: false, Nx: false, Ps4: false, Osx: false } in Glacier.<br/>
		/// </remarks>
		IPlatformScalableBool EnablePerVertexClipMapProbesInHairCustomForward
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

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
	/// AppearanceRecipeCompositeTexture, declared in FC25, FC26, Glacier, Madden25, Madden26.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in FC25, FC26, Glacier, Madden25, Madden26.<br/>
	/// </remarks>
	public interface IAppearanceRecipeCompositeTexture
	{
		/// <remarks>
		/// CryoLayers: 'UInt32[]' in FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: none in FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// </remarks>
		IList<uint> CryoLayers
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Height: 'PlatformScalableInt' in FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: Blittable in FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Default: { Default: 2048, Ios: -1, Ps5: -1, Nx: -1, Ps4: -1, Xbsx: -1, Linux: -1, Xb1: -1, Android: -1, Osx: -1 } in FC25, Madden25, { Ios: -1, Default: 2048, Xbsx: -1, Osx: -1, Xb1: -1, Ps5: -1, Sprout: -1, Nx: -1, Ps4: -1, Android: -1, Linux: -1 } in FC26, Madden26, { Xb1: -1, Ios: -1, Ps5: -1, Default: 2048, Xbsx: -1, Linux: -1, Sprout: -1, Android: -1, Nx: -1, Ps4: -1, Osx: -1 } in Glacier.<br/>
		/// </remarks>
		IPlatformScalableInt Height
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Width: 'PlatformScalableInt' in FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: Blittable in FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Default: { Default: 2048, Ios: -1, Ps5: -1, Nx: -1, Ps4: -1, Xbsx: -1, Linux: -1, Xb1: -1, Android: -1, Osx: -1 } in FC25, Madden25, { Ios: -1, Default: 2048, Xbsx: -1, Osx: -1, Xb1: -1, Ps5: -1, Sprout: -1, Nx: -1, Ps4: -1, Android: -1, Linux: -1 } in FC26, Madden26, { Xb1: -1, Ios: -1, Ps5: -1, Default: 2048, Xbsx: -1, Linux: -1, Sprout: -1, Android: -1, Nx: -1, Ps4: -1, Osx: -1 } in Glacier.<br/>
		/// </remarks>
		IPlatformScalableInt Width
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MipMapCount: 'PlatformScalableInt' in FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: Blittable in FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Default: { Default: 1, Ios: -1, Ps5: -1, Nx: -1, Ps4: -1, Xbsx: -1, Linux: -1, Xb1: -1, Android: -1, Osx: -1 } in FC25, Madden25, { Ios: -1, Default: 1, Xbsx: -1, Osx: -1, Xb1: -1, Ps5: -1, Sprout: -1, Nx: -1, Ps4: -1, Android: -1, Linux: -1 } in FC26, Madden26, { Xb1: -1, Ios: -1, Ps5: -1, Default: 1, Xbsx: -1, Linux: -1, Sprout: -1, Android: -1, Nx: -1, Ps4: -1, Osx: -1 } in Glacier.<br/>
		/// </remarks>
		IPlatformScalableInt MipMapCount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ShaderParameterKey: 'ParamDbKeySerialized' in FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: Blittable in FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Default: { Data: "00000000-0000-0000-0000-000000000000" } in FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// </remarks>
		IParamDbKeySerialized ShaderParameterKey
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CompressionQuality: 'UInt32' in FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Madden25, Blittable in FC26, Glacier, Madden26.<br/>
		/// Default: 30 in FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// </remarks>
		uint CompressionQuality
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CryoResourceMapIndex: 'UInt32' in FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Madden25, Blittable in FC26, Glacier, Madden26.<br/>
		/// Default: 0 in FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// </remarks>
		uint CryoResourceMapIndex
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CompositorType: 'AppearanceRecipeCompositorType' in FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Madden25, Blittable in FC26, Glacier, Madden26.<br/>
		/// Default: 0 in FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// </remarks>
		AppearanceRecipeCompositorType CompositorType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CompressedFormat: 'RenderFormat' in FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Madden25, Blittable in FC26, Glacier, Madden26.<br/>
		/// Default: 0 in FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// </remarks>
		RenderFormat CompressedFormat
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UncompressedFormat: 'RenderFormat' in FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Madden25, Blittable in FC26, Glacier, Madden26.<br/>
		/// Default: 0 in FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// </remarks>
		RenderFormat UncompressedFormat
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TextureId: 'Int32' in FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Madden25, Blittable in FC26, Glacier, Madden26.<br/>
		/// Default: 0 in FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// </remarks>
		int TextureId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Compress: 'Boolean' in FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Madden25, Blittable in FC26, Glacier, Madden26.<br/>
		/// Default: false in FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// </remarks>
		bool Compress
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ColorEncoding: 'CryoColorEncoding' in Madden25.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25.<br/>
		/// Default: 0 in Madden25.<br/>
		/// </remarks>
		CryoColorEncoding ColorEncoding
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

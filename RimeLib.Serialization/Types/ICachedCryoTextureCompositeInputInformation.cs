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
	/// CachedCryoTextureCompositeInputInformation, declared in FC25, Madden25, Madden26.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in FC25, Madden25, Madden26.<br/>
	/// </remarks>
	public interface ICachedCryoTextureCompositeInputInformation
	{
		/// <remarks>
		/// TextureResourceMapName: 'CString' in FC25, Madden25, Madden26.<br/>
		/// Flags: LayoutImmutable in FC25, Madden25, none in Madden26.<br/>
		/// Default: "" in FC25, Madden25, Madden26.<br/>
		/// </remarks>
		string TextureResourceMapName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RecipeData: 'CryoCompositeRecipeData' in FC25, Madden25, Madden26.<br/>
		/// Flags: none in FC25, Madden25, Madden26.<br/>
		/// </remarks>
		ICryoCompositeRecipeData? RecipeData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Width: 'PlatformScalableInt' in FC25, Madden25, Madden26.<br/>
		/// Flags: Blittable in FC25, Madden25, Madden26.<br/>
		/// Default: { Default: 0, Ios: 0, Ps5: 0, Nx: 0, Ps4: 0, Xbsx: 0, Linux: 0, Xb1: 0, Android: 0, Osx: 0 } in FC25, Madden25, { Ios: 0, Default: 0, Xbsx: 0, Osx: 0, Xb1: 0, Ps5: 0, Sprout: 0, Nx: 0, Ps4: 0, Android: 0, Linux: 0 } in Madden26.<br/>
		/// </remarks>
		IPlatformScalableInt Width
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MipMapCount: 'PlatformScalableInt' in FC25, Madden25, Madden26.<br/>
		/// Flags: Blittable in FC25, Madden25, Madden26.<br/>
		/// Default: { Default: 0, Ios: 0, Ps5: 0, Nx: 0, Ps4: 0, Xbsx: 0, Linux: 0, Xb1: 0, Android: 0, Osx: 0 } in FC25, Madden25, { Ios: 0, Default: 0, Xbsx: 0, Osx: 0, Xb1: 0, Ps5: 0, Sprout: 0, Nx: 0, Ps4: 0, Android: 0, Linux: 0 } in Madden26.<br/>
		/// </remarks>
		IPlatformScalableInt MipMapCount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Height: 'PlatformScalableInt' in FC25, Madden25, Madden26.<br/>
		/// Flags: Blittable in FC25, Madden25, Madden26.<br/>
		/// Default: { Default: 0, Ios: 0, Ps5: 0, Nx: 0, Ps4: 0, Xbsx: 0, Linux: 0, Xb1: 0, Android: 0, Osx: 0 } in FC25, Madden25, { Ios: 0, Default: 0, Xbsx: 0, Osx: 0, Xb1: 0, Ps5: 0, Sprout: 0, Nx: 0, Ps4: 0, Android: 0, Linux: 0 } in Madden26.<br/>
		/// </remarks>
		IPlatformScalableInt Height
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CompressedFormat: 'RenderFormat' in FC25, Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Madden25, Blittable in Madden26.<br/>
		/// Default: 0 in FC25, Madden25, Madden26.<br/>
		/// </remarks>
		RenderFormat CompressedFormat
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UncompressedFormat: 'RenderFormat' in FC25, Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Madden25, Blittable in Madden26.<br/>
		/// Default: 0 in FC25, Madden25, Madden26.<br/>
		/// </remarks>
		RenderFormat UncompressedFormat
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CompressionQuality: 'UInt32' in FC25, Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Madden25, Blittable in Madden26.<br/>
		/// Default: 30 in FC25, Madden25, Madden26.<br/>
		/// </remarks>
		uint CompressionQuality
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ColorEncoding: 'CryoColorEncoding' in FC25, Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Madden25, Blittable in Madden26.<br/>
		/// Default: 0 in FC25, Madden25, Madden26.<br/>
		/// </remarks>
		CryoColorEncoding ColorEncoding
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Compress: 'Boolean' in FC25, Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Madden25, Blittable in Madden26.<br/>
		/// Default: false in FC25, Madden25, Madden26.<br/>
		/// </remarks>
		bool Compress
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

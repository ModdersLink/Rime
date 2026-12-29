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
	/// NonAtlasedTextureResourceEntry, declared in DAI.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in DAI.<br/>
	/// </remarks>
	public interface INonAtlasedTextureResourceEntry
	{
		/// <remarks>
		/// Hash: 'UInt32' in DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI.<br/>
		/// Default: 0 in DAI.<br/>
		/// </remarks>
		uint Hash
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AltHashes: 'UInt32[]' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// </remarks>
		IList<uint> AltHashes
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Asset: 'TextureAsset' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// </remarks>
		ITextureAsset? Asset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

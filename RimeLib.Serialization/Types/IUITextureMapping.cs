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
	/// UITextureMapping, declared in DAI, Havana, Jupiter, PVZGW1, PVZGW3, Warsaw.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in DAI, Havana, Jupiter, PVZGW1, PVZGW3, Warsaw.<br/>
	/// </remarks>
	public interface IUITextureMapping
	{
		/// <summary>
		/// The type of UITextureMapping.Texture, which differs between games.
		/// </summary>
		/// <remarks>
		/// ITextureAsset?: 'TextureAsset' from DAI, Havana, Jupiter, PVZGW1, Warsaw.<br/>
		/// ITextureBaseAsset?: 'TextureBaseAsset' from PVZGW3.<br/>
		/// </remarks>
		public union TextureUnion(ITextureAsset?, ITextureBaseAsset?);

		/// <remarks>
		/// Id: 'CString' in DAI, Havana, Jupiter, PVZGW1, PVZGW3, Warsaw.<br/>
		/// Flags: LayoutImmutable in DAI, Havana, Jupiter, PVZGW1, PVZGW3, Warsaw.<br/>
		/// Default: "" in DAI, Havana, Jupiter, PVZGW1, PVZGW3, Warsaw.<br/>
		/// </remarks>
		string Id
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Texture: 'TextureAsset' in DAI, Havana, Jupiter, PVZGW1, Warsaw, 'TextureBaseAsset' in PVZGW3.<br/>
		/// Flags: none in DAI, Havana, Jupiter, PVZGW1, PVZGW3, Warsaw.<br/>
		/// </remarks>
		TextureUnion Texture
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Gen3AlternateTexture: 'TextureAsset' in Jupiter.<br/>
		/// Flags: none in Jupiter.<br/>
		/// </remarks>
		ITextureAsset? Gen3AlternateTexture
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

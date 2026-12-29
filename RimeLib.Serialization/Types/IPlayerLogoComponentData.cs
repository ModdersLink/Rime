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
	/// PlayerLogoComponentData, declared in Casablanca, Havana, Kingston, Tunguska, Warsaw.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Havana, Kingston, Tunguska, Warsaw.<br/>
	/// </remarks>
	public interface IPlayerLogoComponentData :
		IShaderParameterComponentData
	{
		/// <summary>
		/// The type of PlayerLogoComponentData.DefaultTexture, which differs between games.
		/// </summary>
		/// <remarks>
		/// ITextureAsset?: 'TextureAsset' from Casablanca, Havana, Tunguska, Warsaw.<br/>
		/// ITextureBaseAsset?: 'TextureBaseAsset' from Kingston.<br/>
		/// </remarks>
		public union DefaultTextureUnion(ITextureAsset?, ITextureBaseAsset?);

		/// <remarks>
		/// DefaultLogoType: 'PlayerDefaultLogoType' in Casablanca, Havana, Kingston, Tunguska, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Havana, Kingston, Tunguska, Warsaw.<br/>
		/// Default: 0 in Casablanca, Havana, Kingston, Tunguska, Warsaw.<br/>
		/// </remarks>
		PlayerDefaultLogoType DefaultLogoType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DefaultTexture: 'TextureAsset' in Casablanca, Havana, Tunguska, Warsaw, 'TextureBaseAsset' in Kingston.<br/>
		/// Flags: none in Casablanca, Havana, Kingston, Tunguska, Warsaw.<br/>
		/// </remarks>
		DefaultTextureUnion DefaultTexture
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

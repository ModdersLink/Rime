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
	/// UIMinimapIconTextureAtlasAsset, declared in Casablanca, DAI, Havana, Kingston, PVZGW1, PVZGW2, Tunguska, Venice, Warsaw.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, DAI, Havana, Kingston, PVZGW1, PVZGW2, Tunguska, Venice, Warsaw.<br/>
	/// </remarks>
	public interface IUIMinimapIconTextureAtlasAsset :
		IAsset
	{
		/// <remarks>
		/// Icons: 'UIMinimapIconTexture[]' in Casablanca, DAI, Havana, Kingston, PVZGW1, PVZGW2, Tunguska, Venice, Warsaw.<br/>
		/// Flags: none in Casablanca, DAI, Havana, Kingston, PVZGW1, PVZGW2, Tunguska, Venice, Warsaw.<br/>
		/// </remarks>
		IList<IUIMinimapIconTexture> Icons
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TextureAtlas: 'TextureAsset' in Casablanca, DAI, Havana, Kingston, PVZGW1, PVZGW2, Tunguska, Venice, Warsaw.<br/>
		/// Flags: none in Casablanca, DAI, Havana, Kingston, PVZGW1, PVZGW2, Tunguska, Venice, Warsaw.<br/>
		/// </remarks>
		ITextureAsset? TextureAtlas
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// JsonData: 'CString' in Casablanca, Havana, Kingston, PVZGW1, PVZGW2, Tunguska, Warsaw.<br/>
		/// Flags: LayoutImmutable in Casablanca, Havana, Kingston, PVZGW1, PVZGW2, Tunguska, Warsaw.<br/>
		/// Default: "" in Casablanca, Havana, Kingston, PVZGW1, PVZGW2, Tunguska, Warsaw.<br/>
		/// </remarks>
		string JsonData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OnDemandEnable: 'Boolean' in Casablanca, Havana, Kingston, PVZGW1, PVZGW2, Tunguska, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Havana, Kingston, PVZGW1, PVZGW2, Tunguska, Warsaw.<br/>
		/// Default: false in Casablanca, Havana, Kingston, PVZGW1, PVZGW2, Tunguska, Warsaw.<br/>
		/// </remarks>
		bool OnDemandEnable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

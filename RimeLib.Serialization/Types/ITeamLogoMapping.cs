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
	/// TeamLogoMapping, declared in Casablanca, Havana, Kingston, PVZGW1, Tunguska, Warsaw.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Havana, Kingston, PVZGW1, Tunguska, Warsaw.<br/>
	/// </remarks>
	public interface ITeamLogoMapping :
		IDataContainer
	{
		/// <summary>
		/// The type of TeamLogoMapping.Faction, which differs between games.
		/// </summary>
		/// <remarks>
		/// int: 'Int32' from Casablanca, Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// FactionId: 'FactionId' from Kingston.<br/>
		/// </remarks>
		public union FactionUnion(int, FactionId);

		/// <summary>
		/// The type of TeamLogoMapping.LogoTexture, which differs between games.
		/// </summary>
		/// <remarks>
		/// ITextureAsset?: 'TextureAsset' from Casablanca, Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// ITextureBaseAsset?: 'TextureBaseAsset' from Kingston.<br/>
		/// </remarks>
		public union LogoTextureUnion(ITextureAsset?, ITextureBaseAsset?);

		/// <remarks>
		/// Faction: 'Int32' in Casablanca, Havana, PVZGW1, Tunguska, Warsaw, 'FactionId' in Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Havana, Kingston, PVZGW1, Tunguska, Warsaw.<br/>
		/// Default: 0 in Casablanca, Havana, Kingston, PVZGW1, Tunguska, Warsaw.<br/>
		/// </remarks>
		FactionUnion Faction
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LogoTexture: 'TextureAsset' in Casablanca, Havana, PVZGW1, Tunguska, Warsaw, 'TextureBaseAsset' in Kingston.<br/>
		/// Flags: none in Casablanca, Havana, Kingston, PVZGW1, Tunguska, Warsaw.<br/>
		/// </remarks>
		LogoTextureUnion LogoTexture
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

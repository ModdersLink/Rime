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
	/// AchievementDataAsset, declared in Casablanca, Glacier, Kingston, Tunguska, Walrus, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Glacier, Kingston, Tunguska, Walrus, Whiteshark.<br/>
	/// </remarks>
	public interface IAchievementDataAsset :
		IAsset
	{
		/// <summary>
		/// The type of AchievementDataAsset.PlatinumIcon, which differs between games.
		/// </summary>
		/// <remarks>
		/// ITextureAsset?: 'TextureAsset' from Casablanca.<br/>
		/// ITextureBaseAsset?: 'TextureBaseAsset' from Kingston.<br/>
		/// </remarks>
		public union PlatinumIconUnion(ITextureAsset?, ITextureBaseAsset?);

		/// <remarks>
		/// TitleStringId: 'LocalizedStringBase' in Casablanca, Kingston.<br/>
		/// Flags: none in Casablanca, Kingston.<br/>
		/// </remarks>
		ILocalizedStringBase? TitleStringId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PlatinumTitleStringId: 'LocalizedStringBase' in Casablanca, Kingston.<br/>
		/// Flags: none in Casablanca, Kingston.<br/>
		/// </remarks>
		ILocalizedStringBase? PlatinumTitleStringId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PlatinumDescriptionStringId: 'LocalizedStringBase' in Casablanca, Kingston.<br/>
		/// Flags: none in Casablanca, Kingston.<br/>
		/// </remarks>
		ILocalizedStringBase? PlatinumDescriptionStringId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PlatinumIcon: 'TextureAsset' in Casablanca, 'TextureBaseAsset' in Kingston.<br/>
		/// Flags: none in Casablanca, Kingston.<br/>
		/// </remarks>
		PlatinumIconUnion PlatinumIcon
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Achievements: 'AchievementData[]' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IList<IAchievementData?> Achievements
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

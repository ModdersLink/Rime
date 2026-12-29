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
	/// BFUILeaderboardManagerConfigAsset, declared in Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier.<br/>
	/// </remarks>
	public interface IBFUILeaderboardManagerConfigAsset :
		IDataContainerPolicyAsset
	{
		/// <remarks>
		/// LeaderboardSettings: 'BFUILeaderboardSettings' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// Default: { LeaderboardNameSid: null, StatNameSidS: null, StatCount: 3, maxRowCount: 250, PageSize: 15 } in Glacier.<br/>
		/// </remarks>
		IBFUILeaderboardSettings LeaderboardSettings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Tabs: 'BFUILeaderboardTab[]' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IList<IBFUILeaderboardTab> Tabs
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SocialFilterDropdown: 'BFUILeaderboardSocialFilterOption[]' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IList<IBFUILeaderboardSocialFilterOption> SocialFilterDropdown
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SocialFilterTitleSid: 'LocalizedStringId' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		ILocalizedStringId? SocialFilterTitleSid
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SeasonFilterTitleSid: 'LocalizedStringId' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		ILocalizedStringId? SeasonFilterTitleSid
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Collections: 'BFUILeaderboardCollectionMapping[]' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IList<IBFUILeaderboardCollectionMapping> Collections
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

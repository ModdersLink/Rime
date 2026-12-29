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
	/// MPChallenge, declared in DAI.
	/// </summary>
	/// <remarks>
	/// Flags: Class in DAI.<br/>
	/// </remarks>
	public interface IMPChallenge :
		IMPBaseType
	{
		/// <remarks>
		/// DisplayableName: 'LocalizedStringReference' in DAI.<br/>
		/// Flags: Blittable in DAI.<br/>
		/// Default: { StringId: 0 } in DAI.<br/>
		/// </remarks>
		ILocalizedStringReference DisplayableName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ChallengeGroup: 'MPChallengeGroup' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// </remarks>
		IMPChallengeGroup? ChallengeGroup
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PrerequisiteChallenge: 'MPChallenge' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// </remarks>
		IMPChallenge? PrerequisiteChallenge
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AchievementServiceName: 'CString' in DAI.<br/>
		/// Flags: LayoutImmutable in DAI.<br/>
		/// Default: "" in DAI.<br/>
		/// </remarks>
		string AchievementServiceName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SortOrder: 'Int32' in DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI.<br/>
		/// Default: 0 in DAI.<br/>
		/// </remarks>
		int SortOrder
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HowToAchieveDescription: 'LocalizedStringReference' in DAI.<br/>
		/// Flags: Blittable in DAI.<br/>
		/// Default: { StringId: 0 } in DAI.<br/>
		/// </remarks>
		ILocalizedStringReference HowToAchieveDescription
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Icon: 'UITextureAtlasTextureReference' in DAI.<br/>
		/// Flags: Blittable in DAI.<br/>
		/// Default: { AtlasTextureHash: 0, AtlasGuid: "00000000-0000-0000-0000-000000000000" } in DAI.<br/>
		/// </remarks>
		IUITextureAtlasTextureReference Icon
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ChallengeButtonImage: 'UITextureAtlasTextureReference' in DAI.<br/>
		/// Flags: Blittable in DAI.<br/>
		/// Default: { AtlasTextureHash: 0, AtlasGuid: "00000000-0000-0000-0000-000000000000" } in DAI.<br/>
		/// </remarks>
		IUITextureAtlasTextureReference ChallengeButtonImage
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Award: 'MPAward' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// </remarks>
		IMPAward? Award
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TierDefinitions: 'MPChallengeTier[]' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// </remarks>
		IList<IMPChallengeTier?> TierDefinitions
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StartDate: 'CString' in DAI.<br/>
		/// Flags: LayoutImmutable in DAI.<br/>
		/// Default: "" in DAI.<br/>
		/// </remarks>
		string StartDate
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EndDate: 'CString' in DAI.<br/>
		/// Flags: LayoutImmutable in DAI.<br/>
		/// Default: "" in DAI.<br/>
		/// </remarks>
		string EndDate
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PublishDate: 'CString' in DAI.<br/>
		/// Flags: LayoutImmutable in DAI.<br/>
		/// Default: "" in DAI.<br/>
		/// </remarks>
		string PublishDate
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsTrackableOnClient: 'Boolean' in DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI.<br/>
		/// Default: true in DAI.<br/>
		/// </remarks>
		bool IsTrackableOnClient
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsCommunityChallenge: 'Boolean' in DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI.<br/>
		/// Default: false in DAI.<br/>
		/// </remarks>
		bool IsCommunityChallenge
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsTimeRun: 'Boolean' in DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI.<br/>
		/// Default: false in DAI.<br/>
		/// </remarks>
		bool IsTimeRun
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

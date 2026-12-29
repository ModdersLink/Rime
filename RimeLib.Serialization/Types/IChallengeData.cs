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
	/// ChallengeData, declared in Contact, Incom, PVZGW3.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact, Incom, PVZGW3.<br/>
	/// Default of AwardData.ActiveOnCreation: false in PVZGW3.<br/>
	/// Default of AwardData.StoreLastActivatedTime: true in PVZGW3.<br/>
	/// </remarks>
	public interface IChallengeData :
		IEntityData,
		IDataContainerPolicyAsset,
		IStatRewardData
	{
		/// <remarks>
		/// ChallengePointsStr: 'LocalizedStringReference' in Contact.<br/>
		/// Flags: Blittable in Contact.<br/>
		/// Default: { StringId: 0 } in Contact.<br/>
		/// </remarks>
		ILocalizedStringReference ChallengePointsStr
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CurrentProgressStr: 'LocalizedStringReference' in Contact.<br/>
		/// Flags: Blittable in Contact.<br/>
		/// Default: { StringId: 0 } in Contact.<br/>
		/// </remarks>
		ILocalizedStringReference CurrentProgressStr
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UnlockStr: 'LocalizedStringReference' in Contact.<br/>
		/// Flags: Blittable in Contact.<br/>
		/// Default: { StringId: 0 } in Contact.<br/>
		/// </remarks>
		ILocalizedStringReference UnlockStr
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// JumpToChallengeID: 'CString' in Contact.<br/>
		/// Flags: LayoutImmutable in Contact.<br/>
		/// Default: "" in Contact.<br/>
		/// </remarks>
		string JumpToChallengeID
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WarningTime: 'WarningTime' in Contact.<br/>
		/// Flags: Blittable in Contact.<br/>
		/// Default: { Days: 0, Hours: 0, Minutes: 0, Seconds: 0 } in Contact.<br/>
		/// </remarks>
		IWarningTime WarningTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ComingSoonRef: 'UITextureRef' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// Default: { TextureId: "" } in Contact.<br/>
		/// </remarks>
		IUITextureRef ComingSoonRef
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WarningRef: 'UITextureRef' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// Default: { TextureId: "" } in Contact.<br/>
		/// </remarks>
		IUITextureRef WarningRef
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CreditsIcon: 'UITextureRef' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// Default: { TextureId: "" } in Contact.<br/>
		/// </remarks>
		IUITextureRef CreditsIcon
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MissionCurrencyIcon: 'UITextureRef' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// Default: { TextureId: "" } in Contact.<br/>
		/// </remarks>
		IUITextureRef MissionCurrencyIcon
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MTXCurrencyIcon: 'UITextureRef' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// Default: { TextureId: "" } in Contact.<br/>
		/// </remarks>
		IUITextureRef MTXCurrencyIcon
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DotIcon: 'UITextureRef' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// Default: { TextureId: "" } in Contact.<br/>
		/// </remarks>
		IUITextureRef DotIcon
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SelectedChallenge: 'ChallengeUIData' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IChallengeUIData? SelectedChallenge
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ChallengeDefinitions: 'ChallengeDefinition[]' in Incom.<br/>
		/// Flags: none in Incom.<br/>
		/// </remarks>
		IList<IChallengeDefinition?> ChallengeDefinitions
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ChallengeCategory: 'Lsp_ChallengeCategory' in PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW3.<br/>
		/// Default: 0 in PVZGW3.<br/>
		/// </remarks>
		Lsp_ChallengeCategory ChallengeCategory
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ChallengeType: 'Lsp_ChallengeType' in PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW3.<br/>
		/// Default: 0 in PVZGW3.<br/>
		/// </remarks>
		Lsp_ChallengeType ChallengeType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Team: 'TeamId' in PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW3.<br/>
		/// Default: 0 in PVZGW3.<br/>
		/// </remarks>
		TeamId Team
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ChallengeTimeInvestment: 'ChallengeTimeInvestment' in PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW3.<br/>
		/// Default: 0 in PVZGW3.<br/>
		/// </remarks>
		ChallengeTimeInvestment ChallengeTimeInvestment
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CharacterClassId: 'UInt32' in PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW3.<br/>
		/// Default: 0 in PVZGW3.<br/>
		/// </remarks>
		uint CharacterClassId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GroupId: 'Int32' in PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW3.<br/>
		/// Default: 0 in PVZGW3.<br/>
		/// </remarks>
		int GroupId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

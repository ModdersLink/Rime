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
	/// MPMissionMatchModifierSettingData, declared in Contact.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Contact.<br/>
	/// </remarks>
	public interface IMPMissionMatchModifierSettingData
	{
		/// <remarks>
		/// SettingData: 'MPMissionSettingData' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// Default: { DisplayName: { StringId: 0 }, Description: { StringId: 0 }, PreviewTexture: null, IconTexture: null, BOSSetting: "", GameAttrValue: 0, IsRandomSetting: false } in Contact.<br/>
		/// </remarks>
		IMPMissionSettingData SettingData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BifFieldIndex: 'Int32' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: 0 in Contact.<br/>
		/// </remarks>
		int BifFieldIndex
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MatchModifierName: 'CString' in Contact.<br/>
		/// Flags: LayoutImmutable in Contact.<br/>
		/// Default: "" in Contact.<br/>
		/// </remarks>
		string MatchModifierName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RewardXP: 'MPMissionMatchModifierReward' in Contact.<br/>
		/// Flags: Blittable in Contact.<br/>
		/// Default: { FlatAmount: 0, AdditiveMultiplier: 0.0 } in Contact.<br/>
		/// </remarks>
		IMPMissionMatchModifierReward RewardXP
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RewardCredits: 'MPMissionMatchModifierReward' in Contact.<br/>
		/// Flags: Blittable in Contact.<br/>
		/// Default: { FlatAmount: 0, AdditiveMultiplier: 0.0 } in Contact.<br/>
		/// </remarks>
		IMPMissionMatchModifierReward RewardCredits
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RewardMTX: 'MPMissionMatchModifierReward' in Contact.<br/>
		/// Flags: Blittable in Contact.<br/>
		/// Default: { FlatAmount: 0, AdditiveMultiplier: 0.0 } in Contact.<br/>
		/// </remarks>
		IMPMissionMatchModifierReward RewardMTX
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RewardMissionFunds: 'MPMissionMatchModifierReward' in Contact.<br/>
		/// Flags: Blittable in Contact.<br/>
		/// Default: { FlatAmount: 0, AdditiveMultiplier: 0.0 } in Contact.<br/>
		/// </remarks>
		IMPMissionMatchModifierReward RewardMissionFunds
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Effects: 'LocalizedStringReference[]' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IList<ILocalizedStringReference> Effects
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

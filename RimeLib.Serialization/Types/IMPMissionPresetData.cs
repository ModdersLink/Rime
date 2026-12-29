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
	/// MPMissionPresetData, declared in Contact.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Contact.<br/>
	/// </remarks>
	public interface IMPMissionPresetData
	{
		/// <remarks>
		/// MissionDisplayName: 'LocalizedStringReference' in Contact.<br/>
		/// Flags: Blittable in Contact.<br/>
		/// Default: { StringId: 0 } in Contact.<br/>
		/// </remarks>
		ILocalizedStringReference MissionDisplayName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LevelData: 'MPMissionLevelData' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// Default: { SettingData: { DisplayName: { StringId: 0 }, Description: { StringId: 0 }, PreviewTexture: null, IconTexture: null, BOSSetting: "", GameAttrValue: 0, IsRandomSetting: false }, LevelPath: "" } in Contact.<br/>
		/// </remarks>
		IMPMissionLevelData LevelData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DifficultyData: 'MPMissionDifficultySettingData' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// Default: { SettingData: { DisplayName: { StringId: 0 }, Description: { StringId: 0 }, PreviewTexture: null, IconTexture: null, BOSSetting: "", GameAttrValue: 0, IsRandomSetting: false }, Difficulty: 0 } in Contact.<br/>
		/// </remarks>
		IMPMissionDifficultySettingData DifficultyData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnemyTypeData: 'MPMissionEnemyTypeSettingData' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// Default: { SettingData: { DisplayName: { StringId: 0 }, Description: { StringId: 0 }, PreviewTexture: null, IconTexture: null, BOSSetting: "", GameAttrValue: 0, IsRandomSetting: false }, EnemyType: 0 } in Contact.<br/>
		/// </remarks>
		IMPMissionEnemyTypeSettingData EnemyTypeData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ModiferDataList: 'MPMissionMatchModifierSettingData[]' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IList<IMPMissionMatchModifierSettingData> ModiferDataList
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

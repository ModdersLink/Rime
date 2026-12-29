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
	/// MPMatchSettingsData, declared in DAI.
	/// </summary>
	/// <remarks>
	/// Flags: Class in DAI.<br/>
	/// Default of SystemSettings.Name: "MPMatchSettings" in DAI.<br/>
	/// </remarks>
	public interface IMPMatchSettingsData :
		ISystemSettings
	{
		/// <remarks>
		/// MatchVisibilityModes: 'MPMatchSettingMode[]' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// </remarks>
		IList<IMPMatchSettingMode?> MatchVisibilityModes
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MatchDifficultyModes: 'MPDifficultyMatchSettingMode[]' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// </remarks>
		IList<IMPDifficultyMatchSettingMode?> MatchDifficultyModes
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RandomQuickmatchDifficultyIcon: 'UITextureAtlasTextureReference' in DAI.<br/>
		/// Flags: Blittable in DAI.<br/>
		/// Default: { AtlasTextureHash: 0, AtlasGuid: "00000000-0000-0000-0000-000000000000" } in DAI.<br/>
		/// </remarks>
		IUITextureAtlasTextureReference RandomQuickmatchDifficultyIcon
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

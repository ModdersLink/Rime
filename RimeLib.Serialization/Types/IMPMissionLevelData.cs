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
	/// MPMissionLevelData, declared in Contact.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Contact.<br/>
	/// </remarks>
	public interface IMPMissionLevelData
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
		/// LevelPath: 'CString' in Contact.<br/>
		/// Flags: LayoutImmutable in Contact.<br/>
		/// Default: "" in Contact.<br/>
		/// </remarks>
		string LevelPath
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

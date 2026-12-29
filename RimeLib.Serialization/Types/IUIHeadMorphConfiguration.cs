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
	/// UIHeadMorphConfiguration, declared in DAI.
	/// </summary>
	/// <remarks>
	/// Flags: Class in DAI.<br/>
	/// </remarks>
	public interface IUIHeadMorphConfiguration :
		IDataContainer
	{
		/// <remarks>
		/// RaceOverrideType: 'Int32' in DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI.<br/>
		/// Default: -1 in DAI.<br/>
		/// </remarks>
		int RaceOverrideType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GenderOverrideType: 'Int32' in DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI.<br/>
		/// Default: -1 in DAI.<br/>
		/// </remarks>
		int GenderOverrideType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PresetSettings: 'UIHeadMorphPreset' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// Default: { PresetTitle: { StringId: 0 }, DefaultShaderSettings: null } in DAI.<br/>
		/// </remarks>
		IUIHeadMorphPreset PresetSettings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RootSlider: 'UIHeadMorphSliderGroup' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// </remarks>
		IUIHeadMorphSliderGroup? RootSlider
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HeadPresets: 'UIHeadMorphPresetOption[]' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// </remarks>
		IList<IUIHeadMorphPresetOption?> HeadPresets
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FinishedEditingString: 'LocalizedStringReference' in DAI.<br/>
		/// Flags: Blittable in DAI.<br/>
		/// Default: { StringId: 0 } in DAI.<br/>
		/// </remarks>
		ILocalizedStringReference FinishedEditingString
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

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
	/// CraniumGlobalConfig, declared in FC25, FC26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in FC25, FC26.<br/>
	/// </remarks>
	public interface ICraniumGlobalConfig :
		IAsset
	{
		/// <remarks>
		/// PresetSlotConfig: 'CraniumPresetSlotConfig' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// Default: { ColorPresetSlotNames: null, PresetSlotNames: null, ShapePresetSlotNames: null, DecalPresetSlotNames: null } in FC25, { SecondaryFormsNames: null, PresetSlotNames: null, DecalPresetSlotNames: null, ColorPresetSlotNames: null } in FC26.<br/>
		/// </remarks>
		ICraniumPresetSlotConfig PresetSlotConfig
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DefaultColors: 'CraniumDefaultColors' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// Default: { DefaultFacialHairColors: null, DefaultHeadHairColors: null, DefaultBrowHairColors: null } in FC25, FC26.<br/>
		/// </remarks>
		ICraniumDefaultColors DefaultColors
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RandomizationFilterConfig: 'CraniumRandomizationFilterConfig' in FC25.<br/>
		/// Flags: none in FC25.<br/>
		/// Default: { Filters: null, RandomizationType: 1 } in FC25.<br/>
		/// </remarks>
		ICraniumRandomizationFilterConfig RandomizationFilterConfig
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RandomizationFacialLockConfig: 'CraniumRandomizationFacialLockConfig' in FC25.<br/>
		/// Flags: none in FC25.<br/>
		/// Default: { FacialLocks: null, RandomizationType: 0 } in FC25.<br/>
		/// </remarks>
		ICraniumRandomizationFacialLockConfig RandomizationFacialLockConfig
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CategoryFiltersConfig: 'CraniumCategoryFiltersConfig' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// Default: { Categories: null } in FC25, FC26.<br/>
		/// </remarks>
		ICraniumCategoryFiltersConfig CategoryFiltersConfig
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GameModeConfigs: 'CraniumGameModeConfig[]' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		IList<ICraniumGameModeConfig?> GameModeConfigs
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RandomizationTags: 'CString[]' in FC25.<br/>
		/// Flags: none in FC25.<br/>
		/// </remarks>
		IList<string> RandomizationTags
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DefaultPresetConfigs: 'CraniumDefaultPresetConfig[]' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		IList<ICraniumDefaultPresetConfig> DefaultPresetConfigs
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UISounds: 'CraniumUISounds' in FC26.<br/>
		/// Flags: none in FC26.<br/>
		/// Default: { InputGestureCompleteSound: null, ItemFocusSound: null, ConfirmSound: null, GridCellFocusSound: null, IndexUpdatedSound: null, SoundAsset: null, TransitionInSound: null, TransitionOutSound: null, SwitchTabsSound: null } in FC26.<br/>
		/// </remarks>
		ICraniumUISounds UISounds
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DynamicThumbnailsConfig: 'CraniumThumbnailConfig' in FC26.<br/>
		/// Flags: none in FC26.<br/>
		/// Default: { RootPath: "", Format: 0 } in FC26.<br/>
		/// </remarks>
		ICraniumThumbnailConfig DynamicThumbnailsConfig
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SurfacePackConfig: 'CraniumSurfacePackConfig' in FC26.<br/>
		/// Flags: none in FC26.<br/>
		/// Default: { SurfacePackNames: null, DisplacementShapes: null } in FC26.<br/>
		/// </remarks>
		ICraniumSurfacePackConfig SurfacePackConfig
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SecondaryFormConfig: 'CraniumSecondaryFormConfig[]' in FC26.<br/>
		/// Flags: none in FC26.<br/>
		/// </remarks>
		IList<ICraniumSecondaryFormConfig> SecondaryFormConfig
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FreeSculptUIRange: 'Float32' in FC26.<br/>
		/// Flags: Blittable in FC26.<br/>
		/// Default: 0.0 in FC26.<br/>
		/// </remarks>
		float FreeSculptUIRange
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseExternalPopups: 'Boolean' in FC26.<br/>
		/// Flags: Blittable in FC26.<br/>
		/// Default: false in FC26.<br/>
		/// </remarks>
		bool UseExternalPopups
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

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
	/// JerseyPartItem, declared in Madden25, Madden26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Madden25, Madden26.<br/>
	/// </remarks>
	public interface IJerseyPartItem :
		IPartItem
	{
		/// <remarks>
		/// Captainpatch: 'captainpatch' in Madden25, Madden26.<br/>
		/// Flags: none in Madden25, Madden26.<br/>
		/// Default: { captainpatch_Color4: null, captainpatch_RSM: null, captainpatch_Color3: null, captainpatch_Color1: null, captainpatch_texture_map: null, captainpatch_transform: null, captainpatch_Color2: null, CaptainPatch: 0, captainpatch_palettized: -1.0 } in Madden26.<br/>
		/// </remarks>
		Icaptainpatch Captainpatch
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// numberOverrides: 'jersey_number_texture_overrides' in Madden25, Madden26.<br/>
		/// Flags: none in Madden25, Madden26.<br/>
		/// Default: { OverrideSleeveNumbersColorMap: null, OverrideChestNumbersColorMap: null, OverrideBackNumbersColorMap: null, OverrideShoulderNumbersColorMap: null } in Madden25, Madden26.<br/>
		/// </remarks>
		Ijersey_number_texture_overrides numberOverrides
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaterialPresetMap: 'AppearanceShaderPresetMap' in Madden25, Madden26.<br/>
		/// Flags: none in Madden25, Madden26.<br/>
		/// </remarks>
		IAppearanceShaderPresetMap? MaterialPresetMap
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// numberMaterialSettings: 'jersey_material_settings' in Madden25, Madden26.<br/>
		/// Flags: none in Madden25, Madden26.<br/>
		/// Default: { offsetScaleSpacing: { number_spacing_overrides: { shoulderNumberSpacing: { x: 0.0, y: 0.0, z: 0.0, w: 0.0 }, backNumberSpacing: { x: 0.0, y: 0.0, z: 0.0, w: 0.0 }, sleeveNumberSpacing: { x: 0.0, y: 0.0, z: 0.0, w: 0.0 }, chestNumberSpacing: { x: 0.0, y: 0.0, z: 0.0, w: 0.0 }, overrideSleeveNumberSpacing: false, overrideChestNumberSpacing: false, overrideBackNumberSpacing: false, overrideShoulderNumberSpacing: false }, numberspacing: { x: 0.0, y: 0.0, z: 0.0, w: 0.0 }, shouldernumberoffset_scale: { x: 0.0, y: 0.0, z: 1.0, w: 1.0 }, chestnumberoffset_scale: { x: 0.0, y: 0.0, z: 1.0, w: 1.0 }, backnumberoffset_scale: { x: 0.0, y: 0.0, z: 1.0, w: 1.0 }, sleevenumberoffset_scale: { x: 0.0, y: 0.0, z: 1.0, w: 1.0 } }, backNumberRSM: null, sleeveNumberRSM: null, shoulderNumberRSM: null, frontNumberRSM: null, PlayerNumberAdjList: null, numberselection: { x: 0.0, y: 0.0 }, hasShoulder: false, sleeveNumber_uniqueTens: false, hasSleeve: false, backNumber_uniqueTens: false, chestNumber_uniqueTens: false, shoulderNumber_uniqueTens: false } in Madden26.<br/>
		/// </remarks>
		Ijersey_material_settings numberMaterialSettings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// fontMaterialSettings: 'jersey_font_settings' in Madden25, Madden26.<br/>
		/// Flags: none in Madden25, Madden26.<br/>
		/// Default: { NameplateIndirectPlacement: { x: 0.0, y: 0.44, z: 0.27, w: 1.0 }, nameplateRSM: null, Nameplate: null, NameplateIndirectTextureMap: null } in Madden26.<br/>
		/// </remarks>
		Ijersey_font_settings fontMaterialSettings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// numberComp: 'TintArrayTexture' in Madden25, Madden26.<br/>
		/// Flags: none in Madden25, Madden26.<br/>
		/// </remarks>
		ITintArrayTexture? numberComp
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// fontComp: 'TintArrayTexture' in Madden25, Madden26.<br/>
		/// Flags: none in Madden25, Madden26.<br/>
		/// </remarks>
		ITintArrayTexture? fontComp
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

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
	/// CraniumRecipe, declared in FC25, FC26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in FC25, FC26.<br/>
	/// </remarks>
	public interface ICraniumRecipe :
		IAsset,
		IDataContainerPolicyAsset
	{
		/// <summary>
		/// The type of CraniumRecipe.Accessories, which differs between games.
		/// </summary>
		/// <remarks>
		/// ICraniumAccessory?: 'CraniumAccessory' from FC25.<br/>
		/// IList&lt;ICraniumAccessory?&gt;: 'CraniumAccessory[]' from FC26.<br/>
		/// </remarks>
		public union AccessoriesUnion(ICraniumAccessory?, IList<ICraniumAccessory?>);

		/// <remarks>
		/// BeardDecalColor: 'CraniumHairDecalColorPreset' in FC25.<br/>
		/// Flags: none in FC25.<br/>
		/// </remarks>
		ICraniumHairDecalColorPreset? BeardDecalColor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EyebrowColor: 'CraniumHairGeoColorPreset' in FC25.<br/>
		/// Flags: none in FC25.<br/>
		/// </remarks>
		ICraniumHairGeoColorPreset? EyebrowColor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Accessories: 'CraniumAccessory' in FC25, 'CraniumAccessory[]' in FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		AccessoriesUnion Accessories
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DisplayName: 'CString' in FC25, FC26.<br/>
		/// Flags: LayoutImmutable in FC25, none in FC26.<br/>
		/// Default: "" in FC25, FC26.<br/>
		/// </remarks>
		string DisplayName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AssetName: 'CString' in FC25, FC26.<br/>
		/// Flags: LayoutImmutable in FC25, none in FC26.<br/>
		/// Default: "" in FC25, FC26.<br/>
		/// </remarks>
		string AssetName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FacialHair: 'CraniumHair' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		ICraniumHair? FacialHair
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Hair: 'CraniumHair' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		ICraniumHair? Hair
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VersionInfo: 'CraniumVersionInfo' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		ICraniumVersionInfo? VersionInfo
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GlobalID: 'CString' in FC25.<br/>
		/// Flags: LayoutImmutable in FC25.<br/>
		/// Default: "" in FC25.<br/>
		/// </remarks>
		string GlobalID
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BeardColor: 'CraniumHairGeoColorPreset' in FC25.<br/>
		/// Flags: none in FC25.<br/>
		/// </remarks>
		ICraniumHairGeoColorPreset? BeardColor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EyebrowDecalColor: 'CraniumHairDecalColorPreset' in FC25.<br/>
		/// Flags: none in FC25.<br/>
		/// </remarks>
		ICraniumHairDecalColorPreset? EyebrowDecalColor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ColorPresetConstructionHistory: 'CraniumConstructionHistory[]' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		IList<ICraniumConstructionHistory> ColorPresetConstructionHistory
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PresetConstructionHistory: 'CraniumConstructionHistory[]' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		IList<ICraniumConstructionHistory> PresetConstructionHistory
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EyeColor: 'CraniumEyeColorPreset' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		ICraniumEyeColorPreset? EyeColor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BrowHair: 'CraniumHair' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		ICraniumHair? BrowHair
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DecalPresetConstructionHistory: 'CraniumConstructionHistory[]' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		IList<ICraniumConstructionHistory> DecalPresetConstructionHistory
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Blends: 'CraniumShapeBlendPair[]' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		IList<ICraniumShapeBlendPair> Blends
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HairDecalColor: 'CraniumHairDecalColorPreset' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		ICraniumHairDecalColorPreset? HairDecalColor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HairColor: 'CraniumHairGeoColorPreset' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		ICraniumHairGeoColorPreset? HairColor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Tags: 'CString[]' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		IList<string> Tags
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaterialCollection: 'CraniumMaterialCollection' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		ICraniumMaterialCollection? MaterialCollection
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SkinTone: 'CraniumSkinTonePreset' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		ICraniumSkinTonePreset? SkinTone
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BlendShapeType: 'CraniumBlendShapeType' in FC25, FC26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26.<br/>
		/// Default: 0 in FC25, FC26.<br/>
		/// </remarks>
		CraniumBlendShapeType BlendShapeType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AuxillaryID: 'Int32' in FC25, FC26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26.<br/>
		/// Default: 0 in FC25, FC26.<br/>
		/// </remarks>
		int AuxillaryID
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OriginalBaselineIDHash: 'UInt32' in FC25, FC26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26.<br/>
		/// Default: 0 in FC25, FC26.<br/>
		/// </remarks>
		uint OriginalBaselineIDHash
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GlobalIDHash: 'UInt32' in FC25.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25.<br/>
		/// Default: 0 in FC25.<br/>
		/// </remarks>
		uint GlobalIDHash
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BrowHairDecalColor: 'CraniumHairDecalColorPreset' in FC26.<br/>
		/// Flags: none in FC26.<br/>
		/// </remarks>
		ICraniumHairDecalColorPreset? BrowHairDecalColor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BrowHairColor: 'CraniumHairGeoColorPreset' in FC26.<br/>
		/// Flags: none in FC26.<br/>
		/// </remarks>
		ICraniumHairGeoColorPreset? BrowHairColor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RecipeId: 'CraniumRecipeId' in FC26.<br/>
		/// Flags: none in FC26.<br/>
		/// </remarks>
		ICraniumRecipeId? RecipeId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FacialHairColor: 'CraniumHairGeoColorPreset' in FC26.<br/>
		/// Flags: none in FC26.<br/>
		/// </remarks>
		ICraniumHairGeoColorPreset? FacialHairColor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SecondaryForms: 'CraniumSecondaryFormIntensity[]' in FC26.<br/>
		/// Flags: none in FC26.<br/>
		/// </remarks>
		IList<ICraniumSecondaryFormIntensity> SecondaryForms
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SurfacePacks: 'UInt32[]' in FC26.<br/>
		/// Flags: none in FC26.<br/>
		/// </remarks>
		IList<uint> SurfacePacks
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FacialHairDecalColor: 'CraniumHairDecalColorPreset' in FC26.<br/>
		/// Flags: none in FC26.<br/>
		/// </remarks>
		ICraniumHairDecalColorPreset? FacialHairDecalColor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

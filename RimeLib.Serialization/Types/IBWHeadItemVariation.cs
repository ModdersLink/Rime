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
	/// BWHeadItemVariation, declared in Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Morrison.<br/>
	/// </remarks>
	public interface IBWHeadItemVariation :
		IAppearanceItemMaterialVariation
	{
		/// <remarks>
		/// AppearanceAntGSValues: 'AppearanceAntGameStateValues' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// Default: { GSFloatValues: null, GSIntegerValues: null } in Morrison.<br/>
		/// </remarks>
		IAppearanceAntGameStateValues AppearanceAntGSValues
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Blends: 'AdditionalBlendedHead[]' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IList<IAdditionalBlendedHead> Blends
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TextureSetBundles: 'BlueprintBundleReference[]' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IList<IBlueprintBundleReference> TextureSetBundles
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GlobalSkinParams: 'BWHeadGlobalSkinParams[]' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IList<IBWHeadGlobalSkinParams> GlobalSkinParams
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BodyTextureHelperDefs: 'BWHeadBodyTextureHelperDefs' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IBWHeadBodyTextureHelperDefs? BodyTextureHelperDefs
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BodyMaterialOverrideTextureParamLists: 'BWHeadBodyMaterialOverrideTextureParamList[]' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IList<IBWHeadBodyMaterialOverrideTextureParamList?> BodyMaterialOverrideTextureParamLists
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ComplexionPresetName: 'CString' in Morrison.<br/>
		/// Flags: LayoutImmutable in Morrison.<br/>
		/// Default: "" in Morrison.<br/>
		/// </remarks>
		string ComplexionPresetName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FeatureMorphValues: 'BWHeadFeatureValue[]' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IList<IBWHeadFeatureValue> FeatureMorphValues
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BodyMaterialOverrideColorParams: 'BWHeadBodyMaterialOverrideColorParam[]' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IList<IBWHeadBodyMaterialOverrideColorParam?> BodyMaterialOverrideColorParams
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ComponentTextures: 'PcaComponentTexture[]' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IList<IPcaComponentTexture?> ComponentTextures
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BodyMaterialOverrideVecParams: 'BWHeadBodyMaterialOverrideVecParam[]' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IList<IBWHeadBodyMaterialOverrideVecParam?> BodyMaterialOverrideVecParams
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

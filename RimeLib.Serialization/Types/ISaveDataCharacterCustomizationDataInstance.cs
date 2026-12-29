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
	/// SaveDataCharacterCustomizationDataInstance, declared in Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Morrison.<br/>
	/// </remarks>
	public interface ISaveDataCharacterCustomizationDataInstance
	{
		/// <remarks>
		/// CustomUIData: 'CharacterCustomizationUIData' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// Default: { HeadBlendUIValue: { HeadBlendWeights: { x: 0.0, y: 0.0, z: 0.0 }, UXPosition: { x: 0.0, y: 0.0 }, Head2Hash: 0, Head3Hash: 0, Head1Hash: 0 }, PresetUIValuesList: null, ColorUIValuesList: null } in Morrison.<br/>
		/// </remarks>
		ICharacterCustomizationUIData CustomUIData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CustomHeadData: 'CharacterCustomizationData' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// Default: { UnequippedPresetItemsList: null, AntGSFloatList: null, ShaderTexturesList: null, BlendWeightsList: null, ShaderBodyBaseTexturesSetList: null, ShaderVecsList: null, AntGSIntList: null, ShaderBoolsList: null, ItemChoicesList: null, FeatureMorphsList: null, BodyPreset: -1, HeadPreset: -1, HasTopSurgeryScar: false, RookStatueVariation: false } in Morrison.<br/>
		/// </remarks>
		ICharacterCustomizationData CustomHeadData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ShaderData: 'ShaderSaveData' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// Default: { ShaderBoolsList: null, ShaderVecsList: null } in Morrison.<br/>
		/// </remarks>
		IShaderSaveData ShaderData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ItemBundleNameHashes: 'UInt32[]' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IList<uint> ItemBundleNameHashes
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ItemOverrideBundleNameHashes: 'UInt32[]' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IList<uint> ItemOverrideBundleNameHashes
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

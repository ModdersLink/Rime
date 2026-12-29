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
	/// FacialEmotionsGlobalAsset, declared in Contact, DAI.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact, DAI.<br/>
	/// </remarks>
	public interface IFacialEmotionsGlobalAsset :
		IDataContainerPolicyAsset
	{
		/// <remarks>
		/// OverallWeightGameState: 'AntRef' in Contact, DAI.<br/>
		/// Flags: Blittable in Contact, DAI.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Contact, DAI.<br/>
		/// </remarks>
		IAntRef OverallWeightGameState
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EmotionLayers: 'FacialEmotionLayerDefinition[]' in Contact, DAI.<br/>
		/// Flags: none in Contact, DAI.<br/>
		/// </remarks>
		IList<IFacialEmotionLayerDefinition?> EmotionLayers
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Presets: 'FacialEmotionSetting[]' in Contact, DAI.<br/>
		/// Flags: none in Contact, DAI.<br/>
		/// </remarks>
		IList<IFacialEmotionSetting?> Presets
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

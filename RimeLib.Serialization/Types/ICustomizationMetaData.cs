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
	/// CustomizationMetaData, declared in Casablanca, Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Kingston.<br/>
	/// </remarks>
	public interface ICustomizationMetaData :
		IObjectBlueprintMetaData,
		IDataContainer
	{
		/// <summary>
		/// The type of CustomizationMetaData.UnlockData, which differs between games.
		/// </summary>
		/// <remarks>
		/// IStrippedUnlockAsset?: 'StrippedUnlockAsset' from Casablanca.<br/>
		/// IUnlockAsset?: 'UnlockAsset' from Kingston.<br/>
		/// </remarks>
		public union UnlockDataUnion(IStrippedUnlockAsset?, IUnlockAsset?);

		/// <remarks>
		/// UnlockData: 'StrippedUnlockAsset' in Casablanca, 'UnlockAsset' in Kingston.<br/>
		/// Flags: none in Casablanca, Kingston.<br/>
		/// </remarks>
		UnlockDataUnion UnlockData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VoiceOverLabels: 'VoiceOverLabel[]' in Kingston.<br/>
		/// Flags: none in Kingston.<br/>
		/// </remarks>
		IList<IVoiceOverLabel?> VoiceOverLabels
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ShaderParameterCollections: 'DefinitionShaderOverrideCollection[]' in Kingston.<br/>
		/// Flags: none in Kingston.<br/>
		/// </remarks>
		IList<IDefinitionShaderOverrideCollection?> ShaderParameterCollections
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CategorizationTags: 'CategorizationTagCollection' in Kingston.<br/>
		/// Flags: none in Kingston.<br/>
		/// </remarks>
		ICategorizationTagCollection? CategorizationTags
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

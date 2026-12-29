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
	/// RaceVoiceOverSystemEntityData, declared in Roboto.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Roboto.<br/>
	/// </remarks>
	public interface IRaceVoiceOverSystemEntityData :
		IEntityData
	{
		/// <remarks>
		/// CopsSentenceDatabaseName: 'CString' in Roboto.<br/>
		/// Flags: LayoutImmutable in Roboto.<br/>
		/// Default: "Cops_Sentences" in Roboto.<br/>
		/// </remarks>
		string CopsSentenceDatabaseName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LanguageCollection: 'BlueprintBundleIdCollectionAsset' in Roboto.<br/>
		/// Flags: none in Roboto.<br/>
		/// </remarks>
		IBlueprintBundleIdCollectionAsset? LanguageCollection
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SelectionBehaviorsAsset: 'NewWaveSelectionBehaviorsAsset' in Roboto.<br/>
		/// Flags: none in Roboto.<br/>
		/// </remarks>
		INewWaveSelectionBehaviorsAsset? SelectionBehaviorsAsset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Languages: 'RaceVoiceOverLanguage[]' in Roboto.<br/>
		/// Flags: none in Roboto.<br/>
		/// </remarks>
		IList<IRaceVoiceOverLanguage> Languages
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NarrativeSentenceDatabaseName: 'CString' in Roboto.<br/>
		/// Flags: LayoutImmutable in Roboto.<br/>
		/// Default: "Narrative_Sentences" in Roboto.<br/>
		/// </remarks>
		string NarrativeSentenceDatabaseName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

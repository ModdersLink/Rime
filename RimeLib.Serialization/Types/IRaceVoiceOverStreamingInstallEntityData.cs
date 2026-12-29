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
	/// RaceVoiceOverStreamingInstallEntityData, declared in Roboto.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Roboto.<br/>
	/// </remarks>
	public interface IRaceVoiceOverStreamingInstallEntityData :
		IEntityData
	{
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
		/// LanguageCollection: 'BlueprintBundleIdCollectionAsset' in Roboto.<br/>
		/// Flags: none in Roboto.<br/>
		/// </remarks>
		IBlueprintBundleIdCollectionAsset? LanguageCollection
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

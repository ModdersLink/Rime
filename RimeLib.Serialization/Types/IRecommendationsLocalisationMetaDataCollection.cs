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
	/// RecommendationsLocalisationMetaDataCollection, declared in Excalibur, Roboto.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Excalibur, Roboto.<br/>
	/// </remarks>
	public interface IRecommendationsLocalisationMetaDataCollection :
		IAsset
	{
		/// <remarks>
		/// RecommendationsStringDefinitions: 'RecommendationsLocalisationMetaData[]' in Excalibur, Roboto.<br/>
		/// Flags: none in Excalibur, Roboto.<br/>
		/// </remarks>
		IList<IRecommendationsLocalisationMetaData?> RecommendationsStringDefinitions
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RecommendationsAdvancedStoryStringDefinitions: 'RecommendationsAdvancedStoryLocalisationMetaData[]' in Excalibur, Roboto.<br/>
		/// Flags: none in Excalibur, Roboto.<br/>
		/// </remarks>
		IList<IRecommendationsAdvancedStoryLocalisationMetaData?> RecommendationsAdvancedStoryStringDefinitions
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

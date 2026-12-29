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
	/// SentencePlayerSampleMetadataFeature, declared in FC25, FC26, Madden25, Madden26, Roboto, Talladega.
	/// </summary>
	/// <remarks>
	/// Flags: Class in FC25, FC26, Madden25, Madden26, Roboto, Talladega.<br/>
	/// </remarks>
	public interface ISentencePlayerSampleMetadataFeature :
		ISentencePlayerOptionalFeature
	{
		/// <remarks>
		/// SampleMetadataAsset: 'SentenceSampleMetadata' in FC25, FC26, Madden25, Madden26, Roboto, Talladega.<br/>
		/// Flags: none in FC25, FC26, Madden25, Madden26, Roboto, Talladega.<br/>
		/// </remarks>
		ISentenceSampleMetadata? SampleMetadataAsset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

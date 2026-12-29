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
	/// BFUISingleplayerChapterMetaData, declared in Casablanca, Tunguska.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Tunguska.<br/>
	/// </remarks>
	public interface IBFUISingleplayerChapterMetaData :
		IUIItemDescription
	{
		/// <remarks>
		/// Letters: 'BFUISingleplayerChapterLetterMetaData[]' in Casablanca.<br/>
		/// Flags: none in Casablanca.<br/>
		/// </remarks>
		IList<IBFUISingleplayerChapterLetterMetaData?> Letters
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

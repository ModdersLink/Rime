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
	/// NPSFollowupQuestionAnswerSet, declared in Incom, Walrus, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Incom, Walrus, Whiteshark.<br/>
	/// </remarks>
	public interface INPSFollowupQuestionAnswerSet :
		IStaticAsset
	{
		/// <remarks>
		/// Answers: 'NPSFollowupQuestionAnswer[]' in Incom, Walrus, Whiteshark.<br/>
		/// Flags: none in Incom, Walrus, Whiteshark.<br/>
		/// </remarks>
		IList<INPSFollowupQuestionAnswer?> Answers
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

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
	/// SentenceTranscriptionData, declared in FC25, FC26, Madden25, Madden26, Roboto, Talladega.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in FC25, FC26, Madden25, Madden26, Roboto, Talladega.<br/>
	/// </remarks>
	public interface ISentenceTranscriptionData
	{
		/// <remarks>
		/// Transcription: 'CString' in FC25, FC26, Madden25, Madden26, Roboto, Talladega.<br/>
		/// Flags: LayoutImmutable in FC25, Madden25, Roboto, Talladega, none in FC26, Madden26.<br/>
		/// Default: "" in FC25, FC26, Madden25, Madden26, Roboto, Talladega.<br/>
		/// </remarks>
		string Transcription
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StringId: 'Int32' in FC25, FC26, Madden25, Madden26, Roboto, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Madden25, Roboto, Talladega, Blittable in FC26, Madden26.<br/>
		/// Default: 0 in FC25, FC26, Madden25, Madden26, Roboto, Talladega.<br/>
		/// </remarks>
		int StringId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

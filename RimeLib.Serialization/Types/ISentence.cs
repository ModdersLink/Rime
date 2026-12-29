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
	/// Sentence, declared in FC25, FC26, Genesis, Madden25, Madden26, Roboto, Talladega.
	/// </summary>
	/// <remarks>
	/// Flags: Class in FC25, FC26, Genesis, Madden25, Madden26, Roboto, Talladega.<br/>
	/// </remarks>
	public interface ISentence :
		IDataContainer
	{
		/// <remarks>
		/// Phrases: 'Phrase[]' in FC25, FC26, Genesis, Madden25, Madden26, Roboto, Talladega.<br/>
		/// Flags: none in FC25, FC26, Genesis, Madden25, Madden26, Roboto, Talladega.<br/>
		/// </remarks>
		IList<IPhrase?> Phrases
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SentenceId: 'UInt32' in FC25, FC26, Genesis, Madden25, Madden26, Roboto, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Genesis, Madden25, Roboto, Talladega, Blittable in FC26, Madden26.<br/>
		/// Default: 0 in FC25, FC26, Genesis, Madden25, Roboto, Talladega.<br/>
		/// </remarks>
		uint SentenceId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Priority: 'UInt32' in FC25, FC26, Genesis, Madden25, Madden26, Roboto, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Genesis, Madden25, Roboto, Talladega, Blittable in FC26, Madden26.<br/>
		/// Default: 1000000 in FC25, FC26, Genesis, Madden25, Roboto, Talladega.<br/>
		/// </remarks>
		uint Priority
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Probability: 'UInt8' in FC25, FC26, Genesis, Madden25, Madden26, Roboto, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Genesis, Madden25, Roboto, Talladega, Blittable in FC26, Madden26.<br/>
		/// Default: 100 in FC25, FC26, Genesis, Madden25, Roboto, Talladega.<br/>
		/// </remarks>
		byte Probability
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

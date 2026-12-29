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
	/// PhraseMessage, declared in FC25, FC26, Madden25, Madden26, Roboto, Talladega.
	/// </summary>
	/// <remarks>
	/// Flags: Class in FC25, FC26, Madden25, Madden26, Roboto, Talladega.<br/>
	/// </remarks>
	public interface IPhraseMessage :
		IDataContainer
	{
		/// <remarks>
		/// MessageData: 'CString' in FC25, FC26, Madden25, Madden26, Roboto, Talladega.<br/>
		/// Flags: LayoutImmutable in FC25, Madden25, Roboto, Talladega, none in FC26, Madden26.<br/>
		/// Default: "" in FC25, FC26, Madden25, Madden26, Roboto, Talladega.<br/>
		/// </remarks>
		string MessageData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MessageOffset: 'Float32' in FC25, FC26, Madden25, Madden26, Roboto, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Madden25, Roboto, Talladega, Blittable in FC26, Madden26.<br/>
		/// Default: 0.0 in FC25, FC26, Madden25, Madden26, Roboto, Talladega.<br/>
		/// </remarks>
		float MessageOffset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsPercentageOffset: 'Boolean' in FC25, FC26, Madden25, Madden26, Roboto, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Madden25, Roboto, Talladega, Blittable in FC26, Madden26.<br/>
		/// Default: false in FC25, FC26, Madden25, Madden26, Roboto, Talladega.<br/>
		/// </remarks>
		bool IsPercentageOffset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

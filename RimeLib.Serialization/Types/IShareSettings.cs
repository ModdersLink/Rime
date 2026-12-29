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
	/// ShareSettings, declared in FC25, FC26, Madden26.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in FC25, FC26, Madden26.<br/>
	/// </remarks>
	public interface IShareSettings
	{
		/// <remarks>
		/// SlackSettings: 'SlackSettings' in FC25, FC26, Madden26.<br/>
		/// Flags: none in FC25, FC26, Madden26.<br/>
		/// Default: { ContentBoundary: "", Token: "", Channel: "" } in FC25, FC26, Madden26.<br/>
		/// </remarks>
		ISlackSettings SlackSettings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OpticksServiceUrl: 'CString' in FC25, FC26, Madden26.<br/>
		/// Flags: LayoutImmutable in FC25, none in FC26, Madden26.<br/>
		/// Default: "" in FC25, FC26, Madden26.<br/>
		/// </remarks>
		string OpticksServiceUrl
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

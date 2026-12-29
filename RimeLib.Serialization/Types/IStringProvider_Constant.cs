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
	/// StringProvider_Constant, declared in Beyond, Glacier, Madden25, Madden26, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Glacier, Madden25, Madden26, Morrison.<br/>
	/// </remarks>
	public interface IStringProvider_Constant :
		IStringProvider
	{
		/// <remarks>
		/// Constant: 'CString' in Beyond, Glacier, Madden25, Madden26, Morrison.<br/>
		/// Flags: LayoutImmutable in Beyond, Madden25, Morrison, none in Glacier, Madden26.<br/>
		/// Default: "" in Beyond, Glacier, Madden25, Madden26, Morrison.<br/>
		/// </remarks>
		string Constant
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

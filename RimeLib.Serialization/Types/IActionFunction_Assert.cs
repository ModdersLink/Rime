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
	/// ActionFunction_Assert, declared in Beyond, Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Glacier.<br/>
	/// </remarks>
	public interface IActionFunction_Assert :
		IActionFunctionEvent
	{
		/// <remarks>
		/// Condition: 'BoolProvider' in Beyond, Glacier.<br/>
		/// Flags: none in Beyond, Glacier.<br/>
		/// </remarks>
		IBoolProvider? Condition
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Message: 'CString' in Beyond, Glacier.<br/>
		/// Flags: LayoutImmutable in Beyond, none in Glacier.<br/>
		/// Default: "" in Beyond, Glacier.<br/>
		/// </remarks>
		string Message
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

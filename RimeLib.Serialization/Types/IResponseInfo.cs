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
	/// ResponseInfo, declared in FC25, FC26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in FC25, FC26.<br/>
	/// </remarks>
	public interface IResponseInfo :
		IDataContainer
	{
		/// <remarks>
		/// DebugResponse: 'CString' in FC25, FC26.<br/>
		/// Flags: Homogeneous | LayoutImmutable in FC25, Homogeneous in FC26.<br/>
		/// Default: "" in FC25, FC26.<br/>
		/// </remarks>
		string DebugResponse
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ResponseStringId: 'CString' in FC25, FC26.<br/>
		/// Flags: LayoutImmutable in FC25, none in FC26.<br/>
		/// Default: "" in FC25, FC26.<br/>
		/// </remarks>
		string ResponseStringId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ResponseToolTipStringId: 'CString' in FC25, FC26.<br/>
		/// Flags: LayoutImmutable in FC25, none in FC26.<br/>
		/// Default: "" in FC25, FC26.<br/>
		/// </remarks>
		string ResponseToolTipStringId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

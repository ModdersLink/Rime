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
	/// StateEvent, declared in Glacier, Kingston, Roboto.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier, Kingston, Roboto.<br/>
	/// </remarks>
	public interface IStateEvent :
		IDataContainer
	{
		/// <remarks>
		/// EventName: 'CString' in Glacier, Kingston, Roboto.<br/>
		/// Flags: none in Glacier, LayoutImmutable in Kingston, Roboto.<br/>
		/// Default: "" in Glacier, Kingston, Roboto.<br/>
		/// </remarks>
		string EventName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

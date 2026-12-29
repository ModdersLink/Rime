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
	/// BT_DbgError, declared in PVZGW1.
	/// </summary>
	/// <remarks>
	/// Flags: Class in PVZGW1.<br/>
	/// </remarks>
	public interface IBT_DbgError :
		IBTTaskFunc
	{
		/// <remarks>
		/// DebugMode: 'EDebug' in PVZGW1.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW1.<br/>
		/// Default: 0 in PVZGW1.<br/>
		/// </remarks>
		EDebug DebugMode
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DebugMessage: 'CString' in PVZGW1.<br/>
		/// Flags: LayoutImmutable in PVZGW1.<br/>
		/// Default: "" in PVZGW1.<br/>
		/// </remarks>
		string DebugMessage
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

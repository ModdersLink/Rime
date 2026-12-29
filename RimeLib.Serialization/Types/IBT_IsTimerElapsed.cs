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
	/// BT_IsTimerElapsed, declared in PVZGW1.
	/// </summary>
	/// <remarks>
	/// Flags: Class in PVZGW1.<br/>
	/// </remarks>
	public interface IBT_IsTimerElapsed :
		IBTEvalFunc
	{
		/// <remarks>
		/// TimerName: 'CString' in PVZGW1.<br/>
		/// Flags: LayoutImmutable in PVZGW1.<br/>
		/// Default: "" in PVZGW1.<br/>
		/// </remarks>
		string TimerName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

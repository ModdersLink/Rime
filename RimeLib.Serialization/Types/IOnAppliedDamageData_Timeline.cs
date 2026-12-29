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
	/// OnAppliedDamageData_Timeline, declared in Beyond.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond.<br/>
	/// </remarks>
	public interface IOnAppliedDamageData_Timeline :
		IOnAppliedDamageData
	{
		/// <remarks>
		/// OnDamageAppliedTimeline: 'BWTimelineReference' in Beyond.<br/>
		/// Flags: none in Beyond.<br/>
		/// Default: { Timeline: null } in Beyond.<br/>
		/// </remarks>
		IBWTimelineReference OnDamageAppliedTimeline
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

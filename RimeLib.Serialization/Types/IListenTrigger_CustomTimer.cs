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
	/// ListenTrigger_CustomTimer, declared in Madden25, Madden26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Madden25, Madden26.<br/>
	/// Default of ListenTrigger.ListenTriggerType: 22 in Madden25, 25 in Madden26.<br/>
	/// Default of ListenTrigger.ShouldDisableAfterSuccess: true in Madden25, Madden26.<br/>
	/// </remarks>
	public interface IListenTrigger_CustomTimer :
		IListenTrigger
	{
		/// <remarks>
		/// TimerSettings: 'CustomTimerSettings' in Madden25, Madden26.<br/>
		/// Flags: Blittable in Madden25, Madden26.<br/>
		/// Default: { DefaultTime: 0.0, PostPlayTimerIsActive: false, PlayCallTimerIsActive: false, PrePlayTimerIsActive: true, DuringPlayTimerIsAcive: true } in Madden25, Madden26.<br/>
		/// </remarks>
		ICustomTimerSettings TimerSettings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

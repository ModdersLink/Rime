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
	/// ScenarioProgressSettings, declared in Madden25, Madden26.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Madden25, Madden26.<br/>
	/// </remarks>
	public interface IScenarioProgressSettings
	{
		/// <remarks>
		/// TimerSettings: 'MiniGameTimerSettings' in Madden25, Madden26.<br/>
		/// Flags: none in Madden25, Madden26.<br/>
		/// Default: { TimerDescription: "", DefaultTime: 0.0, UseTimer: false, PostPlayTimerIsActive: false, PrePlayTimerIsActive: true, IsDecrementing: true, PlayCallTimerIsActive: false, DuringPlayTimerIsAcive: true } in Madden25, { TimerDescription: "", DefaultTime: 0.0, PlayCallTimerIsActive: false, UseTimer: false, PostPlayTimerIsActive: false, PrePlayTimerIsActive: true, IsDecrementing: true, ShowTimeUntilAutoSnap: false, DuringPlayTimerIsAcive: true } in Madden26.<br/>
		/// </remarks>
		IMiniGameTimerSettings TimerSettings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TotalAttempts: 'Int32' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: 1 in Madden25, Madden26.<br/>
		/// </remarks>
		int TotalAttempts
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseAttempts: 'Boolean' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: false in Madden25, Madden26.<br/>
		/// </remarks>
		bool UseAttempts
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FailEarlyOnAttempts: 'Boolean' in Madden25.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25.<br/>
		/// Default: false in Madden25.<br/>
		/// </remarks>
		bool FailEarlyOnAttempts
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

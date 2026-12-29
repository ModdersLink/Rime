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
	/// GoalInfo, declared in FC25.
	/// </summary>
	/// <remarks>
	/// Flags: Blittable | ValueType in FC25.<br/>
	/// </remarks>
	public interface IGoalInfo
	{
		/// <remarks>
		/// ScorerId: 'PlayerId' in FC25.<br/>
		/// Flags: Blittable in FC25.<br/>
		/// Default: { Index: -1, Team: -1 } in FC25.<br/>
		/// </remarks>
		IPlayerId ScorerId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AssistId: 'PlayerId' in FC25.<br/>
		/// Flags: Blittable in FC25.<br/>
		/// Default: { Index: -1, Team: -1 } in FC25.<br/>
		/// </remarks>
		IPlayerId AssistId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ClockTime: 'HalfTypeAndSecsData' in FC25.<br/>
		/// Flags: Blittable in FC25.<br/>
		/// Default: { HalfType: 0, Seconds: 0 } in FC25.<br/>
		/// </remarks>
		IHalfTypeAndSecsData ClockTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Flags: 'UInt32' in FC25.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25.<br/>
		/// Default: 0 in FC25.<br/>
		/// </remarks>
		uint Flags
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

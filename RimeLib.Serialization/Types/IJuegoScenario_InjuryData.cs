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
	/// JuegoScenario_InjuryData, declared in FC26.
	/// </summary>
	/// <remarks>
	/// Flags: Blittable | ValueType in FC26.<br/>
	/// </remarks>
	public interface IJuegoScenario_InjuryData
	{
		/// <remarks>
		/// ActorId: 'ActorId' in FC26.<br/>
		/// Flags: Blittable in FC26.<br/>
		/// Default: { Index: -1, Team: -2, IsStaff: false } in FC26.<br/>
		/// </remarks>
		IActorId ActorId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ClockTime: 'HalfTypeAndSecsData' in FC26.<br/>
		/// Flags: Blittable in FC26.<br/>
		/// Default: { HalfType: 0, Seconds: 0 } in FC26.<br/>
		/// </remarks>
		IHalfTypeAndSecsData ClockTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

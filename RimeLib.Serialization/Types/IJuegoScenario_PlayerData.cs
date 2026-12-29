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
	/// JuegoScenario_PlayerData, declared in FC26.
	/// </summary>
	/// <remarks>
	/// Flags: Blittable | ValueType in FC26.<br/>
	/// </remarks>
	public interface IJuegoScenario_PlayerData
	{
		/// <remarks>
		/// PlayerId: 'ActorId' in FC26.<br/>
		/// Flags: Blittable in FC26.<br/>
		/// Default: { Index: 0, Team: 0, IsStaff: false } in FC26.<br/>
		/// </remarks>
		IActorId PlayerId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RedCard: 'JuegoScenario_CardData' in FC26.<br/>
		/// Flags: Blittable in FC26.<br/>
		/// Default: { ClockTime: { HalfType: 0, Seconds: 0 }, FieldFlagChanged0: 0 } in FC26.<br/>
		/// </remarks>
		IJuegoScenario_CardData RedCard
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FirstYelloCard: 'JuegoScenario_CardData' in FC26.<br/>
		/// Flags: Blittable in FC26.<br/>
		/// Default: { ClockTime: { HalfType: 0, Seconds: 0 }, FieldFlagChanged0: 0 } in FC26.<br/>
		/// </remarks>
		IJuegoScenario_CardData FirstYelloCard
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SecondYellowCard: 'JuegoScenario_CardData' in FC26.<br/>
		/// Flags: Blittable in FC26.<br/>
		/// Default: { ClockTime: { HalfType: 0, Seconds: 0 }, FieldFlagChanged0: 0 } in FC26.<br/>
		/// </remarks>
		IJuegoScenario_CardData SecondYellowCard
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MatchRating: 'Float32' in FC26.<br/>
		/// Flags: Blittable in FC26.<br/>
		/// Default: 0.0 in FC26.<br/>
		/// </remarks>
		float MatchRating
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FieldFlagChanged0: 'UInt8' in FC26.<br/>
		/// Flags: Blittable in FC26.<br/>
		/// Default: 0 in FC26.<br/>
		/// </remarks>
		byte FieldFlagChanged0
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Fatigue: 'UInt8' in FC26.<br/>
		/// Flags: Blittable in FC26.<br/>
		/// Default: 0 in FC26.<br/>
		/// </remarks>
		byte Fatigue
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

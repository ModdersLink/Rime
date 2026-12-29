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
	/// InPlayStateSetup, declared in FC26.
	/// </summary>
	/// <remarks>
	/// Flags: Blittable | ValueType in FC26.<br/>
	/// </remarks>
	public interface IInPlayStateSetup
	{
		/// <remarks>
		/// AudioAnticipationSetup: 'AudioAnticipationSetup' in FC26.<br/>
		/// Flags: Blittable in FC26.<br/>
		/// Default: { AnticipationType: -1, PressureOnPlayer: 0.0, Score: 0.0, ShootingScore: 0.0, Team: -1, FieldFlagChanged0: 0 } in FC26.<br/>
		/// </remarks>
		IAudioAnticipationSetup AudioAnticipationSetup
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LastPossessionPlayerId: 'ActorId' in FC26.<br/>
		/// Flags: Blittable in FC26.<br/>
		/// Default: { Index: -1, Team: -2, IsStaff: false } in FC26.<br/>
		/// </remarks>
		IActorId LastPossessionPlayerId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LastTouchPlayerId: 'ActorId' in FC26.<br/>
		/// Flags: Blittable in FC26.<br/>
		/// Default: { Index: -1, Team: -2, IsStaff: false } in FC26.<br/>
		/// </remarks>
		IActorId LastTouchPlayerId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BackPassingTeam: 'TeamSide' in FC26.<br/>
		/// Flags: Blittable in FC26.<br/>
		/// Default: -1 in FC26.<br/>
		/// </remarks>
		TeamSide BackPassingTeam
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PossessionId: 'Int32' in FC26.<br/>
		/// Flags: Blittable in FC26.<br/>
		/// Default: -1 in FC26.<br/>
		/// </remarks>
		int PossessionId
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
	}
}

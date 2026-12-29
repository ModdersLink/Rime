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
	/// JuegoActor, declared in FC26.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in FC26.<br/>
	/// </remarks>
	public interface IJuegoActor
	{
		/// <remarks>
		/// LaunchData: 'JuegoActorLaunchData' in FC26.<br/>
		/// Flags: Blittable in FC26.<br/>
		/// Default: { Position: { x: 0.0, y: 0.0, z: 0.0 }, LongTermFatigue: 100.0, ShortTermFatigue: 100.0, FaceAngle: 0.0, StartOnGroundPose: 0, MoveAngle: 0.0, Speed: 0.0, FieldFlagChanged0: 0, HoldingBall: false, Enabled: true, Visible: true, IsScenarioFatigue: false, EnableFatigue: false } in FC26.<br/>
		/// </remarks>
		IJuegoActorLaunchData LaunchData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Steps: 'JuegoStepRef[]' in FC26.<br/>
		/// Flags: none in FC26.<br/>
		/// </remarks>
		IList<IJuegoStepRef?> Steps
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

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
	}
}

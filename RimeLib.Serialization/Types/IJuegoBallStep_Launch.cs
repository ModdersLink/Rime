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
	/// JuegoBallStep_Launch, declared in FC26.
	/// </summary>
	/// <remarks>
	/// Flags: Blittable | ValueType in FC26.<br/>
	/// </remarks>
	public interface IJuegoBallStep_Launch
	{
		/// <remarks>
		/// RandomRange: 'JuegoBallLaunchRandomData' in FC26.<br/>
		/// Flags: Blittable in FC26.<br/>
		/// Default: { Range: { Position: { x: 0.0, y: 0.0, z: 0.0 }, LinearVelocity: { x: 0.0, y: 0.0, z: 0.0 }, AngularVelocity: { x: 0.0, y: 0.0, z: 0.0 }, FieldFlagChanged0: 0 }, FieldFlagChanged0: 0 } in FC26.<br/>
		/// </remarks>
		IJuegoBallLaunchRandomData RandomRange
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Velocity: 'JuegoBallLauncherVelocityData' in FC26.<br/>
		/// Flags: Blittable in FC26.<br/>
		/// Default: { Position: { x: 0.0, y: 0.0, z: 0.0 }, LinearVelocity: { x: 0.0, y: 0.0, z: 0.0 }, AngularVelocity: { x: 0.0, y: 0.0, z: 0.0 }, FieldFlagChanged0: 0 } in FC26.<br/>
		/// </remarks>
		IJuegoBallLauncherVelocityData Velocity
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PassData: 'JuegoBallLauncherPassData' in FC26.<br/>
		/// Flags: Blittable in FC26.<br/>
		/// Default: { TargetPosition: { x: 0.0, y: 0.0, z: 0.0 }, PassReceiverId: { Index: -1, Team: -2, IsStaff: false }, PassType: 1, FieldFlagChanged0: 0 } in FC26.<br/>
		/// </remarks>
		IJuegoBallLauncherPassData PassData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TouchData: 'JuegoBallLauncherTouchData' in FC26.<br/>
		/// Flags: Blittable in FC26.<br/>
		/// Default: { SourceActorId: { Index: -1, Team: -2, IsStaff: false }, HoldType: 30, BallTouchAnimType: 0, BallTouchType: 27, BallTouchTrajectoryType: 3, FieldFlagChanged0: 0 } in FC26.<br/>
		/// </remarks>
		IJuegoBallLauncherTouchData TouchData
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

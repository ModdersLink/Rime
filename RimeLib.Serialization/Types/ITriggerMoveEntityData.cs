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
	/// TriggerMoveEntityData, declared in Incom, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Incom, Walrus.<br/>
	/// </remarks>
	public interface ITriggerMoveEntityData :
		IEntityData
	{
		/// <remarks>
		/// MoveToTarget: 'MoveToTargetData' in Incom, Walrus.<br/>
		/// Flags: Blittable | Homogeneous in Incom, Walrus.<br/>
		/// Default: { DurationOfMove: 0.3, PauseTimeAfterMove: 0.1, SlowDownFactorInPause: 0.3, MoveAtConstantSpeed: 0.0, RotationSpeed: 0.0, BlendAcceleration: 0.0, DistanceTolerance: 0.0, SnapToMovementDirection: false, GravityActive: true } in Incom, Walrus.<br/>
		/// </remarks>
		IMoveToTargetData MoveToTarget
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MoveToTransform: 'LinearTransform' in Incom, Walrus.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Incom, Walrus.<br/>
		/// Default: { right: { x: 1.0, y: 0.0, z: 0.0 }, up: { x: 0.0, y: 1.0, z: 0.0 }, forward: { x: 0.0, y: 0.0, z: 1.0 }, trans: { x: 0.0, y: 0.0, z: 0.0 } } in Incom, Walrus.<br/>
		/// </remarks>
		ILinearTransform MoveToTransform
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

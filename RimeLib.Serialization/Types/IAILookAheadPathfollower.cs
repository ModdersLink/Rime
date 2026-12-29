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
	/// AILookAheadPathfollower, declared in Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier.<br/>
	/// </remarks>
	public interface IAILookAheadPathfollower :
		IAIPathfollower
	{
		/// <remarks>
		/// MoveSpeeds: 'MoveSpeedMultipliers' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: { InvestigateSlowWalkMoveSpeedMultiplier: 0.25, InvestigateRunMoveSpeedMultiplier: 1.0, RunMoveSpeedMultiplier: 1.0, WalkMoveSpeedMultiplier: 0.45, InvestigateWalkMoveSpeedMultiplier: 0.45, PatrolMoveSpeedMultiplier: 0.45 } in Glacier.<br/>
		/// </remarks>
		new IMoveSpeedMultipliers MoveSpeeds
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SteeringLookAheadDistance: 'Float32' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 10.0 in Glacier.<br/>
		/// </remarks>
		float SteeringLookAheadDistance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

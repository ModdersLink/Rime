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
	/// MoverClientCorrectionParams, declared in Beyond.
	/// </summary>
	/// <remarks>
	/// Flags: Blittable | ValueType in Beyond.<br/>
	/// </remarks>
	public interface IMoverClientCorrectionParams
	{
		/// <remarks>
		/// MotionCorrectionParams: 'MoverClientMotionCorrectionParams' in Beyond.<br/>
		/// Flags: Blittable in Beyond.<br/>
		/// Default: { MinDistToLinkOrGoal: 5.0, CorrectionRampUpDistance: 2.0, MaxDistanceFromServer: 5.0, CorrectionMaxAcc: 0.0, MinCorrectionSpeedRatio: 0.0, ActivationDistanceFromServer: 1.5, DeactivationDistanceFromServer: 1.0, MaxCorrectionSpeedRatio: 0.5, AnimDriven: false } in Beyond.<br/>
		/// </remarks>
		IMoverClientMotionCorrectionParams MotionCorrectionParams
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PathCorrectionParams: 'MoverClientPathCorrectionParams' in Beyond.<br/>
		/// Flags: Blittable in Beyond.<br/>
		/// Default: { RubberbandMaxSpeedupRatio: 1.4, MinPathReplicationLookaheadTime: 2.0, RubberbandMinSlowdownRatio: 0.65, RubberbandMinDistToAuthority: 0.5, CoincidentCornerThreshold: 0.5, MaxPathDeviationDist: 5.0, RubberbandMaxDistToAuthority: 5.0 } in Beyond.<br/>
		/// </remarks>
		IMoverClientPathCorrectionParams PathCorrectionParams
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

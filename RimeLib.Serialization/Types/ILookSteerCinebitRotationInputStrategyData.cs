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
	/// LookSteerCinebitRotationInputStrategyData, declared in Incom.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Incom.<br/>
	/// </remarks>
	public interface ILookSteerCinebitRotationInputStrategyData :
		ICinebitRotationInputStrategyData
	{
		/// <remarks>
		/// Yaw: 'LookSteerCinebitRotationInputStrategyAxisData' in Incom.<br/>
		/// Flags: Blittable | Homogeneous in Incom.<br/>
		/// Default: { Minimum: 0.0, Default: 0.0, Maximum: 0.0 } in Incom.<br/>
		/// </remarks>
		ILookSteerCinebitRotationInputStrategyAxisData Yaw
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Roll: 'LookSteerCinebitRotationInputStrategyRollData' in Incom.<br/>
		/// Flags: none in Incom.<br/>
		/// Default: { Curve: null } in Incom.<br/>
		/// </remarks>
		ILookSteerCinebitRotationInputStrategyRollData Roll
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// YawPitchInterpolator: 'CinebitInterpolatorData' in Incom.<br/>
		/// Flags: none in Incom.<br/>
		/// </remarks>
		ICinebitInterpolatorData? YawPitchInterpolator
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// YawPitchMultiplierInterpolator: 'CinebitInterpolatorData' in Incom.<br/>
		/// Flags: none in Incom.<br/>
		/// </remarks>
		ICinebitInterpolatorData? YawPitchMultiplierInterpolator
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Pitch: 'LookSteerCinebitRotationInputStrategyAxisData' in Incom.<br/>
		/// Flags: Blittable | Homogeneous in Incom.<br/>
		/// Default: { Minimum: 0.0, Default: 0.0, Maximum: 0.0 } in Incom.<br/>
		/// </remarks>
		ILookSteerCinebitRotationInputStrategyAxisData Pitch
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// YawPitchDriftMultiplier: 'Vec2' in Incom.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Incom.<br/>
		/// Default: { x: 1.0, y: 1.0 } in Incom.<br/>
		/// </remarks>
		IVec2 YawPitchDriftMultiplier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

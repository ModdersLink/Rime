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
	/// _type_0x7bf9073a, declared in Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Glacier.<br/>
	/// </remarks>
	public interface I_type_0x7bf9073a
	{
		/// <remarks>
		/// CatchupSpeedScalingCurve: 'FloatCurve' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IFloatCurve? CatchupSpeedScalingCurve
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SpeedMatchingSpeedScalingCurve: 'FloatCurve' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IFloatCurve? SpeedMatchingSpeedScalingCurve
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RubberbandPID: 'PIDData' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: { MaxErrorSum: 10.0, ErrorSumDecay: 0.05, P: 1.0, I: 0.0, MaxDTerm: 1.0, MaxOutput: 1.0, MaxPTerm: 1.0, MaxError: 1.0, D: 0.0, MaxITerm: 1.0 } in Glacier.<br/>
		/// </remarks>
		IPIDData RubberbandPID
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DefaultSpeedSelectionParams: 'FollowMoveSpeedSelectionParams' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: { WalkRunTransitionSpeed: 1.8, AlwaysSprintDistance: 16.0, _field_0x18b310c0: 0.0, AlwaysRunOrSprintDistance: 12.0, _field_0xf01f653d: 1.5 } in Glacier.<br/>
		/// </remarks>
		IFollowMoveSpeedSelectionParams DefaultSpeedSelectionParams
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CautiousSpeedSelectionParams: 'FollowMoveSpeedSelectionParams' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: { WalkRunTransitionSpeed: 1.8, AlwaysSprintDistance: 16.0, _field_0x18b310c0: 0.0, AlwaysRunOrSprintDistance: 12.0, _field_0xf01f653d: 1.5 } in Glacier.<br/>
		/// </remarks>
		IFollowMoveSpeedSelectionParams CautiousSpeedSelectionParams
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxRubberbandSpeedMultiplier: 'Float32' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 2.0 in Glacier.<br/>
		/// </remarks>
		float MaxRubberbandSpeedMultiplier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MinRubberbandSpeedMultiplier: 'Float32' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 0.5 in Glacier.<br/>
		/// </remarks>
		float MinRubberbandSpeedMultiplier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

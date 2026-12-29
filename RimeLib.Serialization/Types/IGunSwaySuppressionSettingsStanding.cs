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
	/// GunSwaySuppressionSettingsStanding, declared in Casablanca, Glacier, Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: Blittable | Homogeneous | ValueType in Casablanca, Blittable | ValueType in Glacier, Kingston.<br/>
	/// </remarks>
	public interface IGunSwaySuppressionSettingsStanding
	{
		/// <remarks>
		/// Stationary: 'GunSwaySuppressionPenaltyAngles' in Casablanca, Glacier, Kingston.<br/>
		/// Flags: Blittable | Homogeneous in Casablanca, Blittable in Glacier, Kingston.<br/>
		/// Default: { MinAnglePenalty: 0.0, MaxAnglePenalty: 0.0 } in Casablanca, Kingston, { MaxAnglePenalty: 0.0, MinAnglePenalty: 0.0 } in Glacier.<br/>
		/// </remarks>
		IGunSwaySuppressionPenaltyAngles Stationary
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Moving: 'GunSwaySuppressionPenaltyAngles' in Casablanca, Glacier, Kingston.<br/>
		/// Flags: Blittable | Homogeneous in Casablanca, Blittable in Glacier, Kingston.<br/>
		/// Default: { MinAnglePenalty: 0.0, MaxAnglePenalty: 0.0 } in Casablanca, Kingston, { MaxAnglePenalty: 0.0, MinAnglePenalty: 0.0 } in Glacier.<br/>
		/// </remarks>
		IGunSwaySuppressionPenaltyAngles Moving
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// JumpingSprinting: 'GunSwaySuppressionPenaltyAngles' in Casablanca, Glacier, Kingston.<br/>
		/// Flags: Blittable | Homogeneous in Casablanca, Blittable in Glacier, Kingston.<br/>
		/// Default: { MinAnglePenalty: 0.0, MaxAnglePenalty: 0.0 } in Casablanca, Kingston, { MaxAnglePenalty: 0.0, MinAnglePenalty: 0.0 } in Glacier.<br/>
		/// </remarks>
		IGunSwaySuppressionPenaltyAngles JumpingSprinting
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

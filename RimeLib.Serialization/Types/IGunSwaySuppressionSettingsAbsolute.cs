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
	/// GunSwaySuppressionSettingsAbsolute, declared in Casablanca, Glacier, Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: Blittable | Homogeneous | ValueType in Casablanca, Blittable | ValueType in Glacier, Kingston.<br/>
	/// </remarks>
	public interface IGunSwaySuppressionSettingsAbsolute
	{
		/// <remarks>
		/// DistributionExponentOffset: 'Float32' in Casablanca, Glacier, Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Blittable in Glacier.<br/>
		/// Default: 0.0 in Casablanca, Glacier, Kingston.<br/>
		/// </remarks>
		float DistributionExponentOffset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Standing: 'GunSwaySuppressionSettingsStanding' in Casablanca, Glacier, Kingston.<br/>
		/// Flags: Blittable | Homogeneous in Casablanca, Blittable in Glacier, Kingston.<br/>
		/// Default: { Stationary: { MinAnglePenalty: 0.0, MaxAnglePenalty: 0.0 }, Moving: { MinAnglePenalty: 0.0, MaxAnglePenalty: 0.0 }, JumpingSprinting: { MinAnglePenalty: 0.0, MaxAnglePenalty: 0.0 } } in Casablanca, { JumpingSprinting: { MaxAnglePenalty: 0.0, MinAnglePenalty: 0.0 }, Stationary: { MaxAnglePenalty: 0.0, MinAnglePenalty: 0.0 }, Moving: { MaxAnglePenalty: 0.0, MinAnglePenalty: 0.0 } } in Glacier, { JumpingSprinting: { MinAnglePenalty: 0.0, MaxAnglePenalty: 0.0 }, Stationary: { MinAnglePenalty: 0.0, MaxAnglePenalty: 0.0 }, Moving: { MinAnglePenalty: 0.0, MaxAnglePenalty: 0.0 } } in Kingston.<br/>
		/// </remarks>
		IGunSwaySuppressionSettingsStanding Standing
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Crouching: 'GunSwaySuppressionSettingsNonStanding' in Casablanca, Glacier, Kingston.<br/>
		/// Flags: Blittable | Homogeneous in Casablanca, Blittable in Glacier, Kingston.<br/>
		/// Default: { Stationary: { MinAnglePenalty: 0.0, MaxAnglePenalty: 0.0 }, Moving: { MinAnglePenalty: 0.0, MaxAnglePenalty: 0.0 } } in Casablanca, Kingston, { Moving: { MaxAnglePenalty: 0.0, MinAnglePenalty: 0.0 }, Stationary: { MaxAnglePenalty: 0.0, MinAnglePenalty: 0.0 } } in Glacier.<br/>
		/// </remarks>
		IGunSwaySuppressionSettingsNonStanding Crouching
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Prone: 'GunSwaySuppressionSettingsNonStanding' in Casablanca, Glacier, Kingston.<br/>
		/// Flags: Blittable | Homogeneous in Casablanca, Blittable in Glacier, Kingston.<br/>
		/// Default: { Stationary: { MinAnglePenalty: 0.0, MaxAnglePenalty: 0.0 }, Moving: { MinAnglePenalty: 0.0, MaxAnglePenalty: 0.0 } } in Casablanca, Kingston, { Moving: { MaxAnglePenalty: 0.0, MinAnglePenalty: 0.0 }, Stationary: { MaxAnglePenalty: 0.0, MinAnglePenalty: 0.0 } } in Glacier.<br/>
		/// </remarks>
		IGunSwaySuppressionSettingsNonStanding Prone
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
